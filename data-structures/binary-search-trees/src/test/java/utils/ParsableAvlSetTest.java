package utils;

import demo.Car;

class ParsableAvlSetTest extends AbstractParsableSortedSetTest {

    @Override
    protected ParsableSortedSet<Car> createSet() {
        return new ParsableAvlSet<>(Car::new);
    }
}
