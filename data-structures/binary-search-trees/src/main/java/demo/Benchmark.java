package demo;

import utils.AvlSet;
import utils.BstSet;
import utils.BstSetIterative;
import utils.SortedSet;
import org.openjdk.jmh.annotations.*;
import org.openjdk.jmh.infra.BenchmarkParams;
import org.openjdk.jmh.runner.Runner;
import org.openjdk.jmh.runner.RunnerException;
import org.openjdk.jmh.runner.options.Options;
import org.openjdk.jmh.runner.options.OptionsBuilder;

import java.util.concurrent.TimeUnit;

@BenchmarkMode(Mode.AverageTime)
@State(Scope.Benchmark)
@OutputTimeUnit(TimeUnit.MICROSECONDS)
@Warmup(time = 1, timeUnit = TimeUnit.SECONDS)
@Measurement(time = 1, timeUnit = TimeUnit.SECONDS)
public class Benchmark {

    @State(Scope.Benchmark)
    public static class FullSet {
        Car[] cars;
        BstSet<Car> bstCarSet;
        AvlSet<Car> avlCarSet;

        @Setup(Level.Trial)
        public void fillCarSets(BenchmarkParams params) {
            cars = Benchmark.generateElements(Integer.parseInt(params.getParam("elementCount")));

            bstCarSet = new BstSet<>(Car.byPrice);
            avlCarSet = new AvlSet<>(Car.byPrice);

            addElements(cars, bstCarSet);
            addElements(cars, avlCarSet);
        }
    }

    @Param({"10000", "20000", "40000", "80000", "160000", "320000"})
    public int elementCount;

    Car[] cars;

    @Setup(Level.Iteration)
    public void generateElements() {
        cars = generateElements(elementCount);
    }

    static Car[] generateElements(int count) {
        return new CarsGenerator().generateShuffle(count, 1.0);
    }

    @org.openjdk.jmh.annotations.Benchmark
    public void containsBst(FullSet state) {
        for (Car car : state.cars) {
            state.bstCarSet.contains(car);
        }

    }

    @org.openjdk.jmh.annotations.Benchmark
    public void containsAvl(FullSet state) {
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
                .include(Benchmark.class.getSimpleName())
                .forks(1)
                .build();
        new Runner(opt).run();
    }
}
