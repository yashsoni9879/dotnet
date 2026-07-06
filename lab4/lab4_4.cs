using System;
using System.Collections.Generic;
using System.Text;

namespace lab4
{
    class MedicalEquipment
    {
        public int service_fees=10000;
    }
    class DiagnosticScanner : MedicalEquipment
    {
        int allowness = 5000;
        public void CalculateTotalCost()
        {
            Console.WriteLine("Total cost of Diagnostic Scanner: " + (service_fees + allowness));
        }
    }
}
