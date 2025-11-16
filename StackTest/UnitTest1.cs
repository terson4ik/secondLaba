using Microsoft.VisualStudio.TestTools.UnitTesting;
using StackLibrary;
using System;

namespace StackUnitTests
{
    [TestClass]
    public class StackTests
    {
        [TestMethod()]
        public void StackDefaultConstructor()
        {
            // Arrange 
            const string EXPECTED_STRING = "Size: 0, Content: []";

            // Act
            Stack s = new Stack();

            // Assert
            Assert.AreEqual(EXPECTED_STRING, s.ToString(), "Empty stack string is not correct");
            Assert.IsTrue(!s, "Empty stack should evaluate to false with ! operator");
            Assert.IsFalse(s ? true : false, "Empty stack should evaluate to false");
        }

        [TestMethod()]
        public void StacksBooleanOperatorsEmptyAndNonEmpty()
        {
            // Arrange 
            const double VAL1 = 4;
            const double VAL2 = 8;
            const double VAL3 = 12;

            // Act
            Stack s1 = new Stack();
            Stack s2 = new Stack(VAL1, VAL2, VAL3);

            // Assert
            Assert.IsFalse(s1 ? true : false, "Empty stack should be false");
            Assert.IsTrue(s2 ? true : false, "Non-empty stack should be true");
        }

        [TestMethod()]
        public void StacksExclamationMarkOperatorEmptyAndNonEmpty()
        {
            // Arrange 
            const double VAL1 = 9;
            const double VAL2 = 18;
            const double VAL3 = 27;

            // Act
            Stack s1 = new Stack();
            Stack s2 = new Stack(VAL1, VAL2, VAL3);

            // Assert
            Assert.IsTrue(!s1, "! operator on empty stack should return true");
            Assert.IsFalse(!s2, "! operator on non-empty stack should return false");
        }

        [TestMethod()]
        public void StackParamsConstructor()
        {
            // Arrange 
            const double FIRST_VALUE = 13.0;
            const double SECOND_VALUE = 26.0;
            const int EXPECTED_SIZE = 2;
            const string EXPECTED_STRING = "Size: 2, Content: [[26] -> [13]]";

            // Act
            Stack s = new Stack(FIRST_VALUE, SECOND_VALUE);

            // Assert
            Assert.AreEqual(EXPECTED_SIZE, s.Size, "Stack size is not correct");
            Assert.AreEqual(EXPECTED_STRING, s.ToString(), "Stack string representation is not correct");
        }

        [TestMethod()]
        public void StackPeekTopNonEmpty()
        {
            // Arrange 
            const double FIRST_VALUE = 23.0;
            const double SECOND_VALUE = 46.0;
            const double EXPECTED_TOP = 46.0;
            const int EXPECTED_SIZE = 2;
            const string EXPECTED_STRING = "Size: 2, Content: [[46] -> [23]]";

            // Act
            Stack s = new Stack(FIRST_VALUE, SECOND_VALUE);
            double d = s.PeekTop();

            // Assert
            Assert.AreEqual(EXPECTED_SIZE, s.Size, "Size should not change after PeekTop");
            Assert.AreEqual(EXPECTED_STRING, s.ToString(), "Stack should not change after PeekTop");
            Assert.AreEqual(EXPECTED_TOP, d, "PeekTop returned wrong value");
        }

        [TestMethod()]
        public void StackCopyConstructor()
        {
            // Arrange 
            const double FIRST_VALUE = 29.0;
            const double SECOND_VALUE = 58.0;
            const string COPY_UNCHANGED = "Size: 2, Content: [[58] -> [29]]";
            const int ORIGINAL_SIZE_AFTER = 1;

            // Act
            Stack original = new Stack(FIRST_VALUE, SECOND_VALUE);
            Stack copy = new Stack(original);

            // Assert
            Assert.AreEqual(original.Size, copy.Size, "Copy should have same size as original initially");
            Assert.AreEqual(original.ToString(), copy.ToString(), "Copy should have same content as original initially");

            // Act
            StackElement temp = new StackElement(0.0);
            original = original > temp;

            // Assert
            Assert.AreEqual(COPY_UNCHANGED, copy.ToString(), "Copy should remain unchanged after original modification");
            Assert.AreEqual(ORIGINAL_SIZE_AFTER, original.Size, "Original size should decrease after pop");
        }

