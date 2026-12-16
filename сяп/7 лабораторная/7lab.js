//1
function Product(id, title, price, category) 
{
    if (typeof price != 'number' || !isFinite(price) || price <= 0)
    {
        throw new Error('Цена должна быть положительным числом');
    }
    this.id = id;
    this.title = title;
    this.price = price; 
    this.category = category;
    this.isAvailable = true;
    this.getInfo = function (){
        return `id: ${this.id}, товар: ${this.title}, категория: ${this.category}, цена: ${this.price}, ` + (this.isAvailable ? 'есть в наличии' : 'нет в наличии');
    }
    this.changePrice = function (newPrice){
        if (typeof newPrice != 'number' || !isFinite(newPrice) || newPrice <= 0)
        {
            return false;
        }
        else
        {
            this.price = newPrice;
            return true;
        }
        
    }
    this.applyDiscount = function (percent){
        if(typeof percent != 'number' || !isFinite(percent) || percent < 0 || percent > 100)
        {
            return false;
        }
        else
        {
            this.price = Math.round(this.price * (100 - percent)) / 100;
            return true;
        }
    }
    this.disable = function(){
        this.isAvailable = false;
    }
    this.enable = function(){
        this.isAvailable = true;
    }
}
const laptop = new Product(1, 'Ноутбук', 2500, 'Электроника');
const phone = new Product(2, 'Телефон', 1800, 'Электроника');
console.log(laptop.getInfo());
console.log(phone.getInfo());
laptop.changePrice(2250);
phone.applyDiscount(25);
laptop.disable();
phone.disable();
phone.enable();
console.log(laptop.getInfo());
console.log(phone.getInfo());
laptop.enable()
//2
function ShoppingCart(customerName)
{
    this.customerName = customerName;
    this.currency = 'BYN';
    this.items = [];
    this.discount = 0;
    this.addItem = function(product, quantity){
        if (!product || product.isAvailable === false) return false;
        if (!Number.isInteger(quantity) || quantity <= 0) return false;
        const existing = this.items.find((item) => item.id === product.id);
        if (existing)
        {
            existing.quantity += quantity;
        }
        else
        {
            this.items.push({
                id: product.id,
                title: product.title,
                price: product.price,
                quantity: quantity,
            });
        }
        return true;
    }
    this.removeItem = function (productId){
        const before = this.items.length;
        this.items = this.items.filter((item) => item.id !== productId);
        return this.items.length < before;
    }
    this.changeQuantity = function(productId, quantity){
        if (!Number.isInteger(quantity) || quantity <= 0) return false;
        const item = this.items.find((item) => item.id === productId);
        if (!item) return false;
        item.quantity = quantity;
        return true; 
    }
    this.setDiscount = function (percent){
        if(typeof percent != 'number' || !isFinite(percent) || percent < 0 || percent > 100)
        {
            return false;
        }
        this.discount = percent;
        return true;
    }
    this.getTotalBeforeDiscount = function () {
        return this.items.reduce((sum, item) => sum + item.quantity * item.price, 0);
    }
    this.getTotal = function (){
        const total = this.getTotalBeforeDiscount() * (100 - this.discount) / 100;
        return Math.round(total * 100) / 100;
    }
    this.getSummary = function () {
    return this.items.map((item) => `${item.title}: ${item.quantity} шт. × ${item.price} = ` +
        `${item.price * item.quantity} ${this.currency}`
    );
    }
}

const cart1 = new ShoppingCart('Иван');
const cart2 = new ShoppingCart('Григорий');
cart1.addItem(laptop, 1);
cart1.addItem(laptop, 2);
cart1.addItem(phone, 1);
cart2.addItem(phone, 1);
console.log(cart1.items.length, cart2.items.length);   
console.log(cart1.getSummary());
cart1.setDiscount(10);
console.log(cart1.getTotalBeforeDiscount(), cart1.getTotal());  
phone.disable();
console.log(cart2.addItem(phone, 1));      
console.log(cart1.addItem(laptop, 1.5));   
cart1.changeQuantity(1, 1);
cart1.removeItem(2);
console.log(cart1.getSummary(), laptop.price);

