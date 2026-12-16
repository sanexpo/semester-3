//1
const coordinates1 = [53.902284, 27.561831, 215];
let [latitude, longitude, altitude = 0] = coordinates1;
console.log(latitude, longitude, altitude);

const coordinates2 = [53.902284, 27.561831];
[latitude, longitude, altitude = 0] = coordinates2;
console.log(latitude, longitude, altitude);

function showLocation(latitude, longitude, altitude = 0) 
{
    console.log(`Координаты: ${latitude}, ${longitude}. Высота: ${altitude} м.`);
}
showLocation(...coordinates1);
showLocation(...coordinates2);

//2
const user = {
  id: 17,
  firstName: 'Анна',
  lastName: 'Ковалева',
  email: 'anna@example.com',
  role: 'student',
  isActive: true,
};
let {id: userId, firstName: name, lastName: surname, avatar = 'default-avatar.png', ...userDetails} = user;
console.log(userId, name, surname, avatar = 'default-avatar.png', userDetails);
const admin = {...user, role: 'admin', permissions: ['read', 'create', 'edit']};
console.log(admin);

//3
const event = {
  id: 101,
  title: 'Frontend Meetup',
  category: 'education',
  location: {
    building: {
      name: 'Главный корпус',
      address: {
        city: 'Минск',
        street: 'ул. Свердлова',
        buildingNumber: '13а',
      },
    },
    room: {
      number: '305',
      floor: 3,
    },
  },
  schedule: {
    date: '2026-10-15',
    time: {
      start: '18:00',
      end: '20:30',
    },
  },
  organizer: {
    profile: {
      firstName: 'Мария',
      lastName: 'Соколова',
      contacts: {
        email: 'maria@example.com',
        phone: '+375291234567',
      },
    },
  },
  participants: [
    {
      id: 1,
      name: 'Анна',
      status: 'confirmed',
    },
    {
      id: 2,
      name: 'Иван',
      status: 'waiting',
    },
    {
      id: 3,
      name: 'Ольга',
      status: 'confirmed',
    },
  ],
};
const {
  id: eventId,
  title,
  location: {
    building: {
      name: buildingName,
      address: { city, street, buildingNumber },
    },
    room: { number: roomNumber, floor },
  },
  schedule: {
    date,
    time: { start, end },
  },
  organizer: {
    profile: { firstName, lastName, contacts: { email } },
  },
  participants,
} = event;

const [year, month, day] = date.split('-');
const message =
  `${title} пройдёт ${day}.${month}.${year} с ${start} до ${end} ` +
  `по адресу: ${city}, ${street}, ${buildingNumber}, ${buildingName}, ` +
  `аудитория ${roomNumber}. Организатор: ${firstName} ${lastName}.`;
console.log(message);
 
const confirmedNames = participants
  .filter(({ status }) => status === 'confirmed')
  .map(({ name }) => name);
console.log(confirmedNames); 

//4
const profile = {
  id: 7,
  name: 'Ирина',
  settings: {
    theme: 'light',
    language: 'ru',
    notifications: {
      email: true,
      push: true,
      sms: false,
    },
  },
};

const updatedProfile = {
    ...profile, 
    name: 'Ирина Петровна',
    settings:{
        ...profile.settings,
        theme: 'dark',
        notifications:{
            ...profile.settings.notifications,
            push: false,
        },
    },
};
console.log(updatedProfile);

//5
const events = [
  {
    id: 1,
    title: 'JavaScript Meetup',
    category: 'education',
    participants: 35,
  },
  {
    id: 2,
    title: 'University Run',
    category: 'sport',
    participants: 48,
  },
];
const newEvent = {
  id: 3,
  title: 'Design Workshop',
  category: 'education',
  participants: 20,
};
const eventsWithNewEvent = [...events, newEvent];
function updateEvent(events, eventId, changes) {
  return events.map((ev) => (ev.id === eventId ? { ...ev, ...changes } : ev));
}
const updatedEvents = updateEvent(eventsWithNewEvent, 2, {
  title: 'Autumn University Run',
  participants: 55,
});
console.log(updatedEvents);
console.log(eventsWithNewEvent[1]); 
console.log(events.length, eventsWithNewEvent.length);

//6
function calculateAverage(...values) {
  if (values.length === 0 || !values.every((v) => typeof v === 'number' && Number.isFinite(v))) {
    return 'Некорректные данные';
  }
  return values.reduce((sum, v) => sum + v, 0) / values.length;
}
console.log(calculateAverage(8, 9, 10)); 
console.log(calculateAverage(5, 7, 8, 10)); 
const grades = [6, 7, 9, 10];
console.log(calculateAverage(...grades)); 
console.log(calculateAverage()); 
console.log(calculateAverage(5, 'a')); 

//7
const data = {
  project: {
    info: {
      name: 'Digital Space',
      version: '2.4.0',
      authors: [
        {
          id: 1,
          profile: {
            name: 'Анна',
            contacts: {
              email: 'anna@example.com',
              social: {
                telegram: '@anna_dev',
              },
            },
          },
        },
        {
          id: 2,
          profile: {
            name: 'Иван',
            contacts: {
              email: 'ivan@example.com',
              social: {
                telegram: '@ivan_dev',
              },
            },
          },
        },
      ],
    },
    settings: {
      interface: {
        language: 'ru',
        theme: {
          name: 'dark',
          colors: {
            primary: '#6c5ce7',
          },
        },
      },
      features: {
        registration: true,
        notifications: true,
        analytics: false,
      },
    },
    statistics: {
      users: {
        total: 1250,
        activity: {
          today: 145,
          week: 684,
          month: 1027,
        },
      },
    },
  },
};
const {
  project: {
    info: {
      name: projectName,
      version,
      authors: [
        firstAuthor,
        ...otherAuthors
      ],
      authors: [
        {
          profile: {
            name: firstAuthorName,
            contacts: {
              email: firstAuthorEmail,
              social: { telegram: firstAuthorTelegram },
            },
          },
        },
      ],
    },
    settings: {
      interface: {
        language: interfaceLanguage,
        theme: {
          name: themeName,
          colors: { primary: primaryColor, secondary: secondaryColor = '#ffffff' },
        },
      },
      features: { registration, notifications },
    },
    statistics: {
      users: {
        total: totalUsers,
        activity: { today: activityToday, week: activityWeek, month: activityMonth },
      },
    },
  },
} = data;
 
console.log(projectName, version);
console.log(firstAuthor, otherAuthors);
console.log(firstAuthorName, firstAuthorEmail, firstAuthorTelegram);
console.log(interfaceLanguage, themeName, primaryColor, secondaryColor);
console.log(registration, notifications);
console.log(totalUsers, activityToday, activityWeek, activityMonth);
 