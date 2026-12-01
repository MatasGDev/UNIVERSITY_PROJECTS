package utils;

import demo.Car;

class AvlSetTest extends AbstractSortedSetTest {
    @Override
    protected SortedSet<Car> createSet() {
        return new AvlSet<>();
    }

    @Override
    protected SortedSet<Car> cloneSet(SortedSet<Car> source) throws CloneNotSupportedException {
        return (SortedSet<Car>) ((AvlSet<Car>) source).clone();
    }
}
