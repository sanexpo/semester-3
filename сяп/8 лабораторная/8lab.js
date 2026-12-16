//1
class MediaContent
{
    static #createdCount = 0;
    #id;
    #title;
    #duration;
    #filePath;
    #isAvailable;
    constructor(title, duration, filePath, isAvailable = true)
    {
        if (typeof title !== 'string' || title.trim() === '')
        {
            throw new Error('Название не может быть пустым');
        }
        if (typeof duration !== 'number' || !Number.isFinite(duration) || duration <= 0)
        {
            throw new Error('Продолжительность должна быть положительным числом');
        }
        MediaContent.#createdCount++;
        this.#id = MediaContent.#createdCount;
        this.#title = title;
        this.#duration = duration;
        this.#filePath = filePath;
        this.#isAvailable = isAvailable;
    }
    get id() {return this.#id;}
    get title() {return this.#title;}
    get duration() {return this.#duration;}
    get filePath() {return this.#filePath;}
    get formattedDuration ()
    {
        const minutes = Math.floor(this.#duration / 60);
        const seconds = Math.floor(this.#duration % 60);
        return `${String(minutes).padStart(2, '0')}:${String(seconds).padStart(2, '0')}`;
    }
    get isAvailable() {return this.#isAvailable;}
    set isAvailable(value) {this.#isAvailable = value;}
    getInfo() {return `${this.#title}, ${this.formattedDuration}`;}
    static getCreatedCount() {return MediaContent.#createdCount;}
}

//2
class Track extends MediaContent
{
    #artist;
    #album;
    #genre;
    constructor(title, duration, filePath, artist, album, genre, isAvailable = true)
    {
        super(title, duration, filePath, isAvailable);
        this.#artist = artist;
        this.#album = album;
        this.#genre = genre;
    }
    get artist() {return this.#artist;}
    get album() {return this.#album;}
    get genre() {return this.#genre;}
    getInfo() {return `Композиция: ${this.title} — ${this.#artist}, ${this.formattedDuration}`;}
}
class Track1 extends Track
{
    #data;
    constructor(title, duration, filePath, artist, album, genre, data, isAvailable = true)
    {
        super(title, duration, filePath, artist, album, genre, isAvailable = true);
        this.#data = data;
    }
    get data() {return this.#data;}
    set data(value) {this.#data = value;}
}
const t1 = new Track1('Stronger', 311, 'audio/stronger.mp3', 'Kanye West', 'Graduation', 'Hip-Hop', 123);
console.log(t1.data);
t1.data = 456;
console.log(t1.data);
class PodcastEpisode extends MediaContent
{
    #author;
    #podcastName;
    #episodeNumber;
    constructor(title, duration, filePath, author, podcastName, episodeNumber, isAvailable = true)
    {
        super(title, duration, filePath, isAvailable);
        this.#author = author;
        this.#podcastName = podcastName;
        this.#episodeNumber = episodeNumber;
    }
    get author() {return this.#author;}
    get podcastName() {return this.#podcastName;}
    get episodeNumber() {return this.#episodeNumber;}
    getInfo() {return `Подкаст: ${this.#podcastName}, выпуск ${this.#episodeNumber} — ${this.title}`;}
}

//3
class Playlist
{
    #id;
    #name;
    #items = [];
    constructor(id, name)
    {
        if (typeof name !== 'string' || name.trim() === '') 
        {
            throw new Error('Название плейлиста не должно быть пустым');
        }
        this.#id = id;
        this.#name = name;
    }
    get id() {return this.#id;}
    get name() {return this.#name;}
    get items() {return [...this.#items];}
    get itemsCount() {return this.#items.length;}
    addItem(item)
    {
        if (!(item instanceof MediaContent)) 
        {
            throw new Error('Не является экземпляром класса MediaContent');
        }
        if (this.#items.includes(item)) 
        {
            throw new Error(`Элемент ${item.title} уже есть в плейлисте`);
        }
        this.#items.push(item);
    }
    removeItem(id)
    {
        const index = this.#items.findIndex(item => item.id === id);
        if (index === -1) return false;
        this.#items.splice(index, 1);
        return true;
    }
    findItem(id)
    {
        return this.#items.find(item => item.id === id);
    }
    hasItem(id)
    {
        return this.#items.some(item => item.id === id);
    }
    clear()
    {
        this.#items = [];
    }
    getTotalDuration()
    {
        return this.#items.reduce((sum, item) => sum + item.duration, 0);
    }
}

//4
class Player
{
    #items = [];
    #currentIndex = -1;
    #volume = 50;
    #status = 'stopped';
    get currentItem()
    {
        return this.#items[this.#currentIndex];
    }
    get status() {return this.#status;}
    get volume() {return this.#volume;}
    set volume(value)
    {
        if (!Number.isInteger(value) || value < 0 || value > 100)
        {
            throw new Error('Громкость должна быть целым числом от 0 до 100');
        }
        this.#volume = value;
        console.log(`Громкость: ${value}`);
    }
    loadPlaylist(playlist)
    {
        if(!(playlist instanceof Playlist))
        {
            throw new Error('Плэйлист должен наследоваться от класса Playlist');
        }
        this.#items = playlist.items;
        this.#currentIndex = this.#items.length > 0 ? 0 : -1;
        this.#status = 'stopped';
        console.log(`Загружен плейлист «${playlist.name}» (элементов: ${this.#items.length})`);
    }
    play()
    {
        const item = this.currentItem;
        if (!item) 
        {
            console.log('Плейлист пуст');
            return;
        }
        if (!item.isAvailable) 
        {
            this.#status = 'stopped';
            console.log(`Элемент «${item.title}» недоступен`);
            return;
        }
        this.#status = 'playing';
        console.log(`Играет: ${item.getInfo()}`);
    }
    pause() 
    {
        if (this.#status !== 'playing') 
        {
            console.log('Ничего не играет');
            return;
        }
        this.#status = 'paused';
        console.log(`Пауза: ${this.currentItem.title}`);
    }
    next() 
    {
        if (this.#items.length === 0) return;
        if (this.#currentIndex < this.#items.length - 1) 
        {
            this.#currentIndex++;
            this.play();
        } else {console.log('Это последний элемент плейлиста');}
    }
    previous() 
    {
        if (this.#items.length === 0) return;
        if (this.#currentIndex > 0) 
        {
            this.#currentIndex--;
            this.play();
        } else {console.log('Это первый элемент плейлиста');}
    }
}

const stronger = new Track('Stronger', 311, 'audio/stronger.mp3', 'Kanye West', 'Graduation', 'Hip-Hop');
const goldDigger = new Track('Gold Digger', 208, 'audio/gold_digger.mp3', 'Kanye West', 'Late Registration', 'Hip-Hop');
const praiseTheLord = new Track('Praise the Lord (Da Shine)', 205, 'audio/praise_the_lord.mp3', 'A$AP Rocky', 'Testing', 'Hip-Hop');
const fashionKilla = new Track('Fashion Killa', 250, 'audio/fashion_killa.mp3', 'A$AP Rocky', 'Long.Live.A$AP', 'Hip-Hop');
const loseYourself = new Track('Lose Yourself', 326, 'audio/lose_yourself.mp3', 'Eminem', '8 Mile', 'Rap');
const withoutMe = new Track('Without Me', 290, 'audio/without_me.mp3', 'Eminem', 'The Eminem Show', 'Rap');
const p1 = new PodcastEpisode('Как работает браузер', 2700, 'audio/web_12.mp3', 'Иван Петров', 'Web Inside', 12);
const p2 = new PodcastEpisode('Что такое прототипы', 2310, 'audio/web_13.mp3', 'Иван Петров', 'Web Inside', 13);
fashionKilla.isAvailable = false;
console.log(stronger.getInfo());
console.log(p1.getInfo());
console.log(stronger instanceof MediaContent);

const gym = new Playlist(1, 'Для зала');
[stronger, loseYourself, praiseTheLord, p1].forEach(item => gym.addItem(item));
const evening = new Playlist(2, 'Вечерний');
[goldDigger, fashionKilla, withoutMe, p2].forEach(item => evening.addItem(item));
console.log(gym.itemsCount, gym.getTotalDuration());
try { gym.addItem(stronger); } catch (e) { console.log(e.message); }
try { gym.addItem({}); } catch (e) { console.log(e.message); }
gym.items.push('мусор');
console.log(gym.itemsCount);
console.log(gym.hasItem(loseYourself.id), gym.findItem(loseYourself.id).getInfo());
gym.removeItem(loseYourself.id);
console.log(gym.hasItem(loseYourself.id), gym.itemsCount);
gym.clear();
console.log(gym.itemsCount);

const player = new Player();
player.loadPlaylist(evening);
player.play();
player.pause();
player.play();
player.next();
player.next();
player.next();
player.previous();
player.volume = 80;
try { player.volume = 150; } catch (e) { console.log(e.message); }
console.log(player.status, player.volume);

[stronger, p1, goldDigger, p2, fashionKilla, loseYourself, withoutMe].forEach(item => console.log(item.getInfo()));