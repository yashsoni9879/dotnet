namespace lab4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //4.1
            //Console.Write("Enter Doctor Name: ");
            //string name = Console.ReadLine();

            //Console.Write("Enter Basic Pay: ");
            //double basicPay = Convert.ToDouble(Console.ReadLine());

            //Console.Write("Enter Doctor Allowance: ");
            //double allowance = Convert.ToDouble(Console.ReadLine());

            //Doctor d = new Doctor(name, basicPay, allowance);

            //Console.WriteLine("\n--- Doctor Details ---");
            //d.Display();

            //4.2

            //InPatientBilling ip = new InPatientBilling();
            //OutPatientBilling op = new OutPatientBilling();

            //ip.CalculateBill();
            //op.CalculateBill();

            //4.3

            //INotificationService i1 = new EmailNotification();
            //INotificationService i2 = new SMSNotification();


            //i1.Notification("This is an email notification.");
            //i2.Notification("This is an SMS notification.");

            //4.4

            //DiagnosticScanner d1 = new DiagnosticScanner();
            //d1.CalculateTotalCost();

            //4/5

            //PatientRecord p1 = new InpatientMedicalRecord();
            //PatientRecord p2 = new OutpatientMedicalRecord();

            //p1.CompileReport();
            //p2.CompileReport();

            // 4.6

            IInventoryManager i1 = new GroceryStock();
            IInventoryManager i2 = new ElectronicStock();

            i1.details();
            i2.details();





        }
    }
}
