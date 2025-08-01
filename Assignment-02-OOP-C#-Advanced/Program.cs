
using System;
using System.Collections;
using System.Collections.Generic;
public class program
{
    public static void Main()
    {
        #region Question 1
        //int n = 3;
        //int x = 3;
        //int[] arr = { 11, 5, 3 };
        //int[] queries = { 1, 5, 13 };
        //for (int i = 0; i < n; i++)
        //{
        //    int z = queries[i];
        //    int count = 0;

        //    foreach (int num in arr)
        //    {
        //        if (num > z)
        //        {
        //            count++;
        //        }
        //    }
        //    Console.WriteLine(count);
        //}
        #endregion

        #region Question 2
        //int x = 2;
        //int[] arr = { 1, 3, 2, 3, 1 };
        //bool isSorted = true;
        //for (int i = 0; i < x - 1; i++)
        //{
        //    if (arr[i] > arr[i + 1])
        //    {
        //        isSorted = false;
        //        break;
        //    }
        //}
        //if (isSorted)
        //{
        //    Console.WriteLine("YES");
        //}
        //else
        //{
        //    Console.WriteLine("NO");
        //}
        #endregion

        #region Question 3

        //    Queue<int> myQueue = new Queue<int>();
        //    myQueue.Enqueue(10);
        //    myQueue.Enqueue(20);
        //    myQueue.Enqueue(30);
        //    myQueue.Enqueue(40);

        //    Console.WriteLine("After: ");
        //    PrintQueue(myQueue);
        //    ReverseQueue(myQueue);

        //    Console.WriteLine("Before: ");
        //    PrintQueue(myQueue);
        //}

        //public static void ReverseQueue(Queue<int> queue)
        //{
        //    Stack<int> stack = new Stack<int>();

        //    while (queue.Count > 0)
        //    {
        //        stack.Push(queue.Dequeue());
        //    }

        //    while (stack.Count > 0)
        //    {
        //        queue.Enqueue(stack.Pop());
        //    }
        //}

        //public static void PrintQueue(Queue<int> queue)
        //{
        //    foreach (int item in queue)
        //    {
        //        Console.Write(item + " ");
        //    }
        //    Console.WriteLine();

        #endregion

        #region Question 4

        //    string input = "[(){}]";

        //    if (IsBalanced(input))
        //        Console.WriteLine("Balanced");
        //    else
        //        Console.WriteLine("Not Balanced");

        //    Console.ReadLine(); 
        //}


        //static bool IsBalanced(string input)
        //{
        //    Stack<char> stack = new Stack<char>();

        //    foreach (char c in input)
        //    {
        //        if (c == '(' || c == '{' || c == '[')
        //        {
        //            stack.Push(c); 
        //        }
        //        else if (c == ')' || c == '}' || c == ']')
        //        {
        //            if (stack.Count == 0)
        //                return false; 

        //            char open = stack.Pop();

        //            if ((c == ')' && open != '(') ||
        //                (c == '}' && open != '{') ||
        //                (c == ']' && open != '['))
        //            {
        //                return false;
        //            }
        //        }
        //    }

        //    return stack.Count == 0; 


        #endregion

        #region Question 5
        //    int[] arr = { 1, 3, 5, 3, 7, 1, 9, 5 };


        //    int[] uniqueArr = RemoveDuplicates(arr);

        //    Console.WriteLine("Array after removing duplicates:");
        //    foreach (int num in uniqueArr)
        //    {
        //        Console.Write(num + " ");
        //    }

        //    Console.ReadLine(); 
        //}

        //static int[] RemoveDuplicates(int[] input)
        //{

        //    HashSet<int> set = new HashSet<int>();
        //    foreach (int num in input)
        //    {
        //        set.Add(num);
        //    }

        //    int[] result = new int[set.Count];
        //    set.CopyTo(result);
        //    return result;


        #endregion

        #region Question 6
        //    ArrayList numbers = new ArrayList() { 1, 2, 3, 4, 5, 6, 7, 8, 9 };

        //    RemoveOddNumbers(numbers);

        //    Console.WriteLine("ArrayList after removing odd numbers:");
        //    foreach (var num in numbers)
        //    {
        //        Console.Write(num + " ");
        //    }

        //    Console.ReadLine(); 
        //}

        //static void RemoveOddNumbers(ArrayList list)
        //{

        //    for (int i = list.Count - 1; i >= 0; i--)
        //    {
        //        int number = (int)list[i]; 
        //        if (number % 2 != 0)
        //        {
        //            list.RemoveAt(i); 
        //        }
        //    }
        #endregion

        #region Question 7
        //Queue queue = new Queue();

        //queue.Enqueue(1);         
        //queue.Enqueue("Apple");   
        //queue.Enqueue(5.28);      

        //Console.WriteLine("Elements in the queue:");
        //foreach (var item in queue)
        //{
        //    Console.WriteLine(item + " (Type: " + item.GetType().Name + ")");
        //}

        //Console.ReadLine();
        #endregion

        #region Question 8
        //    Stack<int> myStack = PushIntegersToStack();

        //    Console.Write("Enter the target number to search: ");
        //    int target = int.Parse(Console.ReadLine());

        //    SearchInStack(myStack, target);

        //    Console.ReadLine(); 
        //}

        //static Stack<int> PushIntegersToStack()
        //{
        //    Stack<int> stack = new Stack<int>();

        //    stack.Push(10);
        //    stack.Push(20);
        //    stack.Push(30);
        //    stack.Push(40);
        //    stack.Push(50);

        //    return stack;
        //}
        //static void SearchInStack(Stack<int> stack, int target)
        //{
        //    int count = 0;
        //    bool found = false;

        //    Stack<int> temp = new Stack<int>(stack);

        //    while (temp.Count > 0)
        //    {
        //        int value = temp.Pop();
        //        count++;

        //        if (value == target)
        //        {
        //            Console.WriteLine($"Target was found successfully and the count = {count}");
        //            found = true;
        //            break;
        //        }
        //    }

        //    if (!found)
        //    {
        //        Console.WriteLine("Target was not found");
        //    }
        #endregion

        #region Question 9
        //    int[] arr1 = { 1, 2, 3, 4, 4 };
        //    int[] arr2 = { 10, 4, 4 };

        //    List<int> intersection = FindIntersection(arr1, arr2);

        //    Console.WriteLine("Intersection:");
        //    Console.WriteLine("[" + string.Join(", ", intersection) + "]");
        //    Console.ReadLine();
        //}

        //static List<int> FindIntersection(int[] arr1, int[] arr2)
        //{

        //    Dictionary<int, int> freq = new Dictionary<int, int>();
        //    List<int> result = new List<int>();


        //    foreach (int num in arr1)
        //    {
        //        if (freq.ContainsKey(num))
        //            freq[num]++;
        //        else
        //            freq[num] = 1;
        //    }


        //    foreach (int num in arr2)
        //    {
        //        if (freq.ContainsKey(num) && freq[num] > 0)
        //        {
        //            result.Add(num);
        //            freq[num]--;
        //        }
        //    }

        //    return result;
        #endregion

        #region Question 10
        //    ArrayList arr = new ArrayList() { 1, 2, 3, 7, 5 };
        //    int target = 12;

        //    List<int> result = FindContiguousSublist(arr, target);

        //    if (result.Count > 0)
        //        Console.WriteLine("Sublist found: [" + string.Join(", ", result) + "]");
        //    else
        //        Console.WriteLine("No sublist found with the target sum.");

        //    Console.ReadLine(); 
        //}

        //static List<int> FindContiguousSublist(ArrayList arr, int target)
        //{
        //    int sum = 0;
        //    int start = 0;
        //    List<int> result = new List<int>();

        //    for (int end = 0; end < arr.Count; end++)
        //    {
        //        sum += (int)arr[end];

        //        while (sum > target && start < end)
        //        {
        //            sum -= (int)arr[start];
        //            start++;
        //        }


        //        if (sum == target)
        //        {
        //            result.Clear();
        //            for (int i = start; i <= end; i++)
        //                result.Add((int)arr[i]);

        //            return result;
        //        }
        //    }

        //    return result;
        #endregion

        #region Question 11
        Queue<int> q = new Queue<int>(new int[] { 1, 2, 3, 4, 5 });
        int K = 3;

        Console.WriteLine("Original Queue: " + string.Join(", ", q));

        Queue<int> reversedQueue = ReverseFirstK(q, K);

        Console.WriteLine("Modified Queue: " + string.Join(", ", reversedQueue));
        Console.ReadLine(); 
    }

    static Queue<int> ReverseFirstK(Queue<int> queue, int k)
    {
        if (k <= 0 || k > queue.Count)
            return queue;

        Stack<int> stack = new Stack<int>();

        for (int i = 0; i < k; i++)
        {
            stack.Push(queue.Dequeue());
        }

        while (stack.Count > 0)
        {
            queue.Enqueue(stack.Pop());
        }

        int remaining = queue.Count - k;
        for (int i = 0; i < remaining; i++)
        {
            queue.Enqueue(queue.Dequeue());
        }

        return queue;
        #endregion








    }
}
