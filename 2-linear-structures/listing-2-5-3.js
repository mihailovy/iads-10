// Стек
let stack = [];

// Добавяне на елемент в стека
function push(value) {
    stack.push(value);
}

// Изваждане на елемент от стека
function pop() {
    if (stack.length === 0) {
        console.log("Стекът е празен!");
        return null;
    }

    return stack.pop();
}

// Преглеждане на последния елемент
function peek() {
    if (stack.length === 0) {
        console.log("Стекът е празен!");
        return null;
    }

    return stack[stack.length - 1];
}

// Пример
push(101);
push(505);
push(403);
push(-67);
push(108);

console.log("Последен елемент:", peek());

console.log("Изваден:", pop());
console.log("Изваден:", pop());

console.log("Последен елемент:", peek());

