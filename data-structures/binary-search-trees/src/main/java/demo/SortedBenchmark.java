package demo;

import utils.AvlSet;
import utils.BstSet;
import utils.SortedSet;
import org.openjdk.jmh.annotations.*;
import org.openjdk.jmh.infra.BenchmarkParams;
import org.openjdk.jmh.runner.Runner;
import org.openjdk.jmh.runner.RunnerException;
import org.openjdk.jmh.runner.options.Options;
import org.openjdk.jmh.runner.options.OptionsBuilder;

import java.util.Arrays;
import java.util.concurrent.TimeUnit;

@BenchmarkMode(Mode.AverageTime)
@State(Scope.Benchmark)
@OutputTimeUnit(TimeUnit.MICROSECONDS)
@Warmup(time = 1, timeUnit = TimeUnit.SECONDS)
@Measurement(time = 1, timeUnit = TimeUnit.SECONDS)
public class SortedBenchmark {

    @State(Scope.Benchmark)
    public static class FullSortedSet {
        Car[] cars;
        BstSet<Car> bstCarSet;
        AvlSet<Car> avlCarSet;

        @Setup(Level.Trial)
        public void fillCarSets(BenchmarkParams params) {
            int count = Integer.parseInt(params.getParam("elementCount"));

            cars = SortedBenchmark.generateSortedElements(count);

            bstCarSet = new BstSet<>(Car.byPrice);
            avlCarSet = new AvlSet<>(Car.byPrice);

            addElements(cars, bstCarSet);
            addElements(cars, avlCarSet);
        }
    }

    @Param({"1000", "2000", "4000", "8000"})
    public int elementCount;

    Car[] cars;

    @Setup(Level.Iteration)
    public void generateElements() {
        cars = generateSortedElements(elementCount);
    }

    static Car[] generateSortedElements(int count) {
        Car[] generated = new CarsGenerator().generateShuffle(count, 1.0);
        Arrays.sort(generated, Car.byPrice);
        return generated;
    }

    @org.openjdk.jmh.annotations.Benchmark
    public void containsSortedBst(FullSortedSet state) {
        for (Car car : state.cars) {
            state.bstCarSet.contains(car);
        }
    }

    @org.openjdk.jmh.annotations.Benchmark
    public void containsSortedAvl(FullSortedSet state) {
        for (Car car : state.cars) {
            state.avlCarSet.contains(car);
        }
    }

    public static void addElements(Car[] carArray, SortedSet<Car> carSet) {
        for (Car car : carArray) {
            carSet.add(car);
        }
    }

    public static void main(String[] args) throws RunnerException {
        Options opt = new OptionsBuilder()
                .include(SortedBenchmark.class.getSimpleName())
                .forks(1)
                .build();
        new Runner(opt).run();
    }
}