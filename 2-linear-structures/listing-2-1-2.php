<?php

$myArray = [-345,  89, 101, 56, -600009, 801, 903, 67, -67];
$myArray[2] = 46;
$myArray[10] = 8001;

for ($i = 0; $i < count($myArray); $i++) {
    echo($myArray[$i]."\n");
}
