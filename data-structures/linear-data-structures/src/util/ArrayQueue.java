package util;
import java.util.ArrayList;
import java.util.NoSuchElementException;

public class ArrayQueue<E> implements Queue<E>{

    private ArrayList<E> list;
    private int capacity;
    private int head;
    private int tail;
    private int size;

    public ArrayQueue(int capacity) {
        this.list = new ArrayList<E>(capacity);
        this.capacity = capacity;

        for (int i = 0; i < this.capacity; i++) {
            this.list.add(null);
        }

        this.head = 0;
        this.tail = 0;
        this.size = 0;
    }
    public ArrayQueue() {
        this.capacity = 10;
    }

    @Override
    public void enqueue(E item) {
        if(size >= capacity) {
            resize(capacity * 2);
        }

        list.set(tail, item);
        tail = (tail + 1) % capacity;
        size++;
    }

    @Override
    public E dequeue() {
        if (isEmpty()) {
            throw new NoSuchElementException("Eilė yra tuščia!");
        }
        E item = list.get(head);
        list.set(head, null);

        head = (head + 1) % capacity;

        size--;

        if (size > 0 && size <= capacity / 4 && capacity / 2 >= 4) {
            resize(capacity / 2);
        }

        if (size == 0) {
            head = 0;
            tail = 0;
        }
        return item;
    }

    @Override
    public E peak() {
        if (isEmpty()) {
            throw new NoSuchElementException("Eilė yra tuščia!");
        }
        return list.get(head);
    }

    @Override
    public boolean isEmpty() {
        return size == 0;
    }

    private void resize(int newCapacity) {
        ArrayList<E> newList = new ArrayList<>(newCapacity);
        for (int i = 0; i < newCapacity; i++) {
            newList.add(null);
        }

        for (int i = 0; i < size; i++) {
            newList.set(i, list.get((head + i) % capacity));
        }

        list = newList;
        capacity = newCapacity;
        head = 0;
        tail = size;
    }
}
