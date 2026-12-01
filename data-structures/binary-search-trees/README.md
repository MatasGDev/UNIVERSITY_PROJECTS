#Sets and Trees (Java)

A KTU Data Structures (LD2) lab project implementing sorted set operations on Binary Search Trees and AVL trees, along with a balance check for BSTs and JMH benchmarking of contains().

##What I Implemented

- BST Set Operations (BstSet): Implemented remove(E) and removeRecursive(...), addAll(Set<E>), containsAll(Set<E>), retainAll(Set<E>), headSet(E), tailSet(E), subSet(E, E), and iterator remove().
- AVL Tree Removal (AvlSet): Implemented remove(E) and removeRecursive(...) with tree rotations to keep the AVL tree balanced after deletions.
- BST Balance Check (BstSet): Added isBalanced(int k) (with a recursive helper) to check whether left and right subtree height differences stay within k in O(n) time.
- Benchmarking (contains()): Benchmarked contains() using JMH across input sizes and documented the results.

##What I Learned

- BST deletion and set operations: Handled node removal cases (leaf, single child, two children) and built subset and bulk set operations (addAll, containsAll, retainAll, headSet, tailSet, subSet).
- AVL rebalancing on delete: Applied single and double rotations after removing nodes so height balance invariants remain intact.
- Linear-time tree balance checks: Computed subtree heights in a single traversal while short-circuiting when balance exceeds k.
- Benchmarking contains(): Measured lookup performance across input sizes with JMH and compared empirical behavior against theoretical complexity.

##How to Run

1.Open the project in a Java IDE:
2.Run:
- GUI (demo.DemoExecution): Launches MainWindow to switch between BST and AVL trees, generate or load .txt datasets, and interactively add, iterate, or remove elements.
- Console Tests (demo.ManualTest)