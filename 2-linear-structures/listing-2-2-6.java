import java.util.ArrayList;

public class Main {
    public static void main(String[] args) {

        // Инициализация на ArrayList с 5 елемента
        ArrayList<Integer> arr = new ArrayList<>();

        arr.add(101);
        arr.add(202);
        arr.add(311);
        arr.add(410);
        arr.add(567);

        // Промяна на втория елемент
        arr.set(1, 999);

        // Добавяне на шести елемент
        arr.add(600);

        System.out.println(arr);
    }
}
