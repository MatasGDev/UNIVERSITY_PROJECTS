package utils;

import demo.Car;
import org.junit.jupiter.api.Test;

import static org.junit.jupiter.api.Assertions.*;

abstract class AbstractBstSetTest extends AbstractSortedSetTest {

    @Test
    void containsAll_whenAllElementsExist_returnsTrue() {
        set.add(CAR_1);
        set.add(CAR_2);
        set.add(CAR_3);
        SortedSet<Car> subset = createSet();
        subset.add(CAR_1);
        subset.add(CAR_3);

        assertTrue(set.containsAll(subset));
        assertFalse(subset.containsAll(set));
    }

    @Test
    void addAll_addsOnlyMissingElements() {
        set.add(CAR_1);
        set.add(CAR_2);
        SortedSet<Car> other = createSet();
        other.add(CAR_2);
        other.add(CAR_3);

        set.addAll(other);

        assertEquals(3, set.size());
        assertTrue(set.contains(CAR_1));
        assertTrue(set.contains(CAR_2));
        assertTrue(set.contains(CAR_3));
    }

    @Test
    void retainAll_keepsOnlyCommonElements() {
        set.add(CAR_1);
        set.add(CAR_2);
        set.add(CAR_3);
        SortedSet<Car> other = createSet();
        other.add(CAR_2);
        other.add(CAR_3);

        set.retainAll(other);

        assertEquals(2, set.size());
        assertFalse(set.contains(CAR_1));
        assertTrue(set.contains(CAR_2));
        assertTrue(set.contains(CAR_3));
    }

    @Test
    void headSet_returnsElementsBeforeBoundary() {
        set.add(CAR_1);
        set.add(CAR_2);
        set.add(CAR_3);

        assertArrayEquals(new Object[]{CAR_1, CAR_2}, set.headSet(CAR_3).toArray());
    }

    @Test
    void subSet_returnsElementsFromStartInclusiveToEndExclusive() {
        set.add(CAR_1);
        set.add(CAR_2);
        set.add(CAR_3);

        assertArrayEquals(new Object[]{CAR_1, CAR_2}, set.subSet(CAR_1, CAR_3).toArray());
    }

    @Test
    void tailSet_returnsElementsFromBoundaryInclusive() {
        set.add(CAR_1);
        set.add(CAR_2);
        set.add(CAR_3);

        assertArrayEquals(new Object[]{CAR_2, CAR_3}, set.tailSet(CAR_2).toArray());
    }
}
