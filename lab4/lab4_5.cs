using System;
using System.Collections.Generic;
using System.Text;

namespace lab4
{
    abstract class PatientRecord
    {
        public abstract void CompileReport();
    }

    class InpatientMedicalRecord : PatientRecord
    {
        public override void CompileReport()
        {
            Console.WriteLine("Compiling inpatient medical record...");
        }
    }

    class OutpatientMedicalRecord : PatientRecord
    {
        public override void CompileReport()
        {
            Console.WriteLine("Compiling outpatient medical record...");
        }
    }
}
