package demo;

import utils.*;
import utils.Set;

import java.util.*;

/*
 * Aibės testavimas be Gui
 * Dirbant su Intellij ir norint konsoleje matyti gražų pasuktą medį,
 * reikia File -> Settings -> Editor -> File Encodings -> Global encoding pakeisti į UTF-8
 *
 */
public class ManualTest {

    static Car[] cars;
    static ParsableSortedSet<Car> cSeries = new ParsableBstSet<>(Car::new, Car.byPrice);

    public static void main(String[] args) throws CloneNotSupportedException {
        Locale.setDefault(Locale.US); // Suvienodiname skaičių formatus
        //executeTest();
        pirmojiNeprivalomoji();
        //testIteratorRemove(generateSet(6,  8));
    }
    public static void pirmojiNeprivalomoji() {

        BstSet<Integer> a = new BstSet<>();
        a.add(50); a.add(30); a.add(70); a.add(20); a.add(40); a.add(60); a.add(80);
        /*
                    50
                 /      \
              30        70
             /  \      /  \
           20   40    60   80
         */
        BstSet<Integer> b = new BstSet<>();
        b.add(50); b.add(30); b.add(70); b.add(20); b.add(10);
        /*
                 50
                /  \
               30   70
              /
             20
            /
           10

         */
        int k = Ks.giveInt("Skaičius k:");

        Ks.oun("Medis a:" + a.isBalanced(k));
        Ks.oun("Medis b:" + b.isBalanced(k));

    }
    public static void testIteratorRemove(ParsableSortedSet<Car> carsSet) {
        Ks.oun("");
        Ks.oun("--- Iteratoriaus remove() metodo testas su automobiliais ---");
        Ks.oun("Aibės dydis prieš šalinimą: " + carsSet.size());
        Ks.oun("Pries remove:");
        Ks.ounn(carsSet.toVisualizedString(""));
        Iterator<Car> carIter = carsSet.iterator();
        while (carIter.hasNext()) {
            Car c = carIter.next();
            // Pavyzdžiui, šaliname "Honda" automobilius per iteratorių
            if (c.getMake().equalsIgnoreCase("Honda")) {
                carIter.remove();
                Ks.oun("Iteratoriaus pagalba pašalintas: " + c);
            }
        }

        Ks.oun("Aibės dydis po šalinimo: " + carsSet.size());
        Ks.oun("Medis po iteratoriaus remove():");
        Ks.ounn(carsSet.toVisualizedString(""));
    }
    public static void executeTest() throws CloneNotSupportedException {
        Car c1 = new Car("Renault", "Austral", 2019, 50000, 1700);
        Car c2 = new Car.Builder()
                .make("Renault")
                .model("Megane")
                .year(2020)
                .mileage(20000)
                .price(3500)
                .build();
        Car c3 = new Car.Builder().buildRandom();
        Car c4 = new Car("Renault Austral 2020 115900 700");
        Car c5 = new Car("Renault Megane 2015 365100 9500");
        Car c6 = new Car("Honda Civic 2018 36400 800.3");
        Car c7 = new Car("Renault Austral 2021 115900 7500");
        Car c8 = new Car("Renault Megane 2016 365100 950");
        Car c9 = new Car("Honda Civic 2024 36400 850.3");

        Car[] carsArray = {c9, c7, c8, c5, c1, c6};

        Ks.oun("Auto Aibė:");
        ParsableSortedSet<Car> carsSet = new ParsableBstSet<>(Car::new);

        for (Car c : carsArray) {
            carsSet.add(c);
            Ks.oun("Aibė papildoma: " + c + ". Jos dydis: " + carsSet.size());
        }
        Ks.oun("");
        Ks.oun(carsSet.toVisualizedString(""));

        ParsableSortedSet<Car> carsSetCopy = (ParsableSortedSet<Car>) carsSet.clone();

        carsSetCopy.add(c2);
        carsSetCopy.add(c3);
        carsSetCopy.add(c4);
        Ks.oun("Papildyta autoaibės kopija:");
        Ks.oun(carsSetCopy.toVisualizedString(""));

        c9.setMileage(10000);

        Ks.oun("Originalas:");
        Ks.ounn(carsSet.toVisualizedString(""));

        Ks.oun("Ar elementai egzistuoja aibėje?");
        for (Car c : carsArray) {
            Ks.oun(c + ": " + carsSet.contains(c));
        }
        Ks.oun(c2 + ": " + carsSet.contains(c2));
        Ks.oun(c3 + ": " + carsSet.contains(c3));
        Ks.oun(c4 + ": " + carsSet.contains(c4));
        Ks.oun("");

        Ks.oun("Ar elementai egzistuoja aibės kopijoje?");
        for (Car c : carsArray) {
            Ks.oun(c + ": " + carsSetCopy.contains(c));
        }
        Ks.oun(c2 + ": " + carsSetCopy.contains(c2));
        Ks.oun(c3 + ": " + carsSetCopy.contains(c3));
        Ks.oun(c4 + ": " + carsSetCopy.contains(c4));
        Ks.oun("");

        Ks.oun("Automobilių aibė su iteratoriumi:");
        Ks.oun("");
        for (Car c : carsSet) {
            Ks.oun(c);
        }
        Ks.oun("");
        Ks.oun("Automobilių aibė AVL-medyje:");
        ParsableSortedSet<Car> carsSetAvl = new ParsableAvlSet<>(Car::new);
        for (Car c : carsArray) {
            carsSetAvl.add(c);
        }
        Ks.ounn(carsSetAvl.toVisualizedString(""));

        Ks.oun("Automobilių aibė su iteratoriumi:");
        Ks.oun("");
        for (Car c : carsSetAvl) {
            Ks.oun(c);
        }

        Ks.oun("");
        Ks.oun("Automobilių aibė su atvirkštiniu iteratoriumi:");
        Ks.oun("");
        Iterator<Car> iter = carsSetAvl.descendingIterator();
        while (iter.hasNext()) {
            Ks.oun(iter.next());
        }

        Ks.oun("");
        Ks.oun("Automobilių aibės toString() metodas:");
        Ks.ounn(carsSetAvl);

        // Išvalome ir suformuojame aibes skaitydami iš failo
        carsSet.clear();
        carsSetAvl.clear();

        Ks.oun("");
        Ks.oun("Automobilių aibė DP-medyje:");
        carsSet.load("data\\ban.txt");
        Ks.ounn(carsSet.toVisualizedString(""));
        Ks.oun("Išsiaiškinkite, kodėl medis augo tik į vieną pusę.");

        Ks.oun("");
        Ks.oun("Automobilių aibė AVL-medyje:");
        carsSetAvl.load("data\\ban.txt");
        Ks.ounn(carsSetAvl.toVisualizedString(""));

        Set<String> carsSet4 = CarMarket.duplicateCarMakes(carsArray);
        Ks.oun("Pasikartojančios automobilių markės:\n" + carsSet4);

        Set<String> carsSet5 = CarMarket.uniqueCarModels(carsArray);
        Ks.oun("Unikalūs automobilių modeliai:\n" + carsSet5);
        Set<String> carsSet6 = CarMarket.uniqueCarModelsLambdaStyle(carsArray);
        Ks.oun("Unikalūs automobilių modeliai (lambda):\n" + carsSet6);
    }

    static ParsableSortedSet<Car> generateSet(int kiekis, int generN) {
        cars = new Car[generN];
        for (int i = 0; i < generN; i++) {
            cars[i] = new Car.Builder().buildRandom();
        }
        Collections.shuffle(Arrays.asList(cars));

        cSeries.clear();
        Arrays.stream(cars).limit(kiekis).forEach(cSeries::add);
        return cSeries;
    }
}
