// See https://aka.ms/new-console-template for more information

using static System.Net.Mime.MediaTypeNames;

public class Stack
{
    static int n = 5;
    int[] stack = new int[n];
    int[] queue = new int[n];
    static int top = 0;
    static int front = 0; // NEW: tracks the front of the queue

    public void push(int item)
    {
        stack[top] = item;
        top++;
    }

    public int pop()
    {
        top--;
        int item;
        item = stack[top];
        stack[top] = 0;
        return item;
    }

    public int peek()
    {
        int item;
        item = stack[top - 1];
        return item;
    }

    bool isEmpty()
    {
        if (top <= 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    bool isFull()
    {
        if(top == 5)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public int size()
    {
        return top;
    }

    /// <summary>
    /// Enqueue: Adds an item to the BACK of the queue (same as push).
    /// Throws an exception if the queue is full.
    /// </summary>
    public void enqueue(int item)
    {
        if (isFull())
        {
            throw new InvalidOperationException("Queue is full! Cannot enqueue.");
        }

        queue[top] = item; // Insert at the back
        top++;
        Console.WriteLine($"Enqueued: {item}");
    }

    /// <summary>
    /// Dequeue: Removes and returns the item from the FRONT of the queue.
    /// Throws an exception if the queue is empty.
    /// </summary>
    public int dequeue()
    {
        if (isEmpty())
        {
            throw new InvalidOperationException("Queue is empty! Cannot dequeue.");
        }

        int item = queue[front]; // Read from the front
        queue[front] = 0;        // Clear the slot
        front++;                 // Move front pointer forward
        Console.WriteLine($"Dequeued: {item}");
        return item;
    }

    /// <summary>
    /// Resets the front and top pointers (compacts the queue).
    /// Useful after multiple dequeues to reclaim space.
    /// </summary>
    public void resetQueue()
    {
        int count = top - front;
        Array.Copy(stack, front, stack, 0, count); // Shift elements left
        for (int i = count; i < n; i++) stack[i] = 0;
        top = count;
        front = 0;
        Console.WriteLine("Queue reset/compacted.");
    }

    public void display()
    {
        foreach (int d in stack)
        {
            Console.WriteLine(d + " ");
        }
    }

    public static void Main(string[] args)
    {
        try
        {
            Stack st = new Stack();
            st.enqueue(34);
            st.enqueue(10);
            st.enqueue(33);
            st.enqueue(56);
            st.enqueue(45);

            st.dequeue();
            st.dequeue();
            st.dequeue();
            st.dequeue();

            Console.WriteLine("\nPeeking the stack: " + st.peek());
            Console.WriteLine("The size of the stack is " + st.size());

            if (st.isEmpty())
            {
                Console.WriteLine("Stack is empty!");
            }
            else if (st.isFull())
            {
                st.display();
                Console.WriteLine("Stack is full!");
            }
            else
            {
                st.display();
            }
        }
        catch (IndexOutOfRangeException ex)
        {
            Console.WriteLine("\nArray index exception: " + ex.Message);
        }
    }
}