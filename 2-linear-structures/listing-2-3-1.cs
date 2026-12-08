using System;
using System.Collections.Generic;

public class HelloWorld {
    public static void Main(string[] args) {
        //  Масив със стойности
        // индекс:         0,   1,   2,   3,   4
        int[] myList = { 101, 505, 403, -67, 108 };
        
        // Масив с указатели към следващ индекс, -1 не указва нищо
        int[] next   = {  -1,  -1,  -1,  -1,  -1 };
        
        // Подреждане на списъка
        next[0] = 4; // -67 е втори в списъка
        next[1] = 0; // 505 e трети в списъка
        next[2] = 2; // 101 e четвърти в списъка
        next[3] = 1; // 403 е пети в списъка
        next[4] = 3;    // 108 e първи в списъка
        for(int i = 0; i < next.Length; i++) 
        {
            Console.WriteLine(myList[next[i]]);
        }
    }
}
