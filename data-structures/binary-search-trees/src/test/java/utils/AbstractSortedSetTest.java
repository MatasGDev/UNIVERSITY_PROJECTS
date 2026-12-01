package utils;

import demo.Car;
import utils.SortedSet;
import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Test;

import java.util.Arrays;
import java.util.Collections;
import java.util.Iterator;

import static org.junit.jupiter.api.Assertions.*;

abstract class AbstractSortedSetTest {
    protected static final Car CAR_1 = new Car.Builder().buildRandom();
    protected static final Car CAR_2 = new Car.Builder().buildRandom();
    protected static final Car CAR_3 = new Car.Builder().buildRandom();
    protected SortedSet<Car> set;

    protected abstract SortedSet<Car> createSet();

    protected abstract SortedSet<Car> cloneSet(SortedSet<Car> source) throws CloneNotSupportedException;

    @BeforeEach
    void setUp() {
        set = createSet();
    }

    @Test
    void newSet_isEmpty() {
        assertTrue(set.isEmpty());
        assertEquals(0, set.size());
    }

    @Test
    void add_elements_increasesSize() {
        set.add(CAR_2);
        set.add(CAR_1);
        set.add(CAR_3);
        assertEquals(3, set.size());
        assertFalse(set.isEmpty());
    }

    @Test
    void add_duplicate_doesNotIncreaseSize() {
        set.add(CAR_1);
        set.add(CAR_1);
        assertEquals(1, set.size());
    }

    @Test
    void add_null_throwsException() {
        assertThrows(IllegalArgumentException.class, () -> set.add(null));
    }

    @Test
    void contains_existingElement_returnsTrue() {
        set.add(CAR_2);
        set.add(CAR_1);
        assertTrue(set.contains(CAR_2));
        assertTrue(set.contains(CAR_1));
        assertFalse(set.contains(CAR_3));
    }

    @Test
    void contains_null_throwsException() {
        assertThrows(IllegalArgumentException.class, () -> set.contains(null));
    }

    @Test
    void remove_existingElement_decreasesSize() {
        set.add(CAR_2);
        set.add(CAR_1);
        set.add(CAR_3);
        set.remove(CAR_2);
        assertEquals(2, set.size());
        assertFalse(set.contains(CAR_2));
    }

    @Test
    void removes_allExistingElementsRandomly_setIsEmpty() {
        Car[] cars = new Car[1000];
        Arrays.setAll(cars, i -> new Car.Builder().buildRandom());
        Arrays.stream(cars).forEach(set::add);
        Collections.shuffle(Arrays.asList(cars));
        Arrays.stream(cars).forEach(set::remove);
        assertTrue(set.isEmpty());
    }

    @Test
    void remove_nonExistingElement_doesNothing() {
        set.add(CAR_2);
        set.remove(CAR_3);
        assertEquals(1, set.size());
    }

    @Test
    void remove_null_throwsException() {
        assertThrows(IllegalArgumentException.class, () -> set.remove(null));
    }

    @Test
    void clear_removesAllElements() {
        set.add(CAR_1);
        set.add(CAR_2);
        set.clear();
        assertTrue(set.isEmpty());
        assertEquals(0, set.size());
    }

    @Test
    void iterator_returnsElementsInAscendingOrder() {
        set.add(CAR_2);
        set.add(CAR_1);
        set.add(CAR_3);
        Iterator<Car> it = set.iterator();
        assertEquals(CAR_1, it.next());
        assertEquals(CAR_2, it.next());
        assertEquals(CAR_3, it.next());
        assertFalse(it.hasNext());
    }

    @Test
    void iterator_removeAllElements() {
        set.add(CAR_2);
        set.add(CAR_1);
        Iterator<Car> it = set.iterator();
        it.next();
        it.remove();
        it.next();
        it.remove();
        assertFalse(it.hasNext());
    }

    @Test
    void descendingIterator_returnsElementsInDescendingOrder() {
        set.add(CAR_2);
        set.add(CAR_1);
        set.add(CAR_3);
        Iterator<Car> it = set.descendingIterator();
        assertEquals(CAR_3, it.next());
        assertEquals(CAR_2, it.next());
        assertEquals(CAR_1, it.next());
        assertFalse(it.hasNext());
    }

    @Test
    void descendingIterator_removeAllElements() {
        set.add(CAR_2);
        set.add(CAR_1);
        Iterator<Car> it = set.descendingIterator();
        it.next();
        it.remove();
        it.next();
        it.remove();
        assertFalse(it.hasNext());
    }

    @Test
    void toArray_returnsSortedArray() {
        set.add(CAR_3);
        set.add(CAR_1);
        set.add(CAR_2);
        assertArrayEquals(new Object[]{CAR_1, CAR_2, CAR_3}, set.toArray());
    }

    @Test
    void clone_createsDeepCopy() throws CloneNotSupportedException {
        set.add(CAR_2);
        set.add(CAR_1);
        SortedSet<Car> clone = cloneSet(set);
        assertEquals(set.size(), clone.size());
        assertTrue(clone.contains(CAR_2));
        clone.add(CAR_3);
        assertFalse(set.contains(CAR_3));
        assertEquals(2, set.size());
        assertEquals(3, clone.size());
    }

}
