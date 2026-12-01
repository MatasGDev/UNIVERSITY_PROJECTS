package util;

public interface Queue<E> {
    /**
     * Method for adding a new element to the end of the queue
     * @param item
     */
    void enqueue(E item);

    /**
     * Method for deleting and returning the first element in the queue
     * @return Returns the object that was removed
     */
    E dequeue();

    /**
     * Method for returning the first element in the queue
     * @return First element in the queue
     */
    E peak();

    /**
     * Method to check if the queue is empty
     * @return True/False
     */
    boolean isEmpty();
}
