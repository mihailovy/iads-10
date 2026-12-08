let a = 7, b = 3;

// Няма пряк оператор, използваме Math.floor или Math.trunc
let quotientFloor = Math.floor(a / b);    // 2
let quotientTrunc = Math.trunc(a / b);    // 2
let remainder = a % b;                    // 1

console.log(`7 / 3 => floor: ${quotientFloor}, trunc: ${quotientTrunc}, %: ${remainder}`);

// Отрицателни числа
console.log(`Math.floor(-7 / 3) = ${Math.floor(-7 / 3)}, Math.trunc(-7 / 3) = ${Math.trunc(-7 / 3)}, -7 % 3 = ${-7 % 3}`);
// -3, -2, -1

console.log(`Math.floor(7 / -3) = ${Math.floor(7 / -3)}, Math.trunc(7 / -3) = ${Math.trunc(7 / -3)}, 7 % -3 = ${7 % -3}`);
// -3, -2, 1

console.log(`Math.floor(-7 / -3) = ${Math.floor(-7 / -3)}, Math.trunc(-7 / -3) = ${Math.trunc(-7 / -3)}, -7 % -3 = ${-7 % -3}`);
// 2, 2, -1
