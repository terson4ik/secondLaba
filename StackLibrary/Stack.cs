using System;
using System.Text;

namespace StackLibrary
{
    public class StackElement
    {
        public double data;
        public StackElement nextElement;
        public StackElement(double data)
        {
            this.data = data;
            nextElement = null;
        }
        public StackElement(StackElement other)
        {
            if (other == null) throw new ArgumentNullException(nameof(other));
            data = other.data;
            nextElement = null;
        }
        public override string ToString() => "[" + data + "]";
        public override bool Equals(object obj) =>
            obj is StackElement other && data.Equals(other.data);

        public override int GetHashCode() => data.GetHashCode();
    }

    public class Stack : IStack
    {
        private StackElement head;
        public Stack(params double[] values) : this()
        {
            if (values == null) return;
            for (int i = 0; i < values.Length; i++)
            {
                Push(values[i]);
            }
        }
        public Stack(Stack other) : this()
        {
            if (other == null || other.Size == 0) return;

            double[] temp = new double[other.Size];
            StackElement current = other.head;
            int index = other.Size - 1;

            while (current != null)
            {
                temp[index--] = current.data;
                current = current.nextElement;
            }

            for (int i = 0; i < temp.Length; i++)
            {
                Push(temp[i]);
            }
        }

        public int Size { get; private set; }
        private StackElement Peek()
        {
            if (head == null) throw new InvalidOperationException("Stack is empty.");
            return head;
        }

        public double PeekTop()
        {
            return Peek().data;
        }
        internal StackElement Head => head;
        public Stack()
        {
            head = null;
            Size = 0;
        }

        public void Push(double data)
        {
            StackElement node = new StackElement(data)
            {
                nextElement = head
            };
            head = node;
            Size++;
        }

        public StackElement Pop()
        {
            if (head == null) throw new InvalidOperationException("Stack is empty.");

            StackElement node = head;
            head = head.nextElement;
            node.nextElement = null;
            Size--;
            return node;
        }

        public double this[int index]
        {
            get => GetNodeAt(index).data;
            set => GetNodeAt(index).data = value;
        }

        private StackElement GetNodeAt(int index)
        {
            if (index < 0 || index >= Size) throw new IndexOutOfRangeException();

            StackElement current = head;
            for (int i = 0; i < index; i++)
            {
                current = current.nextElement;
            }
            return current;
        }

        public override string ToString()
        {
            if (head == null) return "Size: 0, Content: []";

            string result = "[";
            StackElement current = head;

            while (current != null)
            {
                result = result + current;

                current = current.nextElement;
                if (current != null)
                {
                    result = result + " -> ";
                }
            }

            result = result + "]";

            return "Size: " + Size + ", Content: " + result;
        }
        public override bool Equals(object obj)
        {
            if (!(obj is Stack other) || Size != other.Size) return false;
            if (ReferenceEquals(this, other)) return true;

            StackElement a = head;
            StackElement b = other.head;

            while (a != null)
            {
                if (!a.Equals(b)) return false;
                a = a.nextElement;
                b = b.nextElement;
            }

            return true;
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 27;
                StackElement current = head;
                while (current != null)
                {
                    hash = hash * 36 + current.data.GetHashCode();
                    current = current.nextElement;
                }
                return hash;
            }
        }

        public static Stack operator <(Stack stack, StackElement element)
        {
            if (stack == null) throw new ArgumentNullException(nameof(stack));
            if (element == null) throw new ArgumentNullException(nameof(element));

            stack.Push(element.data);
            return stack;
        }

        public static Stack operator >(Stack stack, StackElement receiver)
        {
            if (stack == null) throw new ArgumentNullException(nameof(stack));
            if (receiver == null) throw new ArgumentNullException(nameof(receiver));

            StackElement popped = stack.Pop();
            receiver.data = popped.data;
            return stack;
        }

        public static bool operator true(Stack stack) => stack != null && stack.Size > 0;
        public static bool operator false(Stack stack) => stack == null || stack.Size == 0;
        public static bool operator !(Stack stack) => stack == null || stack.Size == 0;

        public static bool operator ==(Stack left, Stack right)
        {
            if (ReferenceEquals(left, right)) return true;
            if (left is null || right is null) return false;
            return left.Equals(right);
        }

        public static bool operator !=(Stack left, Stack right) => !(left == right);

        private static int SafeSize(Stack stack)
        {
            if (stack == null)
                return 0;
            else
                return stack.Size;
        }


        public static bool operator >(Stack left, Stack right) => SafeSize(left) > SafeSize(right);
        public static bool operator <(Stack left, Stack right) => SafeSize(left) < SafeSize(right);
        public static bool operator >=(Stack left, Stack right) => SafeSize(left) >= SafeSize(right);
        public static bool operator <=(Stack left, Stack right) => SafeSize(left) <= SafeSize(right);

        public static explicit operator double[](Stack stack)
        {
            if (stack == null || stack.Size == 0) throw new InvalidOperationException("Stack is empty.");

            double[] result = new double[stack.Size];
            StackElement current = stack.head;
            int index = 0;

            while (current != null)
            {
                result[index++] = current.data;
                current = current.nextElement;
            }

            return result;
        }

        public static implicit operator Stack(double[] values)
        {
            if (values == null) throw new ArgumentNullException(nameof(values));
            return new Stack(values);
        }
    }
}