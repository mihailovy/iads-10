
<?php

// Стек
$stack = [];

// Добавяне на елемент в стека
function push($value) {
    global $stack;
    $stack[] = $value;
}

// Изваждане на елемент от стека
function pop() {
    global $stack;

    if (empty($stack)) {
        echo "Стекът е празен!\n";
        return null;
    }

    return array_pop($stack);
}

// Преглеждане на последния елемент
function peek() {
    global $stack;

    if (empty($stack)) {
        echo "Стекът е празен!\n";
        return null;
    }

    return $stack[count($stack) - 1];
}

// Пример за използване
push(101);
push(505);
push(403);
push(-67);
push(108);

echo "Последен елемент: " . peek() . "\n";

echo "Изваден: " . pop() . "\n";
echo "Изваден: " . pop() . "\n";

echo "Последен елемент: " . peek() . "\n";
