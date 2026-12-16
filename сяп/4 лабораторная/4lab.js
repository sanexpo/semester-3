//1
const categories = new Set();
function addCategory(category) {
  categories.add(category);
}
function removeCategory(category) {
  return categories.delete(category);
}
function hasCategory(category) {
  return categories.has(category);
}
function getCategoriesCount() {
  return categories.size;
}
function getCategories() {
  return [...categories].sort((a, b) => a.localeCompare(b, "ru"));
}
addCategory("Спорт");
addCategory("Образование");
addCategory("Развлечения");
addCategory("Спорт");
console.log("\nЗадние 1"); 
console.log("Количество категорий:", getCategoriesCount());
console.log('Есть "Спорт":', hasCategory("Спорт"));
console.log('Есть "Музыка":', hasCategory("Музыка"));
console.log('Удаление "Спорт":', removeCategory("Спорт"));
console.log("Категории (по алфавиту):", getCategories());

//2
const events = [
  {
    id: 1,
    title: 'Вечер настольных игр',
    category: 'Развлечения',
    participants: 24,
    isActive: true,
  },
  {
    id: 2,
    title: 'Frontend Meetup',
    category: 'Образование',
    participants: 40,
    isActive: true,
  },
  {
    id: 3,
    title: 'Осенний забег',
    category: 'Спорт',
    participants: 18,
    isActive: false,
  },
];
const findEventById = (list, id) => list.find(list => list.id === id);
const getActiveEvents = (list) => list.filter(list => list.isActive === true);
const filterByCategory = (list, category) => list.filter(list => list.category === category);
const hasEmptyEvents = (list) => list.find(list => list.participants === 0);
const sortByParticipants = (list) =>
  [...list].sort((a, b) => (b.participants - a.participants));
const getTitles = (list) => list.map(list => list.title);
const getTotalParticipants = (list) => list.reduce((sum, list) => sum += list.participants);
console.log('\nЗадание 2');
console.log('Поиск по id=2:', findEventById(events, 2));
console.log('Активные:', getActiveEvents(events).map(e => e.title));
console.log('Категория "Спорт":', filterByCategory(events, 'Спорт').map(e => e.title));
console.log('Есть мероприятия без участников:', hasEmptyEvents(events));
console.log('По убыванию участников:', sortByParticipants(events).map(e => `${e.title} (${e.participants})`));
console.log('Названия:', getTitles(events));
console.log('Всего участников:', getTotalParticipants(events));
/*const eventm = new Map();
for (let i = 0; i < 3; i++)
{
  eventm.set(events[i].id, events[i]);
}
console.log(eventm);
*/
//3
const registrations = new Map();

registrations.set(1, {
  title: 'Вечер настольных игр',
  participants: 2,
  price: 10,
});
function addRegistration(id, title, participants, price){
  if(registrations.has(id))
  {
    registrations.get(id).participants += participants;
  }
  else
  {
    registrations.set(id, {title, participants, price});
  }
}
const hasRegistration = (id) => registrations.has(id);
const removeRegistration = (id) => registrations.delete(id);
function setParticipants(id, participants){
  const reg = registrations.get(id);
  if(!reg) return false;
  reg.participants = participants;
  return true;
}
function setPrice(id, price){
  const reg = registrations.get(id);
  if(!reg) return false;
  reg.price = price;
  return true;
}
const getRegistrationsCount = () => registrations.size;
function getTotalTickets() {
  let total = 0;
  for (const reg of registrations.values()) total += reg.participants;
  return total;
}
function getTotalCost() {
  let total = 0;
  for (const { participants, price } of registrations.values()) total += participants * price;
  return total;
}
console.log('\nЗадание 3');
addRegistration(2, 'Frontend Meetup', 3, 25);
addRegistration(1, 'Вечер настольных игр', 1, 10); 
console.log('Регистрация id=1:', registrations.get(1));
console.log('Есть регистрация id=2:', hasRegistration(2));
setParticipants(2, 4);
setPrice(2, 30);
console.log('Регистраций:', getRegistrationsCount());
console.log('Всего билетов:', getTotalTickets());
console.log('Итоговая стоимость:', getTotalCost());
for (const [id, reg] of registrations) console.log(id, '->', reg);
console.log('Удаление id=2:', removeRegistration(2));
console.log('Регистраций после удаления:', getRegistrationsCount());

//4
const statistics = {
  education: 12,
  sport: 8,
  entertainment: 15,
};
console.log('\nЗадание 4');
console.log('Категории:', Object.keys(statistics));
console.log('Количество мероприятий:', Object.values(statistics));
const names = { education: 'Образование', sport: 'Спорт', entertainment: 'Развлечения' };
const lines = Object.entries(statistics).map(([key, value]) => `${names[key]}: ${value}`);
console.log('Строки:', lines);
const total = Object.values(statistics).reduce((s, n) => s + n, 0);
console.log('Всего мероприятий:', total);
const popular = Object.fromEntries(Object.entries(statistics).filter(([, count]) => count > 10));
console.log('Категории с > 10 мероприятий:', popular);

//5
const cache = new WeakMap();
function getEventStatistics(event) {
  if (cache.has(event)) 
    {
    console.log('Результат получен из кеша');
    return cache.get(event);
  }
  console.log('Выполняется расчёт');
  const result = {
    availablePlaces: event.capacity - event.participants,
    occupancyPercent: Math.round((event.participants / event.capacity) * 100),
  };
  cache.set(event, result);
  return result;
}
 
console.log('\nЗадание 5');
const event = { id: 1, title: 'Вечер настольных игр', capacity: 40, participants: 24 };
console.log(getEventStatistics(event));        
console.log(getEventStatistics(event));        
console.log(getEventStatistics({ ...event })); 