//3
function DeliveryTariff(title, basePrice, pricePerKilogram, maxWeight)
{
    this.title = title;
    this.basePrice = basePrice;
    this.pricePerKilogram = pricePerKilogram;
    this.maxWeight = maxWeight;
    this.canDeliver = function (weight) {
        return typeof weight === 'number' && isFinite(weight) && weight > 0 && weight <= this.maxWeight;   
    }
    this.calculate = function (weight){
        if (!this.canDeliver(weight)) return null;
        const cost = this.basePrice + this.pricePerKilogram * weight;
        return Math.round(cost * 100) / 100;
    }
    this.getInfo = function (weight){
        const cost = this.calculate(weight);
    if (cost === null) return `${this.title}: доставка недоступна (вес: ${weight}, максимум: ${this.maxWeight} кг)`;
    return `${this.title}: вес ${weight} кг, стоимость доставки ${cost} BYN`;
    }
}

const courier = new DeliveryTariff('Курьер', 10, 2, 20);
const post = new DeliveryTariff('Почта', 5, 1, 10);
console.log(courier.calculate(5), post.calculate(5));    
console.log(courier.calculate(25), courier.calculate(-1)); 
console.log(courier.getInfo(5));
console.log(post.getInfo(50));

//4
const interfaceSettings = {
    _theme: 'light',
    _fontSize: 16,
    _language: 'ru',
    get theme()
    {
        return this._theme;
    },
    set theme(value)
    {
        if (value === 'light' || value === 'dark')
        {
            this._theme = value;
        }
    },
    get fontSize()
    {
        return this._fontSize;
    },
    set fontSize(value)
    {
        if (Number.isInteger(value) && value >= 12 && value <= 32)
        {
            this._fontSize = value;
        }
    },
    get language()
    {
        return this._language;
    },
    set language(value)
    {
        if (value === 'ru' || value === 'en' || value === 'be')
        {
            this._language = value;
        }
    },
    get cssClasses () 
    {
        return `theme-${this._theme} font-${this._fontSize} lang-${this._language}`;
    },
    get summary() 
    {
        return `Тема: ${this._theme}, размер шрифта: ${this._fontSize}px, язык: ${this._language}`;
    },
    reset()
    {
        this.theme = 'light';
        this.fontSize = 16;
        this.language = 'ru';
    },
};

interfaceSettings.theme = 'dark';
interfaceSettings.fontSize = 100;          
interfaceSettings.language = 'xx';         
console.log(interfaceSettings.cssClasses);
console.log(interfaceSettings.summary);
interfaceSettings.reset();
console.log(interfaceSettings.summary);

//5
const player = {
    tracks: [
        {
        id: 1,
        title: 'Midnight City',
        artist: 'M83',
        },
        {
        id: 2,
        title: 'Instant Crush',
        artist: 'Daft Punk',
        },
        {
        id: 3,
        title: 'Intro',
        artist: 'The xx',
        },
    ],
    _currentTrackIndex: 0,
    _volume: 50,
    isPlaying: false,
    get currentTrack()
    {
        return this.tracks[this._currentTrackIndex];
    },
    get volume()
    {
        return this._volume;
    },
    set volume(value)
    {
        if (Number.isInteger(value) && value >= 0 && value <= 100)
        {
            this._volume = value;
        }
    },
    get status()
    {
        const state = this.isPlaying ? 'Играет' : 'Пауза';
        return `${state}: ${this.currentTrack.title} — ${this.currentTrack.artist}, ` + `громкость: ${this._volume}`;
    },
    play() 
    {
        this.isPlaying = true;
    },
    pause() 
    {
        this.isPlaying = false;
    },
    next() 
    {
        this._currentTrackIndex = (this._currentTrackIndex + 1) % this.tracks.length;
    },
    previous() 
    {
        this._currentTrackIndex = (this._currentTrackIndex - 1 + this.tracks.length) % this.tracks.length;
    },
};

console.log(player.status);
player.play();
player.previous();                         
console.log(player.currentTrack.title);    
player.next();                             
console.log(player.currentTrack.title);    
player.volume = 80;
player.volume = 150;                       
player.volume = 12.5;                      
console.log(player.volume);                
player.pause();
console.log(player.status);