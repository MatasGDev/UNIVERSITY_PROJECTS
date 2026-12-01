package utils;

import demo.Car;

class BstSetTest extends AbstractBstSetTest {
    @Override
    protected SortedSet<Car> createSet() {
        return new BstSet<>();
    }

    @Override
    protected SortedSet<Car> cloneSet(SortedSet<Car> source) throws CloneNotSupportedException {
        return (SortedSet<Car>) ((BstSet<Car>) source).clone();
    }
}
