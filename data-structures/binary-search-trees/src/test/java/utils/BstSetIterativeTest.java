package utils;

import demo.Car;

class BstSetIterativeTest extends AbstractBstSetTest {

    @Override
    protected SortedSet<Car> createSet() {
        return new BstSetIterative<>();
    }

    @Override
    protected SortedSet<Car> cloneSet(SortedSet<Car> source) throws CloneNotSupportedException {
        return (SortedSet<Car>) ((BstSetIterative<Car>) source).clone();
    }
}
