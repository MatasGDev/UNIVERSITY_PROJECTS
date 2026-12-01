package utils;

import demo.Car;

class ParsableBstSetTest extends AbstractParsableSortedSetTest {

    @Override
    protected ParsableSortedSet<Car> createSet() {
        return new ParsableBstSet<>(Car::new);
    }
}
