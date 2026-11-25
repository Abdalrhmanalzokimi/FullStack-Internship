using System;
using System.Collections.Generic;
using System.Text;

namespace StudentManagement
{
    public class Program
    {
        static void Main(string[] args)
        {
            StudentService service = new StudentService();
            while (true) 
            {
                Console.WriteLine("\n--- Student Mangement System ---");
                Console.WriteLine("1. Adding a new student ");
                Console.WriteLine("2. View all students ");
                Console.WriteLine("3. Searching for a student by number ID ");
                Console.WriteLine("4. Edit Student Grade by Number ID ");
                Console.WriteLine("5. Remove The Student From the List ");
                Console.WriteLine("6. Exit");

                int choice;
                while (true) 
                {

                    Console.Write("Select the transaction number : ");
                    if (int.TryParse(Console.ReadLine(), out choice))
                        break;
                    Console.WriteLine("Invalid number. Please enter a number.");

                }

                switch (choice) 
                {
                    case 1:

                        string name;
                        while (true)
                        {
                            Console.Write("Enter student name: ");
                            name = Console.ReadLine();
                            if (!string.IsNullOrWhiteSpace(name))
                                break;
                            Console.WriteLine("Invalid name. Student name cannot be empty.");
                        }

                        int id = ReadInt();
                        
                        double grade;
                        while (true)
                        {
                            Console.Write("Enter student grade: ");
                            if (double.TryParse(Console.ReadLine(), out  grade) && grade >= 0 && grade <= 100)
                                break;
                            
                            Console.WriteLine("Invalid grade. Please enter a number between 0 and 100.");
                        }

                        service.AddStudent(name, id, grade);
                        break;

                    case 2:

                        service.AllStudents();
                        break;

                    case 3:
                    
                        int searchId = ReadInt();
                        service.SearchStudent(searchId);
                        break;

                    case 4:
                    
                        id = ReadInt();

                        double Newgrade;
                        while (true)
                        {
                            Console.Write("Enter student grade: ");
                            if (double.TryParse(Console.ReadLine(), out Newgrade) && Newgrade >= 0 && Newgrade <= 100)
                                break;
                            Console.WriteLine("Invalid grade. Please enter a number between 0 and 100.");
                        }
                        service.EditStudent(id, Newgrade);
                        break;

                    case 5:

                        id= ReadInt();
                        service.RemoveStudent(id);
                        break;

                    case 6:

                        Console.WriteLine("Exiting program...");
                        return;

                    default:
                        Console.WriteLine("Invalid choice. Please select a number from 1 to 6.");
                        break;

                }
            }
        }
        static int ReadInt()
        {
            int value;
            while (true)
            {
                Console.Write("Enter student ID : ");
                if (int.TryParse(Console.ReadLine(), out value))
                    break;

                Console.WriteLine("Invalid number. Please enter a number.");
            }
            return value;
        }
    }
}
