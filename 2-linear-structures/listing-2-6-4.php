
<?php

// Зациклена опашка
$SIZE = 5;

$queue = array_fill(0, $SIZE, 0);

$front = 0;
$rear = 0;
$count = 0;


// Добавяне на елемент
function enqueue($value) {
    global $queue, $SIZE, $rear, $count;

    if ($count == $SIZE) {
        echo "Опашката е пълна!\n";
        return;
    }

    $queue[$rear] = $value;
    $rear = ($rear + 1) % $SIZE;
    $count++;
}


// Изваждане на елемент
function dequeue() {
    global $queue, $front, $count, $SIZE;

    if ($count == 0) {
        echo "Опашката е празна!\n";
        return null;
    }

    $value = $queue[$front];
    $front = ($front + 1) % $SIZE;
    $count--;

    return $value;
}


// Преглеждане на първия елемент
function peek() {
    global $queue, $front, $count;

    if ($count == 0) {
        echo "Опашката е празна!\n";
        return null;
    }

    return $queue[$front];
}


// Пример за използване
enqueue(101);
enqueue(202);
enqueue(303);
enqueue(404);
enqueue(505);

echo "Първи елемент: " . peek() . "\n";

echo "Изваден: " . dequeue() . "\n";
echo "Изваден: " . dequeue() . "\n";

enqueue(606);
enqueue(707);

echo "Първи елемент: " . peek() . "\n";
