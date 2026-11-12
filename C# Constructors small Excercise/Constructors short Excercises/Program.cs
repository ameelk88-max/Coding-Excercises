namespace Constructors_short_Excercises
{ 
    // Constructors Questions


    /* Task 1, easy: Create a class called "Car" with the properties Brand and Year.
    Write a constructor that sets both values. In the program, create a car and print its data to the console.     Schwierigkeit: Einfach     */

    internal class Car // create class and put variable inside
    {
       public string Brand { get; set; } // make variables public not static so each object made from this class has it's own variables
       public int Year  { get; set; }

        public Car (string a, int b ) // create Constructor and add parameters so when I create objects from this class they chagne the value of their variables
        {
            Brand = a;
            Year = b;
        }

    }

    /*   Task 2, medium: Create a class called "BankAccount" with Owner and Balance. Write two constructors: 
    one that takes both values, and one that takes only the owner and sets the balance to zero. The second 
    one should call the first one using "this".   Schwierigkeit: mittel    */
    class BankAccount 
    {
        public string Owner {  get; set; }
        public double Balance { get; set; }

        public BankAccount (string owner, double balance) // first Constructor
        {
            // change the value of variables so each object has it's uniqe values
         Owner = owner; 
         Balance = balance;
        }

        public BankAccount(string owner) : this (owner, 0) // "this" will use the last constructor and gives it owner string and 0 as parameters, because it has exactly same number of parameters  
        {
            
        }

    }

    /* Exercise 4, difficult: hard. Create a class "BankAccount2" with Id, Owner and Balance.
     *
     * 1. The Id is assigned automatically: the first account gets 1, the next gets 2, and so on.
     *    (Hint: static counter).
     *
     * 2. There are three constructors that call each other using this(...):
     *    - BankAccount(string owner)                      -> Starting balance 0
     *    - BankAccount(string owner, double startBalance) -> The main constructor
     *    - BankAccount(BankAccount other)                 -> Copy constructor
     *
     * 3. The main constructor checks: Owner must not be empty and the
     *    starting balance must not be negative. Otherwise, an exception is thrown.
     *
     * 4. The copy gets a NEW Id, but the same Owner and the same Balance.
     * */
    class BankAccount2
    {
        // write Variables
        static int nextId; // speichert Fortschritt
        public int id;
        public string Owner;
        public double Balance;

        public BankAccount2(string owner)
        {
            if (string.IsNullOrWhiteSpace(owner))
            {
                throw new ArgumentException("Wrong values");
            }

            id = ++nextId; // static nextID will save the new value with +1 so no 2 ids have the same value
            Owner = owner;
        }

        public BankAccount2(string owner, double startBalance) : this(owner)
        {
            if (startBalance < 0)
            {
                throw new ArgumentException("Wrong values");
            }

            Balance = startBalance; // change only this because the last Constructor will change the owner
        }

        public BankAccount2(BankAccount2 other) : this(other.Owner, other.Balance) // get the values of the Object that you put as parameter
        {

        }
    }



    internal class Program
    {
        static void Main(string[] args)
        {
            // make object from class Car and write it in Console
            Car car1 = new Car("BMW",2020);
            Console.WriteLine("Car1 informations:\n" +"Brand: " +car1.Brand + "\nYear: " +car1.Year);

            // second task
            BankAccount account = new BankAccount("Olivar");
            Console.WriteLine("Owner is " + account.Owner+ " Balance:" + account.Balance);

            //third Task
            BankAccount2 obj = new BankAccount2("Max",3000);
            BankAccount2 obj2 = new BankAccount2(obj);
            Console.WriteLine(obj2.Owner +" has " +obj2.Balance);
        }
    }
}

