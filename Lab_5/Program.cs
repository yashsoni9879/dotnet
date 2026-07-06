namespace Lab_5
{
    //5.3
    //class BankAccount
    //{
    //    private decimal balance;
    //    private String Accountnumber;
    //    public BankAccount(decimal initialBalance, String accountnumber)
    //    {
    //        balance = initialBalance;
    //        Accountnumber = accountnumber;
    //    }
    //    public void Withdraw(decimal amount)
    //    {
    //        try {
    //            if (amount > balance)
    //            {
    //                throw new InvalidOperationException("Insufficient funds.");
    //            }

    //            balance -= amount;
    //        }
    //        catch(InvalidOperationException ex)
    //        {
    //            Console.WriteLine("Error: " + ex.Message);
    //        }


    //    }
    //    public void GetBalance()
    //    {
    //        Console.WriteLine("Current balance: " + balance);
    //        Console.WriteLine("Account number: " + Accountnumber);
    //    }
    //}

    //5.4

    //class Student
    //{
    //    public int Id;
    //    public string Name;
    //    public int marks;
    //    public Student(int id, string name, int marks)
    //    {
    //        Id = id;
    //        Name = name;
    //        this.marks = marks;
    //    }

    //    public void Display()
    //    {
    //        try
    //        {
    //            if (marks < 0 || marks > 100)
    //            {
    //                throw new InvalidMarkException(
    //                    "Marks are between 1 to 100.");
    //            }
    //        } catch(InvalidMarkException ex) { 
    //            Console.WriteLine("Error: " + ex.Message);
    //        }

    //        Console.WriteLine($"ID: {Id}, Name: {Name}, Marks: {marks}");
    //    }
    //}

    //5.5

    //class Employee
    //{

    //}
    //class Manager : Employee
    //{
    //    public String Name;
    //    public int Salary;

    //    public Manager(String name,int salary) {
    //        Salary=salary;
    //        Name = name;
    //    }
    //    public void salary()
    //    {
    //        if(Salary < 0)
    //        {
    //            throw new InvalidSalaryException("Salary cannot be negative.");
    //        }
    //        Console.WriteLine("Manager Name: " + Name);
    //        Console.WriteLine("Manager Salary: " + Salary);
    //    }
    //}
    //class InvalidSalaryException : Exception
    //{
    //    public InvalidSalaryException(string message) : base(message)
    //    {
    //    }
    //}

    //5.6

    

    internal class Program
    {
        static void Main(string[] args)
        {
            //5.1
            //try
            //{
            //    Console.WriteLine("Enter number : ");
            //    int a = Convert.ToInt32(Console.ReadLine());

            //    Console.WriteLine("Enter divisor : ");
            //    int b = Convert.ToInt32(Console.ReadLine());

            //    int ans = a / b;

            //    Console.WriteLine(
            //           $"Result = {ans}");
            //}
            //catch (DivideByZeroException) { 
            //    Console.WriteLine("Error: Division by zero is not allowed.");
            //}
            //finally
            //{
            //    Console.WriteLine("Execution completed.");
            //}

            //5.2

            //try
            //{
            //    Console.WriteLine("Enter number : ");
            //    int a = Convert.ToInt32(Console.ReadLine());

            //    Console.WriteLine("Enter number : ");
            //    int b = Convert.ToInt32(Console.ReadLine());

            //    int ans = a + b;

            //    Console.WriteLine(
            //           $"Result = {ans}");
            //}
            //catch (FormatException)
            //{
            //    Console.WriteLine("Error: Invalid input format. Please enter valid integers.");
            //}
            //finally
            //{
            //    Console.WriteLine("Execution completed.");
            //}

            //5.3

            //BankAccount b1 = new BankAccount(1000, "111222333");
            //b1.Withdraw(5000);
            //b1.GetBalance();

            //5.4

            //Student s1 = new Student(101, "Yash", -1);
            //s1.Display();

            //5/5
            //try
            //{
            //    Manager m1 = new Manager("Yash", -10);
            //    m1.salary();
                
            //}
            //catch (InvalidSalaryException e)
            //{
            //    Console.WriteLine("Error: " + e.Message);
            //}

            //5.6













            }
    }
}
