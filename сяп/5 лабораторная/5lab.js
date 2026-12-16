//1
function debounce(callback, delay)
{
    let timerId = null;
    return function (...args){
        clearTimeout(timerId);
        timerId = setTimeout(()=>{
            callback.apply(this, args);
        }, delay);
    };
}

function searchEvents(query) {
  console.log(`Выполняется поиск: ${query}`);
}

const debouncedSearch = debounce(searchEvents, 500);

debouncedSearch('j');
debouncedSearch('ja');
debouncedSearch('javascript');

const searchInput = document.querySelector('#search');
const handleSearch = debounce(searchEvents, 500);
searchInput.addEventListener('input', (event) => {
  handleSearch(event.target.value);
});

//2
function once(callback)
{
    let called = false;
    let result;
    return function (...args){
        if (!called){
            called = true;
            result = callback(args);
        }
        return result;
    };
}

function submitForm() {
  console.log('Форма отправлена');
}

const submitOnce = once(submitForm);

submitOnce();
submitOnce();
submitOnce();
const initialize = once(() => {
  return 'Приложение инициализировано';
});

console.log(initialize());
console.log(initialize());

//3
const filterBy = (property) => (value) => (items) => items.filter((item) => item[property] === value);

const events = [
  {
    id: 1,
    title: 'JavaScript Meetup',
    category: 'education',
    isActive: true,
  },
  {
    id: 2,
    title: 'University Run',
    category: 'sport',
    isActive: false,
  },
  {
    id: 3,
    title: 'React Workshop',
    category: 'education',
    isActive: true,
  },
];

const filterByCategory = filterBy('category');
const filterEducationEvents = filterByCategory('education');
console.log(filterEducationEvents(events));

//4
const users = [
  'Анна',
  'Иван',
  'Мария',
  'Алексей',
  'Ольга',
  'Максим',
  'Елена',
];

function* createBatches(items, batchSize){
    if (!Number.isInteger(batchSize) || batchSize <= 0)
    {
        throw new Error('batchSize должен быть положительным целым числом');
    }
    for (let i = 0; i < items.length; i += batchSize)
    {
        yield items.slice(i, i + batchSize);
    }
}

const batches = createBatches(users, 3);
console.log(batches.next());
console.log(batches.next());
console.log(batches.next());
console.log(batches.next());

for (const batch of createBatches(users, 3)) {
  console.log('Обрабатывается порция:', batch);
}

//5
function createRegistrationHandler(eventId, callback) {
  return function (event) {
    callback(eventId, event); 
  };
}

function registerForEvent(eventId, event) {
  console.log(`Регистрация на мероприятие ${eventId}`);
  if (event) {
    console.log('Тип события:', event.type);
  }
}

const handleFirstEvent = createRegistrationHandler(101, registerForEvent);
const handleSecondEvent = createRegistrationHandler(205, registerForEvent);

handleFirstEvent(); 
handleSecondEvent();

const button = document.querySelector('#register-button');
button.addEventListener(
  'click',
  createRegistrationHandler(101, registerForEvent)
);
