# Generic Lists, Stacks & Queues (Java)

A KTU Data Structures (LD1) lab project in Java built around a custom generic `LinkedList`, stack and queue implementations, and bracket-matching validation.

## Features

- **Custom Generic `LinkedList<E>`:** Singly linked list supporting indexed add/remove/get/set operations, `removeFirst()`, cloning, and custom iteration with safe element removal
- **Stacks & Queues:** Both array-backed (`ArrayStack`, `ArrayQueue` with circular indexing and dynamic resizing) and linked-list-backed (`LinkedListStack`, `LinkedListQueue`) implementations
- **Balanced Brackets Task:** Checks whether sequences of `{}`, `[]`, and `()` brackets are properly balanced in $O(n)$ time (`ManualTest`)

## What I Learned

- **Building generic data structures from scratch:** Implemented a node-based `LinkedList<E>` with `first` and `last` pointers, handling edge cases when adding, removing, or cloning nodes
- **Writing a custom `Iterator<E>`:** Implemented `hasNext()`, `next()`, and `remove()` while keeping node links and list size consistent
- **Array vs. linked list trade-offs:** Built both array-backed and linked-list-backed versions of `Stack<E>` and `Queue<E>`, including circular buffer indexing (`% capacity`) and dynamic resizing in `ArrayQueue`
- **Applying stacks to parsing problems:** Used a stack to validate nested/balanced bracket expressions in linear time

## How to Run

1. Open the project in any Java IDE.
2. Run `com.ktu.ManualTest` to test list operations, stacks, queues, and the bracket-matching task.