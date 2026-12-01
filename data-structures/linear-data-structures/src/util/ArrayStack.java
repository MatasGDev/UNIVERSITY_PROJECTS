package util;

import java.util.ArrayList;

public class ArrayStack<E> implements Stack<E>{
    private ArrayList<E> list = new ArrayList<>();
    @Override
    public E pop() {
        return list.remove(list.size() - 1);
    }

    @Override
    public void push(E item) {
        list.add(item);
    }

    @Override
    public E peak() {
        return list.get(list.size() - 1);
    }

    @Override
    public boolean isEmpty() {
        return list.isEmpty();
    }
}
