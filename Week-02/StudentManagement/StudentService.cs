using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace StudentManagement
{
    public class StudentService 
    {
        private List<Student> students = new List<Student>();

        public void AddStudent(string name, int id, double grade)
        {

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Error, student name cannot be empty.");
                return;
            }

            if (grade < 0 || grade > 100)
            {
                Console.WriteLine("Error, grade must be between 0 and 100.");
                return;
            }

            var CheackStudent = students.FirstOrDefault(s => s.Id == id);
            if (CheackStudent != null)
            {
                Console.WriteLine("Error, the student already exists.");
                return;
            }

            Student newstudent = new Student(name, id, grade);
            students.Add(newstudent);
            Console.WriteLine("The student has been added successfully!");

        }

        public void EditStudent (int id, double newgrade)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                Console.WriteLine(" The Student Not Found");
                return;
            }
            else if (newgrade < 0 || newgrade > 100)
            {
                Console.WriteLine("Error, grade must be between 0 and 100.");
                return;
            }
            else 
            {
                student.Grade = newgrade;
                Console.WriteLine("Done The Edit");
            }
        }

        public void RemoveStudent (int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            if (student != null)
            {
                students.Remove(student);
                Console.WriteLine($"Done The Remove of Student Number {id} .");
            }
            else { Console.WriteLine("Not Found The Student ."); }
        }
        public void AllStudents()
        {
            if (students.Count == 0)
            {
                Console.WriteLine("Not Found Any Student , The List is Empty");
                return;
            }
            Console.WriteLine("\n----List of Students----");
            foreach (var student in students)
            {
                student.Details();
            }
        }
        public void SearchStudent(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            if (student != null)
            {
                Console.WriteLine("The Student is Founded !");
                student.Details();
            }
            else { Console.WriteLine($"Sorry, no student with this number : {id} was found."); }

        }

    }
}
