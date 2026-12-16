//1
function mergeEventIds(firstSchedule, secondSchedule)
{
    const all = firstSchedule.concat(secondSchedule); 
    return all.reduce(function (result, item) {return result.concat(item);}, []);
}

const firstSchedule = [
    [101, 102],
    [103],
    [104, 105],
];

const secondSchedule = [
    [201],
    [202, 203],
];

console.log(mergeEventIds(firstSchedule, secondSchedule));

//2
function sumParticipants(data)
{
    return data.reduce(function (sum, item) {
    if (Array.isArray(item)) 
    {
      return sum + sumParticipants(item);
    } 
    else 
    {
      return sum + item;
    }
  }, 0);
}
const participants = [
    12,
    [5, 8],
    [3, [7, 10]],
    [],
];

console.log(sumParticipants(participants));

//3
function groupAvailableEvents(events) {
    const available = events.filter(function (event) {return event.participants < event.capacity;});
    return available.reduce(function (groups, event) {
        if (!groups[event.category]) 
        {
            groups[event.category] = [];
        }
        groups[event.category].push(event);
        return groups;}, {});
}

const events = [
    { title: 'Frontend Meetup', category: 'education', participants: 45, capacity: 60 },
    { title: 'Campus Run', category: 'sport', participants: 30, capacity: 30 },
    { title: 'JavaScript Workshop', category: 'education', participants: 18, capacity: 25 },
    { title: 'Music Evening', category: 'culture', participants: 70, capacity: 100 },
];
events[3].data = 12;
console.log(events[3]);
console.log(groupAvailableEvents(events));

//4
function analyzeEventTitle(title) {
    const trimmed = title.trim();
    const words = trimmed.split(' ').filter(function (word) {return word !== '';});
    const wordCount = words.length;
    let longestWord = words[0];
    for (let i = 1; i < words.length; i++) 
    {
        if (words[i].length > longestWord.length) 
        {
            longestWord = words[i];
        }
    }
    let totalLength = 0;
    for (let j = 0; j < words.length; j++) 
    {
        totalLength += words[j].length;
    }
    const averageLength = totalLength / wordCount;
    return {
    wordCount: wordCount,
    longestWord: longestWord,
    averageLength: averageLength,
    };
}

console.log(analyzeEventTitle(' JavaScript for modern interfaces '));

//5
function mergeSettings() {
    const result = {};
    for (let i = 0; i < arguments.length; i++) 
    {
        Object.assign(result, arguments[i]);
    }
    return result;
}

const defaultSettings = { theme: 'light', language: 'ru', pageSize: 10 };
const userSettings = { theme: 'dark', pageSize: 20 };
const sessionSettings = { language: 'en' };

console.log(mergeSettings(defaultSettings, userSettings, sessionSettings));

//6
function createStorageBar(used, limit, length) {
    if (used < 0 || limit <= 0 || used > limit || length <= 0 || !Number.isInteger(length)) 
    {
        return 'Некорректные данные';
    }
    const filled = Math.round((used / limit) * length);
    const empty = length - filled;
    return '#'.repeat(filled) + '-'.repeat(empty);
}

console.log(createStorageBar(25, 100, 10));
console.log(createStorageBar(50, 100, 10));
console.log(createStorageBar(100, 100, 10));

function createStorageReport(storages, length) {
    const report = [];
    for (let i = 0; i < storages.length; i++) 
    {
        const storage = storages[i];
        const bar = createStorageBar(storage.used, storage.limit, length);
        if (bar === 'Некорректные данные') 
        {
            report.push(storage.user + ': Некорректные данные');
        } 
        else    
        {
            const percent = Math.round((storage.used / storage.limit) * 100);
            report.push(storage.user + ': ' + bar + ' ' + percent + '%');
        }
  }
  return report;
}

const storages = [
    { user: 'Анна', used: 45, limit: 60 },
    { user: 'Максим', used: 100, limit: 100 },
];
console.log(createStorageReport(storages, 10));