        [TestMethod()]
        public void StackIndexerGetSet()
        {
            // Arrange 
            const double VAL1 = 31.0;
            const double VAL2 = 62.0;
            const double VAL3 = 93.0;
            const double NEW_VALUE = 888.0;
            const int INDEX_TO_SET = 1;

            // Act
            Stack s = new Stack(VAL1, VAL2, VAL3);
            s[INDEX_TO_SET] = NEW_VALUE;

            // Assert
            Assert.AreEqual(NEW_VALUE, s[INDEX_TO_SET], "Indexer did not set value correctly");
        }

        [TestMethod()]
        public void StackInsertOperatorPush()
        {
            // Arrange 
            const double FIRST_VALUE = 125.0;
            const double SECOND_VALUE = 250.0;
            const double THIRD_VALUE = 375.0;
            const int EXPECTED_SIZE = 3;
            const string EXPECTED_STRING = "Size: 3, Content: [[375] -> [250] -> [125]]";

            // Act
            Stack s = new Stack(FIRST_VALUE, SECOND_VALUE);
            s = s < new StackElement(THIRD_VALUE);

            // Assert
            Assert.AreEqual(EXPECTED_SIZE, s.Size, "Stack size after push is not correct");
            Assert.AreEqual(EXPECTED_STRING, s.ToString(), "Stack content after push is not correct");
        }

        [TestMethod()]
        public void StackOperatorPop()
        {
            // Arrange 
            const double FIRST_VALUE = 150.0;
            const double SECOND_VALUE = 300.0;
            const double EXPECTED_POPPED = 300.0;
            const int EXPECTED_SIZE = 1;
            const string EXPECTED_STRING = "Size: 1, Content: [[150]]";

            // Act
            Stack s = new Stack(FIRST_VALUE, SECOND_VALUE);
            StackElement receiver = new StackElement(-1.0);
            s = s > receiver;

            // Assert
            Assert.AreEqual(EXPECTED_POPPED, receiver.data, "Popped value is not correct");
            Assert.AreEqual(EXPECTED_SIZE, s.Size, "Stack size after pop is not correct");
            Assert.AreEqual(EXPECTED_STRING, s.ToString(), "Stack content after pop is not correct");
        }

        //23
        [TestMethod()]
        public void StackOperatorPopEmpty()
        {
            // Arrange 
            Stack empty = new Stack();

            // Act & Assert
            Assert.ThrowsException<InvalidOperationException>(() =>
            {
                StackElement se = new StackElement(0);
                empty = empty > se;
            }, "Pop operator on empty stack should throw InvalidOperationException");
        }

        [TestMethod()]
        public void StackInsertOperatorEmpty()
        {
            // Arrange 
            const double VALUE_TO_PUSH = 67.5;
            const int EXPECTED_SIZE = 1;
            const string EXPECTED_STRING = "Size: 1, Content: [[67,5]]";

            // Act
            Stack empty = new Stack();
            empty = empty < new StackElement(VALUE_TO_PUSH);

            // Assert
            Assert.AreEqual(EXPECTED_SIZE, empty.Size, "Size after push to empty stack is not correct");
            Assert.AreEqual(EXPECTED_STRING, empty.ToString(), "Content after push to empty stack is not correct");
        }

        [TestMethod()]
        public void ExplicitStackToArray()
        {
            // Arrange 
            const double FIRST_VALUE = 41.0;
            const double SECOND_VALUE = 82.0;
            double[] EXPECTED_ARRAY = new double[] { SECOND_VALUE, FIRST_VALUE };

            // Act
            Stack s = new Stack(FIRST_VALUE, SECOND_VALUE);
            double[] arr = (double[])s;

            // Assert
            CollectionAssert.AreEqual(EXPECTED_ARRAY, arr, "Explicit conversion to array is not correct");
        }

        [TestMethod()]
        public void ExplicitToArrayEmptyStack()
        {
            // Arrange 
            Stack s = new Stack();

            // Act & Assert
            Assert.ThrowsException<InvalidOperationException>(() => (double[])s,
                "Explicit conversion of empty stack should throw InvalidOperationException");
        }

