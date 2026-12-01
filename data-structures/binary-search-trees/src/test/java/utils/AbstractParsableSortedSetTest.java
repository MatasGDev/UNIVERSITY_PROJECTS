package utils;

import demo.Car;
import utils.ParsableSortedSet;
import utils.SortedSet;
import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.io.TempDir;

import java.io.IOException;
import java.nio.charset.StandardCharsets;
import java.nio.file.Files;
import java.nio.file.Path;
import java.util.List;

import static org.junit.jupiter.api.Assertions.*;

abstract class AbstractParsableSortedSetTest {

    protected static final Car CAR_1 = new Car.Builder().buildRandom();

    protected SortedSet<Car> set;

    protected abstract ParsableSortedSet<Car> createSet();

    @BeforeEach
    void setUp() {
        set = createSet();
    }

    private ParsableSortedSet<Car> parsableSet() {
        return (ParsableSortedSet<Car>) set;
    }

    @Test
    void add_fromString_parsesAndAddsCar() {
        parsableSet().add("Mazda CX-5 2022 45000 25000");

        Car car = set.toArray(Car.class)[0];
        assertAll(
                () -> assertEquals("Mazda", car.getMake()),
                () -> assertEquals("CX-5", car.getModel()),
                () -> assertEquals(2022, car.getYear()),
                () -> assertEquals(45000, car.getMileage()),
                () -> assertEquals(25000.0, car.getPrice())
        );
    }

    @Test
    void load_replacesExistingElementsWithCarsFromUtf8File(@TempDir Path temporaryDirectory) throws IOException {
        Path dataFile = temporaryDirectory.resolve("cars.txt");
        Files.write(dataFile, List.of(
                "Honda Civic 2018 70000 18000",
                "Renault Austral 2024 15000 35000"
        ), StandardCharsets.UTF_8);
        set.add(CAR_1);

        parsableSet().load(dataFile.toString());

        Car[] cars = set.toArray(Car.class);
        assertEquals(2, cars.length);
        assertTrue(containsModel(cars, "Civic"));
        assertTrue(containsModel(cars, "Austral"));
    }

    private boolean containsModel(Car[] cars, String model) {
        for (Car car : cars) {
            if (model.equals(car.getModel())) {
                return true;
            }
        }
        return false;
    }
}
