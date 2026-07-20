using System;

namespace StudentAdmissionManagement
{
    // Student Class
    class Student
    {
        // Private Data Members (Encapsulation)
        private int studentId;
        private string studentName;
        private string course;
        private double fees;

        // Constructor
        public Student(int id, string name, string courseName, double fee)
        {
            studentId = id;
            studentName = name;
            course = courseName;
            fees = fee;
        }

        // Public Method
        public void DisplayDetails()
        {
            Console.WriteLine("\n----- Student Admission Details -----");
            Console.WriteLine("Student ID   : " + studentId);
            Console.WriteLine("Student Name : " + studentName);
            Console.WriteLine("Course       : " + course);
            Console.WriteLine("Fees         : ₹" + fees);
        }
    }

    // Main Class
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===== Student Admission Management =====");

            Console.Write("Enter Student ID: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Console. Write ("Enter Student Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Course: ");
            string course = Console.ReadLine();

            Console.Write("Enter Fees: ");
            double fee = Convert.ToDouble(Console.ReadLine());

            // Creating Object
            Student student = new Student(id, name, course, fee);

            // Calling Method
            student.DisplayDetails();

            Console.WriteLine("\nAdmission Successful!");
            Console.ReadKey();
        }
    }
}
