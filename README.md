# Data Structures

A collection of fundamental data structure implementations in C#. This project is designed to help understand how core data structures work under the hood, without relying on built-in solutions from the standard library.

## Why Study Data Structures?

1. **Choosing the right tool.** Knowing operation complexity, you won't use `List` where `HashSet` is needed, or `LinkedList` where an array would work better.

2. **Optimization.** When an application is slow, understanding data structures helps identify bottlenecks. You'll immediately recognize that O(n) search in a `List` is a problem if it's called frequently.

3. **Technical interviews.** Most companies test knowledge of data structures and algorithms. It's not just a formality - it shows how you think about problems.

4. **Architecture.** When designing systems, it's important to understand which data structures to use. Queue for tasks, stack for states, tree for hierarchies - these are fundamental decisions.

5. **Reading code.** When you look at .NET Core or other framework source code, you'll see the same data structures. Understanding how they work helps you navigate complex code.

## What's Implemented

### Stack
LIFO structure - Last In, First Out. Elements are added and removed from one end.

**Where it's used:**
- Function call tracking (call stack)
- Expression processing (bracket matching, reverse Polish notation)
- Undo/Redo operations in editors
- Graph traversal (DFS)

**Implementation features:**
- Dynamic array expansion on overflow
- Automatic size reduction when needed (memory efficiency)

### Queue
FIFO structure - First In, First Out. Elements are added to the end and removed from the front.

**Where it's used:**
- Task processing in background services
- Task schedulers
- Graph traversal (BFS)
- Data buffering in network protocols
- Message queues in microservice architecture

**Implementation features:**
- Circular buffer with dynamic expansion
- Efficient memory management through shrink operations

### Linked List
A dynamic structure where each element stores a reference to the next one.

**Where it's used:**
- When data size is unknown beforehand
- Frequent insertions/deletions in the middle of a list
- Implementation of other structures (stack, queue)
- Memory management in low-level languages

**Advantages over arrays:**
- Doesn't require contiguous memory
- O(1) insertion/deletion when node is known
- Dynamic size

**Disadvantages:**
- No direct index access (O(n))
- Extra memory for storing references

### Doubly Linked List
An extension of a linked list - each node stores references to both the next and previous elements.

**Where it's used:**
- When bidirectional traversal is needed
- Deque (double-ended queue) implementation
- Caching (LRU cache)
- Browser navigation history

**Advantages over singly linked list:**
- Bidirectional traversal
- O(1) node deletion when reference is known
- More flexible operations

### Binary Search Tree
A hierarchical structure where each node has at most two children, and values are ordered.

**Where it's used:**
- Fast search, insertion, deletion (O(log n) on average)
- Data sorting
- Dictionary and set implementations
- Databases (B-tree indexes are based on this concept)

**Features:**
- Left subtree contains values less than the root
- Right subtree contains values greater than the root
- In-order traversal yields a sorted sequence

**Important:** In the worst case (degenerate tree), complexity degrades to O(n). For production, self-balancing trees (AVL, Red-Black) are used.

### Sorted List
A list that maintains elements in sorted order.

**Where it's used:**
- When fast search and order matter
- Data ranking
- Range queries
- Priority queue implementation

**Implementation features:**
- Uses binary search for insertion (O(log n))
- Element shifting on insertion (O(n) worst case)
- Fast key lookup (O(log n))

**When to use instead of regular Dictionary:**
- Element order is needed
- Frequent range queries on keys
- Small number of elements (otherwise TreeMap is better)

### Trie
A tree for storing strings where each node represents a character.

**Where it's used:**
- Autocomplete in search engines
- Spell checking
- IP routing (longest prefix matching)
- Dictionary storage
- Prefix search

**Advantages:**
- Search in O(m), where m is the string length
- Efficient storage of strings with common prefixes
- Fast search for all strings with a given prefix

**Example output:**
When you run the Trie example, it visualizes how words are stored in the tree structure. Words sharing common prefixes share the same path:

The `(*)` marker indicates the end of a complete word. Notice how words like "developer" and "development" share the prefix "devel", demonstrating the space efficiency of Trie structures.

## Project Structure

```
src/
├── DataStructures.QueueStack/     # Stack and Queue
├── DataStructures.LinkedList/     # Singly linked list
├── DataStructures.DoublyLinkedList/  # Doubly linked list
├── DataStructures.BinarySearchTree/  # Binary search tree
├── DataStructures.SortedList/     # Sorted list
└── DataStructures.Trie/          # Binary tree
```