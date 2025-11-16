using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StackLibrary;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack s = new Stack();
            Console.WriteLine("Empty stack: " + s);

            if (!s)
            {
                Console.WriteLine("Stack is empty, pushing elements...");
                s = s < new StackElement(10);
                s = s < new StackElement(20);
                s = s < new StackElement(30);
                s = s < new StackElement(40);
                Console.WriteLine("After push: " + s);
            }

            Console.WriteLine("Popping elements from stack:");
            StackElement receiver = new StackElement(0);
            s = s > receiver;
            Console.WriteLine("Popped: " + receiver.data);
            s = s > receiver;
            Console.WriteLine("Popped: " + receiver.data);
            Console.WriteLine("Stack after pop: " + s);

            Console.WriteLine("Stack with parameters");
            Stack s2 = new Stack(5, 10, 15, 20, 25);
            Console.WriteLine("Created stack: " + s2);

            if (s2)
            {
                Console.WriteLine("Stack is not empty, performing operations...");
                StackElement temp = new StackElement(0);

                s2 = s2 > temp;
                Console.WriteLine("Popped: " + temp.data);
                s2 = s2 > temp;
                Console.WriteLine("Popped: " + temp.data);

                Console.WriteLine("Stack: " + s2);

                Console.WriteLine("Pushing new elements...");
                s2 = s2 < new StackElement(100);
                s2 = s2 < new StackElement(200);
                s2 = s2 < new StackElement(300);
                Console.WriteLine("Stack: " + s2);
            }

            Console.WriteLine("Conversions");
            Stack s3 = new Stack(7, 14, 21, 28);
            Console.WriteLine("Original stack: " + s3);

            double[] arr = (double[])s3;
            Console.Write("Array: ");
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write(arr[i] + " ");
            }
            Console.WriteLine();

            double[] newArr = { 3, 6, 9, 12, 15 };
            Stack s4 = newArr;
            Console.WriteLine("Stack from array: " + s4);

            Console.WriteLine("Indexer");
            Console.WriteLine("Element [0]: " + s4[0]);
            Console.WriteLine("Element [2]: " + s4[2]);
            s4[1] = 999;
            Console.WriteLine("After s4[1] = 999: " + s4);

            Console.WriteLine("Comparison");
            Stack s5 = new Stack(1, 2, 3);
            Stack s6 = new Stack(1, 2, 3);
            Stack s7 = new Stack(4, 5, 6);

            Console.WriteLine("s5: " + s5);
            Console.WriteLine("s6: " + s6);
            Console.WriteLine("s7: " + s7);
            Console.WriteLine("s5 == s6: " + (s5 == s6));
            Console.WriteLine("s5 == s7: " + (s5 == s7));
            Console.WriteLine("s7 > s5: " + (s7 > s5));

            Console.WriteLine("Peek");
            Console.WriteLine("Top element of s7: " + s7.PeekTop());
            Console.WriteLine("Stack unchanged: " + s7);

            Console.WriteLine("Copying");
            Stack original = new Stack(11, 22, 33);
            Stack copy = new Stack(original);
            Console.WriteLine("Original: " + original);
            Console.WriteLine("Copy: " + copy);

            StackElement elem = new StackElement(0);
            original = original > elem;
            Console.WriteLine("After pop from original:");
            Console.WriteLine("Original: " + original);
            Console.WriteLine("Copy: " + copy);
        }
    }
}
