using System;
using System.Collections.Generic;
using System.Text;

namespace StudentManagement
{
    public class Student 
    {
        public string Name { get; set; }
        public int Id { get; set; }
        public double Grade { get; set; }

        public Student (string name, int id, double grade)
        {
            Name = name;
            Id = id;
            Grade = grade;
        }

        public void Details()
        {
            Console.WriteLine($"Name : {Name} . | ID : {Id} . | Grade : {Grade} .");
        }
    }
}