        [TestMethod()]
        public void ImplicitArrayToStackConversion()
        {
            // Arrange 
            const double FIRST_VALUE = 73.0;
            const double SECOND_VALUE = 146.0;
            const int EXPECTED_SIZE = 2;
            const string EXPECTED_STRING = "Size: 2, Content: [[146] -> [73]]";
            double[] input = new double[] { FIRST_VALUE, SECOND_VALUE };

            // Act
            Stack s2 = new Stack();
            s2 = input;

            // Assert
            Assert.AreEqual(EXPECTED_SIZE, s2.Size, "Size after implicit conversion is not correct");
            Assert.AreEqual(EXPECTED_STRING, s2.ToString(), "Content after implicit conversion is not correct");
        }

        [TestMethod()]
        public void ImplicitArrayToStackConversionNullArray()
        {
            // Arrange 
            double[] arr = null;

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() =>
            {
                Stack s = arr;
            }, "Implicit conversion from null array should throw ArgumentNullException");
        }

        [TestMethod()]
        public void StacksAndNullsEqualsAndEqualityOperators()
        {
            // Arrange 
            const double VAL1 = 47.0;
            const double VAL2 = 94.0;
            const double VAL3 = 141.0;
            const double VAL4 = 188.0;

            // Act
            Stack a = new Stack(VAL1, VAL2);
            Stack b = new Stack(VAL1, VAL2);
            Stack c = new Stack(VAL3, VAL4);

            // Assert
            Assert.IsTrue(a == b, "Equal stacks should return true with == operator");
            Assert.IsFalse(a != b, "Equal stacks should return false with != operator");
            Assert.IsFalse(a == c, "Different stacks should return false with == operator");
            Assert.IsFalse(a == null, "Stack compared to null should return false");
            Assert.IsTrue(a != null, "Stack compared to null with != should return true");
        }

        [TestMethod()]
        public void StackGreaterAndLess()
        {
            // Arrange 
            const double SMALL_VALUE = 53.0;
            const double BIG_VAL1 = 106.0;
            const double BIG_VAL2 = 159.0;
            const double BIG_VAL3 = 212.0;

            // Act
            Stack small = new Stack(SMALL_VALUE);
            Stack big = new Stack(BIG_VAL1, BIG_VAL2, BIG_VAL3);

            // Assert
            Assert.IsTrue(big > small, "Bigger stack should be greater than smaller");
            Assert.IsTrue(small < big, "Smaller stack should be less than bigger");
            Assert.IsFalse(small > big, "Smaller stack should not be greater than bigger");
            Assert.IsFalse(big < small, "Bigger stack should not be less than smaller");
        }

        [TestMethod()]
        public void StackGreaterOrEqualAndLessOrEqual()
        {
            // Arrange 
            const double VAL1 = 59.0;
            const double VAL2 = 118.0;
            const double VAL3 = 177.0;

            // Act
            Stack a = new Stack(VAL1, VAL2);
            Stack b = new Stack(VAL1, VAL2);
            Stack c = new Stack(VAL3);

            // Assert
            Assert.IsTrue(a >= b, "Equal stacks should satisfy >= operator");
            Assert.IsTrue(a <= b, "Equal stacks should satisfy <= operator");
            Assert.IsTrue(a >= c, "Bigger stack should satisfy >= with smaller");
            Assert.IsFalse(c >= a, "Smaller stack should not satisfy >= with bigger");
        }

        [TestMethod()]
        public void StackPeekTopEmpty()
        {
            // Arrange 
            Stack s = new Stack();

            // Act & Assert
            Assert.ThrowsException<InvalidOperationException>(() => s.PeekTop(),
                "PeekTop on empty stack should throw InvalidOperationException");
        }

        [TestMethod()]
        public void StackPushPopOperations()
        {
            // Arrange 
            const double PUSH1 = 61.0;
            const double PUSH2 = 122.0;
            const double PUSH3 = 183.0;
            const int EXPECTED_FINAL_SIZE = 1;
            const double EXPECTED_REMAINING = PUSH1;

            // Act
            Stack s = new Stack();
            s = s < new StackElement(PUSH1);
            s = s < new StackElement(PUSH2);
            s = s < new StackElement(PUSH3);
            StackElement e1 = new StackElement(0);
            s = s > e1;
            StackElement e2 = new StackElement(0);
            s = s > e2;

            // Assert
            Assert.AreEqual(PUSH3, e1.data, "First popped element is not correct");
            Assert.AreEqual(PUSH2, e2.data, "Second popped element is not correct");
            Assert.AreEqual(EXPECTED_FINAL_SIZE, s.Size, "Final size is not correct");
            Assert.AreEqual(EXPECTED_REMAINING, s.PeekTop(), "Remaining element is not correct");
        }
    }
   
}