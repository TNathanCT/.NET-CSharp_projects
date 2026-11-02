using System.Diagnostics;
using System;


namespace InheritanceApp
{
    public enum ItemCondition {New, Good, Worn, Damaged};

    public interface ILendable
    {
        bool isAvailable { get; }
        void Lend(string borrower);
    }

    public interface IFineable
    {
        decimal CalculateFine(int daysLate);
    }


    public struct Isbn
    {
        public string Value { get; set; }

        public Isbn(string _value)
        {

            if (_value.Length < 13)
            {
                throw new ArgumentException();
            }
            Value = _value;
        }

        public string Format(string _value)
        {
            //I had to look the _value.Insert up, I didn't know it.
            _value = _value.Insert(3, "-");
            _value = _value.Insert(4, "-");
            _value = _value.Insert(9, "-");
            _value = _value.Insert(12, "-");

            return _value;
        }
    }


    public abstract class LibraryItem : ILendable
    {
        public string Title { get; set; }
        public ItemCondition Condition { get; set; }

        public LibraryItem(string _title, ItemCondition _condition)
        {
            if (string.IsNullOrEmpty(_title))
            {
                throw new Exception();
            }
            Title = _title;
            Condition = _condition;
        }

        public string _borrower;
        public bool IsAvailable()
        {
            if (string.IsNullOrEmpty(_borrower))
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        public void Lend(string _borrowerparam)
        {
            if (IsAvailable() == false)
            {
                throw new InvalidOperationException();
            }
        }

        public abstract decimal ReplacementCost();

        public void Describe()
        {
            Console.WriteLine($"Title is {Title}");
            Console.WriteLine($"Condition is {Condition}");
            Console.WriteLine($"Availability is {IsAvailable()}");
            Console.WriteLine($"Replacement cost is {ReplacementCost()}");
        }

        public virtual int LoanPeriodDays()
        {
            return 14;
        }
    }


    public class Book : LibraryItem, IFineable
    {
        public Isbn isbn = new Isbn();
        public float originalreplacementcost = 15;


        public string Title { get; set; }
        public ItemCondition Condition { get; set; }


        public Book(string _title, ItemCondition _condition) : base (_title, _condition)
        {
            if (string.IsNullOrEmpty(_title))
            {
                throw new Exception();
            }
            Title = _title;
            Condition = _condition;
        }
        public override decimal ReplacementCost()
        {
            return 15 - ReturnedCondition();
        }

        public decimal ReturnedCondition()
        {
            return 2;// no idea what to put for condition;
        }

        public decimal CalculateFine(int daysLate)
        {
            return (decimal)(daysLate * 0.20f);
        }
    }

    public class ReferenceBook : Book, ILendable
    {

        public string Title { get; set; }
        public ItemCondition Condition { get; set; }

        public ReferenceBook(string _title, ItemCondition _condition) : base(_title, _condition)
        {
            if (string.IsNullOrEmpty(_title))
            {
                throw new Exception();
            }
            Title = _title;
            Condition = _condition;
        }

        public virtual void Lend()
        {
            Console.WriteLine($"This cannot be lent!");
        }
    }

    public class DVD : LibraryItem, IFineable
    {

        public string Title { get; set; }
        public ItemCondition Condition { get; set; }

        public DVD(string _title, ItemCondition _condition) : base (_title, _condition)
        {
            if (string.IsNullOrEmpty(_title))
            {
                throw new Exception();
            }
            Title = _title;
            Condition = _condition;
        }

        public float originalreplacementcost = 10;
        public override int LoanPeriodDays()
        {
            return 7;
        }

        public override decimal ReplacementCost()
        {
            return (decimal)originalreplacementcost;
        }

        public decimal CalculateFine(int daysLate)
        {
            return (decimal)(daysLate * 1f);
        }

    }








    class Program
    {

        static void Main()
        {

        }
    }
}
