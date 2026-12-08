// Зациклена опашка
const SIZE = 5;
let queue = new Array(SIZE);

let front = 0;
let rear = 0;
let count = 0;

// Добавяне на елемент
function enqueue(value) {
    if (count === SIZE) {
        console.log("Опашката е пълна!");
        return;
    }

    queue[rear] = value;
    rear = (rear + 1) % SIZE;
    count++;
}

// Изваждане на елемент
function dequeue() {
    if (count === 0) {
        console.log("Опашката е празна!");
        return null;
    }

    let value = queue[front];
    front = (front + 1) % SIZE;
    count--;

    return value;
}

// Преглеждане на първия елемент
function peek() {
    if (count === 0) {
        console.log("Опашката е празна!");
        return null;
    }

    return queue[front];
}

// Пример
enqueue(101);
enqueue(202);
enqueue(303);
enqueue(404);
enqueue(505);

console.log("Първи елемент:", peek());

console.log("Изваден:", dequeue());
console.log("Изваден:", dequeue());

enqueue(606);
enqueue(707);

console.log("Първи елемент:", peek());
