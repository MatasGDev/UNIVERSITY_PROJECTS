package util;

import java.util.LinkedList;

public class LinkedListStack<E> implements Stack<E>{
    LinkedList<E> list = new LinkedList<>();

    @Override
    public E pop() {
        return list.removeLast();
    }

    @Override
    public void push(E item) {
        list.addLast(item);
    }

    @Override
    public E peak() {
        return list.getLast();
    }

    @Override
    public boolean isEmpty() {
        return list.isEmpty();
    }
}
