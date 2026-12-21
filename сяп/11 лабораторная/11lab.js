class MediaContent {
  static #createdCount = 0;
  #id;
  #title;
  #duration;
  #filePath;
  #isAvailable;
  constructor(title, duration, filePath, isAvailable = true) {
    if (typeof title !== "string" || title.trim() === "") {
      throw new Error("Название не может быть пустым");
    }
    if (
      typeof duration !== "number" ||
      !Number.isFinite(duration) ||
      duration <= 0
    ) {
      throw new Error("Продолжительность должна быть положительным числом");
    }
    MediaContent.#createdCount++;
    this.#id = MediaContent.#createdCount;
    this.#title = title;
    this.#duration = duration;
    this.#filePath = filePath;
    this.#isAvailable = isAvailable;
  }
  get id() {
    return this.#id;
  }
  get title() {
    return this.#title;
  }
  get duration() {
    return this.#duration;
  }
  get filePath() {
    return this.#filePath;
  }
  get formattedDuration() {
    const minutes = Math.floor(this.#duration / 60);
    const seconds = Math.floor(this.#duration % 60);
    return `${String(minutes).padStart(2, "0")}:${String(seconds).padStart(2, "0")}`;
  }
  get isAvailable() {
    return this.#isAvailable;
  }
  set isAvailable(value) {
    this.#isAvailable = value;
  }
  getInfo() {
    return `${this.#title}, ${this.formattedDuration}`;
  }
  static getCreatedCount() {
    return MediaContent.#createdCount;
  }
}

class Track extends MediaContent {
  #artist;
  #album;
  #genre;
  #cover;
  constructor(
    title,
    duration,
    filePath,
    artist,
    album,
    genre,
    isAvailable = true,
    cover = null,
  ) {
    super(title, duration, filePath, isAvailable);
    this.#artist = artist;
    this.#album = album;
    this.#genre = genre;
    this.#cover = cover;
  }
  get artist() {
    return this.#artist;
  }
  get album() {
    return this.#album;
  }
  get genre() {
    return this.#genre;
  }
  get cover() {
    return this.#cover;
  }
  getInfo() {
    return `Композиция: ${this.title} — ${this.#artist}, ${this.formattedDuration}`;
  }
}
class PodcastEpisode extends MediaContent {
  #author;
  #podcastName;
  #episodeNumber;
  constructor(
    title,
    duration,
    filePath,
    author,
    podcastName,
    episodeNumber,
    isAvailable = true,
  ) {
    super(title, duration, filePath, isAvailable);
    this.#author = author;
    this.#podcastName = podcastName;
    this.#episodeNumber = episodeNumber;
  }
  get author() {
    return this.#author;
  }
  get podcastName() {
    return this.#podcastName;
  }
  get episodeNumber() {
    return this.#episodeNumber;
  }
  getInfo() {
    return `Подкаст: ${this.#podcastName}, выпуск ${this.#episodeNumber} — ${this.title}`;
  }
}

class Playlist {
  #id;
  #name;
  #items = [];
  constructor(id, name, description = "", access = "private") {
    if (typeof name !== "string" || name.trim() === "") {
      throw new Error("Название плейлиста не должно быть пустым");
    }
    this.#id = id;
    this.#name = name;
    this.description = description;
    this.access = access;
  }
  get id() {
    return this.#id;
  }
  get name() {
    return this.#name;
  }
  set name(value) {
    this.#name = value;
  }
  get items() {
    return [...this.#items];
  }
  get itemsCount() {
    return this.#items.length;
  }
  addItem(item) {
    if (!(item instanceof MediaContent)) {
      throw new Error("Не является экземпляром класса MediaContent");
    }
    if (this.#items.includes(item)) {
      throw new Error(`Элемент ${item.title} уже есть в плейлисте`);
    }
    this.#items.push(item);
  }
  removeItem(id) {
    const index = this.#items.findIndex((item) => item.id === id);
    if (index === -1) return false;
    this.#items.splice(index, 1);
    return true;
  }
  findItem(id) {
    return this.#items.find((item) => item.id === id);
  }
  hasItem(id) {
    return this.#items.some((item) => item.id === id);
  }
  clear() {
    this.#items = [];
  }
  getTotalDuration() {
    return this.#items.reduce((sum, item) => sum + item.duration, 0);
  }
}

class Player {
  #items = [];
  #currentIndex = -1;
  #volume = 50;
  #status = "stopped";
  #position = 0;
  #timerId = null;
  #onTick;
  constructor(onTick) {
    this.#onTick = onTick;
  }
  get position() {
    return this.#position;
  }
  #stopTimer() {
    clearInterval(this.#timerId);
    this.#timerId = null;
  }
  get currentItem() {
    return this.#items[this.#currentIndex];
  }
  get status() {
    return this.#status;
  }
  get volume() {
    return this.#volume;
  }
  set volume(value) {
    if (!Number.isInteger(value) || value < 0 || value > 100) {
      throw new Error("Громкость должна быть целым числом от 0 до 100");
    }
    this.#volume = value;
    console.log(`Громкость: ${value}`);
  }
  loadPlaylist(playlist, trackId) {
    if (!(playlist instanceof Playlist)) {
      throw new Error("Плэйлист должен наследоваться от класса Playlist");
    }
    this.#stopTimer();
    this.#position = 0;
    this.#items = playlist.items.filter(item => item.isAvailable);
    this.#currentIndex = trackId === undefined ? (this.#items.length > 0 ? 0 : -1) : this.#items.findIndex(item => item.id === trackId);
    this.#status = "stopped";
    console.log(
      `Загружен плейлист «${playlist.name}» (элементов: ${this.#items.length})`,
    );
  }
  play() {
    const item = this.currentItem;
    if (!item) {
      console.log("Плейлист пуст");
      return;
    }
    if (!item.isAvailable) {
      this.#status = "stopped";
      console.log(`Элемент «${item.title}» недоступен`);
      return;
    }
    this.#status = "playing";
    if (this.#timerId === null) {
    this.#timerId = setInterval(() => {
      this.#position++;
      if (this.#position >= this.currentItem.duration) this.next();
      this.#onTick?.();
    }, 1000);
    }
    console.log(`Играет: ${item.getInfo()}`);
  }
  pause() {
    if (this.#status !== "playing") {
      console.log("Ничего не играет");
      return;
    }
    this.#stopTimer();
    this.#status = "paused";
    console.log(`Пауза: ${this.currentItem.title}`);
  }
  next() {
        if (this.#items.length === 0) return;
        this.#currentIndex = (this.#currentIndex + 1) % this.#items.length;
        this.#position = 0;
        this.play();
  }
  previous() {
        if (this.#items.length === 0) return;
        this.#currentIndex = this.#currentIndex > 0 ? this.#currentIndex - 1 : this.#items.length - 1;
        this.#position = 0;
        this.play();
  }
}

const stronger = new Track(
  "Stronger",
  311,
  "audio/stronger.mp3",
  "Kanye West",
  "Graduation",
  "Hip-Hop",
);
const goldDigger = new Track(
  "Gold Digger",
  208,
  "audio/gold_digger.mp3",
  "Kanye West",
  "Late Registration",
  "Hip-Hop",
);
const praiseTheLord = new Track(
  "Praise the Lord (Da Shine)",
  205,
  "audio/praise_the_lord.mp3",
  "A$AP Rocky",
  "Testing",
  "Hip-Hop",
);
const fashionKilla = new Track(
  "Fashion Killa",
  250,
  "audio/fashion_killa.mp3",
  "A$AP Rocky",
  "Long.Live.A$AP",
  "Hip-Hop",
);
const loseYourself = new Track(
  "Lose Yourself",
  326,
  "audio/lose_yourself.mp3",
  "Eminem",
  "8 Mile",
  "Rap",
);
const withoutMe = new Track(
  "Without Me",
  290,
  "audio/without_me.mp3",
  "Eminem",
  "The Eminem Show",
  "Rap",
);
const p1 = new PodcastEpisode(
  "Как работает браузер",
  2700,
  "audio/web_12.mp3",
  "Иван Петров",
  "Web Inside",
  12,
);
const p2 = new PodcastEpisode(
  "Что такое прототипы",
  2310,
  "audio/web_13.mp3",
  "Иван Петров",
  "Web Inside",
  13,
);
fashionKilla.isAvailable = false;
console.log(stronger.getInfo());
console.log(p1.getInfo());
console.log(stronger instanceof MediaContent);

const gym = new Playlist(1, "Для зала");
[stronger, loseYourself, praiseTheLord, p1].forEach((item) =>
  gym.addItem(item),
);
const evening = new Playlist(2, "Вечерний");
[goldDigger, fashionKilla, withoutMe, p2].forEach((item) =>
  evening.addItem(item),
);
console.log(gym.itemsCount, gym.getTotalDuration());
try {
  gym.addItem(stronger);
} catch (e) {
  console.log(e.message);
}
try {
  gym.addItem({});
} catch (e) {
  console.log(e.message);
}
gym.items.push("мусор");
console.log(gym.itemsCount);
console.log(
  gym.hasItem(loseYourself.id),
  gym.findItem(loseYourself.id).getInfo(),
);
gym.removeItem(loseYourself.id);
console.log(gym.hasItem(loseYourself.id), gym.itemsCount);
gym.clear();
console.log(gym.itemsCount);

[stronger, p1, goldDigger, p2, fashionKilla, loseYourself, withoutMe].forEach(
  (item) => console.log(item.getInfo()),
);

const catalogEl = document.querySelector("#catalog");
const catalogCountEl = document.querySelector("#catalog-count");
const playlistEl = document.querySelector("#playlist");
const playlistInfoEl = document.querySelector("#playlist-info");
function createTrackCard(track) {
  const card = document.createElement("article");
  card.dataset.trackId = track.id;
  let cover;
  if (track.cover) {
    cover = document.createElement("img");
    cover.src = track.cover;
    cover.alt = track.title;
  } else {
    cover = document.createElement("div");
    cover.textContent = "*";
  }
  const title = document.createElement("h3");
  title.textContent = track.title;
  const artist = document.createElement("p");
  artist.textContent = `Исполнитель: ${track.artist}`;
  const album = document.createElement("p");
  album.textContent = `Альбом: ${track.album || "не указан"}`;
  const genre = document.createElement("p");
  genre.textContent = `Жанр: ${track.genre}`;
  const duration = document.createElement("p");
  duration.textContent = `Продолжительность: ${track.formattedDuration}`;
  const playBtn = document.createElement("button");
  playBtn.textContent = "Воспроизвести";
  playBtn.dataset.action = 'play';
  playBtn.disabled = !track.isAvailable;
  const addBtn = document.createElement("button");
  const inPlaylist = myPlaylist.hasItem(track.id);
  addBtn.dataset.action = inPlaylist ? 'remove' : 'add';
  addBtn.textContent = inPlaylist ? "Удалить из плейлиста" : "Добавить в плейлист";
  const favoriteBtn = document.createElement("button");
  favoriteBtn.type = "button";
  favoriteBtn.dataset.action = "favorite";
  favoriteBtn.disabled = favoriteTrackIds.has(track.id);
  favoriteBtn.textContent = favoriteBtn.disabled ? "В избранном" : "Добавить в избранное";
  card.append(cover, title, artist, album, genre, duration, playBtn, addBtn, favoriteBtn);
  return card;
}
function renderCatalog(tracks) {
  catalogEl.replaceChildren();
  catalogCountEl.textContent = `Количество композиций: ${tracks.length}`;
  if (tracks.length === 0) {
    catalogEl.textContent = "Каталог пуст";
    return;
  }
  const fragment = document.createDocumentFragment();
  for (const track of tracks) {
    fragment.append(createTrackCard(track));
  }
  catalogEl.append(fragment);
}
function renderPlaylist(playlist) {
  const items = playlist.items;
  const total = playlist.getTotalDuration();
  const minutes = Math.floor(total / 60);
  const seconds = total % 60;
  playlistEl.replaceChildren();
  playlistInfoEl.textContent = `Элементов: ${items.length}, общая продолжительность: ${minutes} мин ${seconds} с`;
  if (items.length === 0) {
    playlistEl.textContent = "В плейлисте пока нет композиций";
    return;
  }
  const fragment = document.createDocumentFragment();
  items.forEach((item, index) => {
    const li = document.createElement("li");
    li.dataset.trackId = item.id;
    const number = document.createElement("span");
    number.textContent = `${index + 1}. `;
    const title = document.createElement("span");
    title.textContent = item.title;
    const author = document.createElement("span");
    author.textContent = ` — ${item instanceof Track ? item.artist : item.author} `;
    const duration = document.createElement("span");
    duration.textContent = `(${item.formattedDuration}) `;
    const removeBtn = document.createElement("button");
    removeBtn.textContent = "Удалить";
    removeBtn.dataset.action = 'remove';
    li.append(number, title, author, duration, removeBtn);
    fragment.append(li);
  });
  playlistEl.append(fragment);
}
const tracks = [
  new Track("Stronger", 311, "audio/stronger.mp3", "Kanye West", "Graduation", "Hip-Hop"),
  new Track("Gold Digger", 208, "audio/gold_digger.mp3", "Kanye West", "Late Registration", "Hip-Hop"),
  new Track("Fashion Killa", 250, "audio/fashion_killa.mp3", "A$AP Rocky", "Long.Live.A$AP", "Hip-Hop", false),
  new Track("Lose Yourself", 326, "audio/lose_yourself.mp3", "Eminem", "8 Mile", "Rap", true, "covers/lose_yourself.jpg",),
  new Track("Without Me", 290, "audio/without_me.mp3", "Eminem", "", "Rap"),
];
const podcast = new PodcastEpisode(
  "Js простым языком",
  2700,
  "audio/web_12.mp3",
  "Иван Петров",
  "Web Inside",
  12,
);
const catalogPlaylist = new Playlist(2, 'Каталог');

tracks.forEach(track => catalogPlaylist.addItem(track));
function handleTrackAction(event)
{
    const button = event.target.closest('button[data-action]');
    if (!button) return;
    const row = button.closest('[data-track-id]');
    if (!row) return;
    const id = Number(row.dataset.trackId);
    const track = tracks.find(item => item.id === id);
    switch (button.dataset.action)
    {
        case 'play':
            if (track?.isAvailable)
            {
                player.loadPlaylist(catalogPlaylist, id);
                player.play();
                renderPlayer();
            }
            return;
        case "favorite":
            if (!track) return;
            favoriteTrackIds.add(id);
            updateCatalog();
            saveState();
            return;
        case 'add':
            if (!track) return;
            if (myPlaylist.hasItem(id)) {
                playlistErrorEl.textContent = "Композиция уже добавлена в плейлист";
                return;
            }
            myPlaylist.addItem(track);
            break;
        case 'remove':
            if (!myPlaylist.removeItem(id)) return;
            break;
        default:
            return;
    }
    playlistErrorEl.textContent = "";
    if (player.status === "stopped") {
        player.loadPlaylist(myPlaylist);
        renderPlayer();
    }
    renderPlaylist(myPlaylist);
    updateCatalog();
    saveState();
}
catalogEl.addEventListener('click', handleTrackAction);
playlistEl.addEventListener('click', handleTrackAction);

const player = new Player(renderPlayer);
const nowPlayingEl = document.querySelector('#now-playing');
const playPauseEl = document.querySelector("#play-pause");
const statusLabels = {
    stopped : "Остановленно",
    playing : "Воспроизводится",
    paused : "Пауза" 
};
function renderPlayer() 
{
  const item = player.currentItem;
  nowPlayingEl.textContent = item ? `${item.title} - ${item.artist ?? item.author} | ${item.formattedDuration} | ${statusLabels[player.status]} | ${player.position} с` : "Ничего не играет";
  playPauseEl.textContent = player.status === "playing" ? "Пауза" : "Воспроизвести";
}
playPauseEl.addEventListener("click", () => {
    if (player.status === "playing") player.pause();
    else player.play();
    renderPlayer();
});
document.querySelector("#previous").addEventListener("click", () => {
  player.previous();
  renderPlayer();
});
document.querySelector("#next").addEventListener("click", () => {
  player.next();
  renderPlayer();
});

const searchEl = document.querySelector("#search");
const genreEl = document.querySelector("#genre-filter");
const sortEl = document.querySelector("#sort");
let query = "";
const filterBy = (property) => (value) => (items) => items.filter((item) => item[property] === value);
const filterByGenre = filterBy("genre");
const sortBy = {
  title: (a, b) => a.title.localeCompare(b.title),
  artist: (a, b) => a.artist.localeCompare(b.artist),
  duration: (a, b) => a.duration - b.duration
};
function updateCatalog() {
  const genre = genreEl.value;
  const genreTracks = genre ? filterByGenre(genre)(tracks) : tracks;
  const filteredTracks = genreTracks.filter((track) => {
  const matchesSearch = track.title.toLowerCase().includes(query) || track.artist.toLowerCase().includes(query);
  return matchesSearch && (!favoritesOnlyEl.checked || favoriteTrackIds.has(track.id));});
  filteredTracks.sort(sortBy[sortEl.value]);
  renderCatalog(filteredTracks);
}
searchEl.addEventListener("input", (event) => {
  query = event.target.value.trim().toLowerCase();
  updateCatalog();
});
genreEl.addEventListener("change", updateCatalog);
sortEl.addEventListener("change", () => {updateCatalog(); saveState();});

function debounce(callback, delay) {
  let timerId = null;
  return function (...args) {
    clearTimeout(timerId);
    timerId = setTimeout(() => {
      callback.apply(this, args);
    }, delay);
  };
}
function searchTracks(value) {
  query = value.trim().toLowerCase();
  updateCatalog();
}
const handleSearch = debounce(searchTracks, 500);
searchEl.addEventListener("input", (event) => {handleSearch(event.target.value);});

const volumeEl = document.querySelector("#volume");
const volumeValueEl = document.querySelector("#volume-value");
volumeEl.addEventListener("input", () => {
  player.volume = volumeEl.valueAsNumber;
  volumeValueEl.textContent = `${player.volume}%`;
  saveState();
});

//1
const playlistForm = document.forms["playlist-form"];
const playlistErrorEl = document.querySelector("#playlist-error");
playlistForm.addEventListener("submit", (event) => {
  event.preventDefault();
  const fields = playlistForm.elements;
  const name = validatePlaylistName(fields.namedItem("name").value);
  if(name === null) return;
  const description = fields.namedItem("description").value.trim();
  const access = fields.namedItem("access").value;
  const playlist = createPlaylist(name, description, access);
  playlistForm.reset();
  activatePlaylist(playlist);
});

//2 
let myPlaylist = new Playlist(1, "Мой плейлист");
myPlaylist.addItem(tracks[0]);
myPlaylist.addItem(tracks[1]);
myPlaylist.addItem(podcast);
const playlists = new Map([[myPlaylist.id, myPlaylist]]);
let nextPlaylistId = myPlaylist.id + 1;
const activePlaylistEl = document.querySelector("#active-playlist");

function validatePlaylistName(value, currentId) {
  const name = value.trim();
  let error = "";

  if (!name) {
    error = "Введите название плейлиста.";
  } else if (name.length < 2 || name.length > 40) {
    error = "Название должно содержать от 2 до 40 символов.";
  } else if ([...playlists.values()].some((playlist) => playlist.id !== currentId && playlist.name === name)) 
  {
    error = "Плейлист с таким названием уже существует.";
  }

  playlistErrorEl.textContent = error;
  return error ? null : name;
}

function createPlaylist(name, description = "", access = "private") {
  const playlist = new Playlist(nextPlaylistId++, name, description, access);
  playlists.set(playlist.id, playlist);
  return playlist;
}
function renderPlaylists() {
  activePlaylistEl.replaceChildren();
  for (const playlist of playlists.values()) {
    activePlaylistEl.add(new Option(playlist.name, playlist.id));
  }
  activePlaylistEl.value = String(myPlaylist.id);
  renderPlaylist(myPlaylist);
  updateCatalog();
}
function activatePlaylist(playlist) {
  myPlaylist = playlist;
  playlistErrorEl.textContent = "";
  player.loadPlaylist(myPlaylist);
  renderPlayer();
  renderPlaylists();
  saveState();
}
activePlaylistEl.addEventListener("change", () => {
  activatePlaylist(playlists.get(Number(activePlaylistEl.value)));
});
document.querySelector("#rename-playlist").addEventListener("click", () => {
  const answer = prompt("Новое название", myPlaylist.name);
  if (answer === null) return;

  const name = validatePlaylistName(answer, myPlaylist.id);
  if (name === null) return;

  myPlaylist.name = name;
  renderPlaylists();
  saveState();
});
document.querySelector("#delete-playlist").addEventListener("click", () => {
  playlists.delete(myPlaylist.id);
  const next = playlists.values().next().value ?? createPlaylist("Мой плейлист");
  activatePlaylist(next);
});

//3
const favoriteTrackIds = new Set();
const favoritesOnlyEl = document.querySelector("#favorites-only");
favoritesOnlyEl.addEventListener("change", updateCatalog);

//4
const STORAGE_KEY = "lab11";
function saveState() {
  const state = {
    playlists: Array.from(playlists.values(), playlist => ({
      id: playlist.id,
      name: playlist.name,
      description: playlist.description,
      access: playlist.access,
      trackIds: playlist.items.map(item => item.id)
    })),
    favoriteTrackIds: [...favoriteTrackIds],
    activePlaylistId: myPlaylist.id,
    volume: player.volume,
    sort: sortEl.value
  };
  localStorage.setItem(STORAGE_KEY, JSON.stringify(state));
}

//5
function restorePlaylist(data, catalog) {
  const playlist = new Playlist(data.id, data.name, data.description, data.access);
  for (const id of data.trackIds) {
    const item = catalog.find(item => item.id === id);
    if (item && !playlist.hasItem(id)) {
      playlist.addItem(item);
    }
  }
  return playlist;
}
function restoreState() {
  const json = localStorage.getItem(STORAGE_KEY);
  if (json === null) return;
  let state;
  try {
    state = JSON.parse(json);
  } catch {
    return;
  }
  if (!Array.isArray(state?.playlists)) return;
  const catalog = [...tracks, podcast];
  const restored = new Map();
  for (const data of state.playlists) {
    if (!Number.isSafeInteger(data?.id) || typeof data.name !== "string" || !data.name.trim() || !Array.isArray(data.trackIds)) continue;
    const playlist = restorePlaylist(data, catalog);
    restored.set(playlist.id, playlist);
  }
  if (restored.size > 0) {
    playlists.clear();
    for (const [id, playlist] of restored) {
      playlists.set(id, playlist);
      nextPlaylistId = Math.max(nextPlaylistId, id + 1);
    }
    myPlaylist = playlists.get(state.activePlaylistId) ?? playlists.values().next().value;
  }
  if (Array.isArray(state.favoriteTrackIds)) {
    favoriteTrackIds.clear();
    for (const id of state.favoriteTrackIds) {
      if (tracks.some(track => track.id === id)) {
        favoriteTrackIds.add(id);
      }
    }
  }
  if (Number.isInteger(state.volume) && state.volume >= 0 && state.volume <= 100) {
    player.volume = state.volume;
  }
  if (Object.hasOwn(sortBy, state.sort)) {
    sortEl.value = state.sort;
  }
}
restoreState();

volumeEl.value = player.volume;
volumeValueEl.textContent = `${player.volume}%`;

player.loadPlaylist(myPlaylist);
renderPlayer();
renderPlaylists();