//1
let a = 5; 
let name1 = "Name"; 
let i = 0; 
let double = 0.23; 
let result = 1/0;
let answer = true; 
let no = null;
console.log(typeof(a));
console.log(typeof(name1));
console.log(typeof(i));
console.log(typeof(double));
console.log(typeof(result));
console.log(typeof(answer));
console.log(typeof(no));

//2
let length = 45;
let width = 21;
let quantity1 = Math.trunc(length / 5);
let quantity2 = Math.trunc(width / 5);
console.log(quantity1 * quantity2);


//3
i = 2;
a = ++i; 
let b = i++; 
console.log(a, b);

//4
console.log("Котик" === "котик" ? "равны" : "не равны");   
console.log("Котик" === "китик" ? "равны" : "не равны");   
console.log("Кот" === "Котик" ? "равны" : "не равны");     
console.log("Привет" === "Пока" ? "равны" : "не равны");  
console.log(73 == "53" ? "равны" : "не равны");   
console.log(false == 0 ? "равны" : "не равны");   
console.log(54 == true ? "равны" : "не равны");   
console.log(123 == false ? "равны" : "не равны"); 
console.log(true == "3" ? "равны" : "не равны");  
console.log(3 == "5мм" ? "равны" : "не равны");   
console.log(8 == "-2" ? "равны" : "не равны");    
console.log(34 == "34" ? "равны" : "не равны");   
console.log(null == undefined ? "равны" : "не равны"); 

//5 
let teacher_name = 'марина фёдоровна кудлацкая';
let userInput = prompt("Введите ФИО преподавателя:", "");
let normalizedInput = userInput.trim().toLowerCase();
if(teacher_name.startsWith(normalizedInput) && normalizedInput.length > 0)
{
    alert("Введённые данные верные");
}
else
{
    alert("Введённые данные неверны");
}

//6
let russian = confirm("Сдал ли студент экзамен по русскому языку?");
let math = confirm("Сдал ли студент экзамен по математике?");
let english = confirm("Сдал ли студент экзамен по английскому языку?");
if (russian && math && english)
{
    alert("Все экзамены успешно сданы! Поздравляем!");
}
else if (russian || math || english)
{
    alert("Вы отправлены на пересдачу.");
}
else
{
    alert("Вы отчисленны.");
}

//7
console.log(true + true);   
console.log(0 + "5");       
console.log(5 + "мм");      
console.log(8 / Infinity); 
console.log(9 * "\n9");     
console.log(null - 1);     
console.log("5" - 2);       
console.log("5px" - 3);     
console.log(true - 3);     
console.log(7 || 0);       

//8
let output = [];
for (let i = 1; i <= 10; i++)
{
    if (i % 2 === 0)
    {
        output.push(i + 2);
    }
    else
    {
        output.push(`${i}мм`);
    }
}
console.log(output);

let gh = null;
console.log(gh ?? "Неверное значение");
//9 
let daysNumber = prompt("Введите номер дня недели (1-7): ", "");

let daysArray = ["пн", "вт", "ср", "чт", "пт", "сб", "вс"]
alert(daysArray[daysNumber - 1] ?? "Некоректный номер");

let daysObject = {
    1: "пн",
    2: "вт",
    3: "ср",
    4: "чт",
    5: "пт",
    6: "сб",
    7: "вс"
};
alert(daysObject[daysNumber] ?? "Некоректный номер");

//10
function buildString(first = "по умолчанию", second, third) 
{
  return `${first} ${second} ${third}`;
}

let secondParam = "второй";
let thirdParam = prompt("Введите третий параметр:", "");

console.log(buildString(undefined, secondParam, thirdParam));

//11
function paramsDeclaration(a, b)
{
    if (a === b)
        return 4*a;
    else
        return a*b;
}

let paramsExpression = function(a, b)
{
    if (a === b)
        return 4*a;
    else
        return a*b;
}

let paramsArrow = (a, b) => (a === b ? 4*a : a*b);

console.log(paramsDeclaration(5, 5)); 
console.log(paramsExpression(5, 3));  
console.log(paramsArrow(4, 4));   