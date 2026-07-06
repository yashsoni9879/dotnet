using System;
using System.Collections.Generic;
using System.Text;

namespace lab4
{
    abstract class billing
    {
        public abstract void CalculateBill();
    }

    class InPatientBilling : billing
    {
        public override void CalculateBill()
        {
            Console.WriteLine("Inpatient billing");
        }

    }

    class OutPatientBilling : billing
    {
        public override void CalculateBill()
        {
            Console.WriteLine("Outpatient billing");
        }

    }
}
