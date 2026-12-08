<?php
$a = 7;
$b = 3;

// Целочислено частно (intdiv)
$quotient = intdiv($a, $b);   // 2
$remainder = $a % $b;         // 1

echo "7 / 3 => intdiv: $quotient, %: $remainder\n"; // 2, 1

// Отрицателни числа
echo "intdiv(-7, 3) = " . intdiv(-7, 3) . ", -7 % 3 = " . (-7 % 3) . "\n";
// -2, -1

echo "intdiv(7, -3) = " . intdiv(7, -3) . ", 7 % -3 = " . (7 % -3) . "\n";
// -2, 1

echo "intdiv(-7, -3) = " . intdiv(-7, -3) . ", -7 % -3 = " . (-7 % -3) . "\n";
// 2, -1
