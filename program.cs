
using System;

namespace StudentAdmissionManagement
{
    // Class
    class Student
    {
        // Private data members
        private int studentId;
        private string name;
        private string course;
        private double fee;

        // Constructor
        public Student(int id, string studentName,
                       string studentCourse, double admissionFee)
        {
            studentId = id;
            name = studentName;
            course = studentCourse;
            fee = admissionFee;
        }

        // Public method to display student details
        public void DisplayDetails()
        {
            Console.WriteLine("\n--- Student Admission Details ---");
            Console.WriteLine("Student ID: " + studentId);
            Console.WriteLine("Student Name: " + name);
            Console.WriteLine("Course: " + course);
            Console.WriteLine("Admission Fee: Rs. " + fee);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Creating objects
            Student s1 = new Student(
                101, "Rahul", "Computer Science", 25000);

            Student s2 = new Student(
                102, "Priya", "Information Technology", 30000);

            // Calling methods using objects
            s1.DisplayDetails();
            s2.DisplayDetails();

            Console.ReadLine();
        }
    }
}
