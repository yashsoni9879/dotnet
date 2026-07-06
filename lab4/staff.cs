using System;
using System.Collections.Generic;
using System.Text;

namespace lab4
{
    internal class staff
    {
        String name;
        double BasicPay;

        public staff(String name, double BasicPay)
        {
            this.name = name;
            this.BasicPay = BasicPay;
        }
        public virtual double CalculateSalary()
        {
            return BasicPay;
        }
        public virtual void Display()
        {
            Console.WriteLine("Name: " + name);
            Console.WriteLine("Basic Pay: " + BasicPay);
        }

    }
    class Doctor:staff
    {
        private double Allowance;
        public Doctor(string name, double BasicPay, double Allowance) : base(name, BasicPay)
        {
            this.Allowance = Allowance;
        }
        public override double CalculateSalary()
        {
            return base.CalculateSalary();
        }
        public override void Display()
        {
            base.Display();
            Console.WriteLine("Allowance: " + Allowance);
            Console.WriteLine("Total Salary: " + CalculateSalary());
        }
    }
}
