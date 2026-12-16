//1
function basicOperation(operation, value1, value2) {
  if (operation === "+") {
    return value1 + value2;
  }
  if (operation === "-") {
    return value1 - value2;
  }
  if (operation === "*") {
    return value1 * value2;
  }
  if (operation === "/") {
    return value1 / value2;
  }
}
console.log(basicOperation("+", 10, 5));
console.log(basicOperation("-", 10, 5));
console.log(basicOperation("*", 10, 5));
console.log(basicOperation("/", 10, 5));
console.log(summCube(5));
//2
function summCube(n){
    let summ = 0;
    for (let i = 1; i <= n; i++)
    {
        summ = summ + Math.pow(i, 3);
    }
    return summ;
} 
const cube = function (n)
{
    let summ = 0;
    for (let i = 1; i <= n; i++)
    {
        summ = summ + Math.pow(i, 3);
    }
    return summ;
}
const add = (a, b) => a + b;
console.log(add(4, 5));
console.log(summCube(5));
console.log(cube(5));

//3
function getAverage(arr){
    let summ = 0;
    for (let i = 0; i < arr.length; i++)
    {
        summ = summ + arr[i];
    }
    return summ / arr.length;
}
console.log(getAverage([10, 20, 30, 40]));

//4
function reverseString(str) {
  let result = '';
  for (let i = str.length - 1; i >= 0; i--) {
    const code = str.codePointAt(i);
    if ((code >= 65 && code <= 90) || (code >= 97 && code <= 122)) {
      result += str[i];
    }
  }
  return result;
}
console.log(reverseString("JavaScript"));      
console.log(reverseString("JavaScr53э? ipt")); 

//5
function repeatString(n, str){
  let result = '';
  for (let i = 0; i < n; i++)
  {
    result += str;
  }
  return result;
}
console.log(repeatString(3, '-hgjgutp'));

//6 
function difference(arr1, arr2){
  let arr3 = [];
  for (let i = 0; i < arr1.length; i++){
    let found = false;
    for(let j = 0; j < arr2.length; j++)
    {
      if (arr1[i] === arr2[j])
      {
        found = true;
        break;
      }
    }
    if (!found){
      arr3.push(arr1[i]);
    }
  }
  return arr3;
}
console.log(difference(["a", "b", "c", "d"], ["b", "d"]));