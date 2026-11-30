using Lab3.Classes;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Lab3.Tests
{
    [TestClass]
    public class MyLinkedListTest
    {
        private Taxi CreateTaxi(string manufacturer, string carNumber, int mileage = 10)
        {
            return new Taxi(new Car(manufacturer, "Model", DateTime.Now, carNumber, mileage), new Driver("Name", "LastName", carNumber));
        }

        /// <summary>
        /// Checks if Count increases after adding one element.
        /// </summary>
        [TestMethod]
        public void Append_CheckCount_Equals1()
        {
            MyLinkedList<Taxi> taxis = new MyLinkedList<Taxi>();
            taxis.Append(CreateTaxi("Manufacturer", "123"));
            Assert.AreEqual(1, taxis.Count);
        }

        /// <summary>
        /// Checks if Count is correct after adding multiple elements.
        /// </summary>
        [TestMethod]
        public void Append_MultipleItems_CorrectCount()
        {
            MyLinkedList<Taxi> taxis = new MyLinkedList<Taxi>();
            taxis.Append(CreateTaxi("A", "111"));
            taxis.Append(CreateTaxi("B", "222"));
            taxis.Append(CreateTaxi("C", "333"));
            Assert.AreEqual(3, taxis.Count);
        }
        /// <summary>
        /// Checks if string list appends and retrieves correctly.
        /// </summary>
        [TestMethod]
        public void Append_StringList_ReturnsCorrectValue()
        {
            MyLinkedList<string> list = new MyLinkedList<string>();
            list.Append("hello");
            list.Append("world");
            list.Begin();
            Assert.AreEqual("hello", list.Get());
        }
        /// <summary>
        /// Checks if int list appends and retrieves correctly.
        /// </summary>
        [TestMethod]
        public void Append_IntList_ReturnsCorrectValue()
        {
            MyLinkedList<string> list = new MyLinkedList<string>();
            list.Append("3");
            list.Append("4");
            list.Begin();
            Assert.AreEqual("3", list.Get());
        }
        /// <summary>
        /// Checks if duplicates are removed correctly based on Count.
        /// </summary>
        [TestMethod]
        public void RemoveDuplicates_CheckCount_ExpectedResult()
        {
            MyLinkedList<Taxi> taxis = new MyLinkedList<Taxi>();
            Taxi taxi1 = CreateTaxi("Manufacturer", "123");
            Taxi taxi2 = CreateTaxi("Manufacturer2", "1232");
            taxis.Append(taxi1);
            taxis.Append(taxi1);
            taxis.Append(taxi2);
            taxis.RemoveDuplicates();
            Assert.AreEqual(2, taxis.Count);
        }
        /// <summary>
        /// Checks if integer duplicates are removed.
        /// </summary>
        [TestMethod]
        public void RemoveDuplicates_IntegerList_CorrectCount()
        {
            MyLinkedList<int> list = new MyLinkedList<int>();
            list.Append(5);
            list.Append(5);
            list.Append(7);
            list.RemoveDuplicates();
            Assert.AreEqual(2, list.Count);
        }
        /// <summary>
        /// Checks that an empty list does not cause an error.
        /// </summary>
        [TestMethod]
        public void RemoveDuplicates_EmptyList_CountIsZero()
        {
            MyLinkedList<Taxi> taxis = new MyLinkedList<Taxi>();
            taxis.RemoveDuplicates();
            Assert.AreEqual(0, taxis.Count);
        }

        /// <summary>
        /// Checks that a list without duplicates remains unchanged.
        /// </summary>
        [TestMethod]
        public void RemoveDuplicates_NoDuplicates_CountUnchanged()
        {
            MyLinkedList<Taxi> taxis = new MyLinkedList<Taxi>();
            taxis.Append(CreateTaxi("A", "111"));
            taxis.Append(CreateTaxi("B", "222"));
            taxis.RemoveDuplicates();
            Assert.AreEqual(2, taxis.Count);
        }

        /// <summary>
        /// Checks that if all elements are the same, only one remains.
        /// </summary>
        [TestMethod]
        public void RemoveDuplicates_AllSame_CountIsOne()
        {
            MyLinkedList<Taxi> taxis = new MyLinkedList<Taxi>();
            Taxi taxi = CreateTaxi("A", "111");
            taxis.Append(taxi);
            taxis.Append(taxi);
            taxis.Append(taxi);
            taxis.RemoveDuplicates();
            Assert.AreEqual(1, taxis.Count);
        }


        /// <summary>
        /// Checks if the clone Count matches the original.
        /// </summary>
        [TestMethod]
        public void Clone_CheckCount_SameCount()
        {
            MyLinkedList<Taxi> taxis = new MyLinkedList<Taxi>();
            taxis.Append(CreateTaxi("A", "111"));
            taxis.Append(CreateTaxi("B", "222"));
            MyLinkedList<Taxi> clone = taxis.Clone();
            Assert.AreEqual(taxis.Count, clone.Count);
        }

        /// <summary>
        /// Checks if the clone contains the same elements.
        /// </summary>
        [TestMethod]
        public void Clone_CheckIfSameElements()
        {
            MyLinkedList<Taxi> taxis = new MyLinkedList<Taxi>();
            taxis.Append(CreateTaxi("Toyota", "123"));
            MyLinkedList<Taxi> clone = taxis.Clone();
            taxis.Begin();
            clone.Begin();
            Assert.AreEqual(taxis.Get().CarInfo().Manufacturer, clone.Get().CarInfo().Manufacturer);
        }

        /// <summary>
        /// Checks that cloning an empty list results in an empty list.
        /// </summary>
        [TestMethod]
        public void Clone_EmptyList_CountIsZero()
        {
            MyLinkedList<Taxi> taxis = new MyLinkedList<Taxi>();
            MyLinkedList<Taxi> clone = taxis.Clone();
            Assert.AreEqual(0, clone.Count);
        }


        /// <summary>
        /// Checks if the first element after sorting is the smallest.
        /// </summary>
        [TestMethod]
        public void Sort_CheckFirstElement()
        {
            MyLinkedList<Taxi> taxis = new MyLinkedList<Taxi>();
            taxis.Append(CreateTaxi("B", "111"));
            taxis.Append(CreateTaxi("A", "222"));
            taxis.Sort();
            taxis.Begin();
            Assert.AreEqual("A", taxis.Get().CarInfo().Manufacturer);
        }

        /// <summary>
        /// Checks that Count does not change after sorting.
        /// </summary>
        [TestMethod]
        public void Sort_CountUnchanged()
        {
            MyLinkedList<Taxi> taxis = new MyLinkedList<Taxi>();
            taxis.Append(CreateTaxi("B", "111"));
            taxis.Append(CreateTaxi("A", "222"));
            taxis.Sort();
            Assert.AreEqual(2, taxis.Count);
        }
        /// <summary>
        /// Checks if integer list sorts correctly.
        /// </summary>
        [TestMethod]
        public void Sort_IntegerList_CorrectOrder()
        {
            MyLinkedList<int> list = new MyLinkedList<int>();
            list.Append(3);
            list.Append(1);
            list.Append(2);
            list.Sort();
            list.Begin();
            Assert.AreEqual(1, list.Get());
        }
        /// <summary>
        /// Checks that a single-element list does not cause an error.
        /// </summary>
        [TestMethod]
        public void Sort_SingleElement_NoException()
        {
            MyLinkedList<Taxi> taxis = new MyLinkedList<Taxi>();
            taxis.Append(CreateTaxi("A", "111"));
            taxis.Sort();
            Assert.AreEqual(1, taxis.Count);
        }

        /// <summary>
        /// Checks that an empty list does not cause an error.
        /// </summary>
        [TestMethod]
        public void Sort_EmptyList_NoException()
        {
            MyLinkedList<Taxi> taxis = new MyLinkedList<Taxi>();
            taxis.Sort();
            Assert.AreEqual(0, taxis.Count);
        }

        /// <summary>
        /// Checks if string list sorts alphabetically.
        /// </summary>
        [TestMethod]
        public void Sort_StringList_InOrder()
        {
            MyLinkedList<string> list = new MyLinkedList<string>();
            list.Append("banana");
            list.Append("apple");
            list.Append("cherry");
            list.Sort();
            list.Begin();
            Assert.AreEqual("apple", list.Get());
        }
        /// <summary>
        /// Checks if Begin sets the pointer to the first element.
        /// </summary>
        [TestMethod]
        public void Begin_SetsPointerToHead()
        {
            MyLinkedList<Taxi> taxis = new MyLinkedList<Taxi>();
            taxis.Append(CreateTaxi("A", "111"));
            taxis.Begin();
            Assert.IsTrue(taxis.Exist());
        }

        /// <summary>
        /// Checks if Exist returns false for an empty list.
        /// </summary>
        [TestMethod]
        public void Exist_EmptyList_ReturnsFalse()
        {
            MyLinkedList<Taxi> taxis = new MyLinkedList<Taxi>();
            taxis.Begin();
            Assert.IsFalse(taxis.Exist());
        }

        /// <summary>
        /// Checks if Next moves the pointer to the next element.
        /// </summary>
        [TestMethod]
        public void Next_MovesToNextNode()
        {
            MyLinkedList<Taxi> taxis = new MyLinkedList<Taxi>();
            taxis.Append(CreateTaxi("A", "111"));
            taxis.Append(CreateTaxi("B", "222"));
            taxis.Begin();
            taxis.Next();
            Assert.AreEqual("B", taxis.Get().CarInfo().Manufacturer);
        }

        /// <summary>
        /// Checks if Exist returns false after passing all elements.
        /// </summary>
        [TestMethod]
        public void Next_PastEnd_ExistIsFalse()
        {
            MyLinkedList<Taxi> taxis = new MyLinkedList<Taxi>();
            taxis.Append(CreateTaxi("A", "111"));
            taxis.Begin();
            taxis.Next();
            Assert.IsFalse(taxis.Exist());
        }

        /// <summary>
        /// Checks if Get returns the correct element.
        /// </summary>
        [TestMethod]
        public void Get_ReturnsCorrectData()
        {
            MyLinkedList<Taxi> taxis = new MyLinkedList<Taxi>();
            taxis.Append(CreateTaxi("Toyota", "123"));
            taxis.Begin();
            Assert.AreEqual("Toyota", taxis.Get().CarInfo().Manufacturer);
        }
    }
}