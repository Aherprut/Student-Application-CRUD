using StudentApplication_ADO_.NET_.DAL;
using StudentApplication_ADO_.NET_.Model;
using System;
using System.Data;
using System.Data.SqlClient;
namespace StudentApplication_ADO_.NET_
{
    public class Program
    {
        static async Task Main(string[] args)
        {

            IStudentRepository stdRepo = new StudentRepository();
            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("--------------  Student CRUD Operations  -------------");
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. Update Student");
                Console.WriteLine("3. Delete Student");
                Console.WriteLine("4. View Student");
                Console.WriteLine("5.Exit");

                Console.Write("Enter your choice: ");
                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.WriteLine("Enter Student Name");
                        string name = Console.ReadLine();

                        Console.WriteLine("Enter Student Marks");
                        int marks = Convert.ToInt32(Console.ReadLine());

                        Student std = new Student
                        {
                            Name = name,
                            Marks = marks
                        };
                        bool isAdded = await stdRepo.AddStudentAsync(std);
                        Console.WriteLine(isAdded ? "Student Added Successfully!" : "Failed to Add Student");
                        break;

                    case 2:
                        Console.WriteLine("Enter Student Name");
                        string upname = Console.ReadLine();

                        Console.WriteLine("Enter Student Marks");
                        int upmarks = Convert.ToInt32(Console.ReadLine());

                        Console.WriteLine("Enter Student Id to Update");
                        int upid = Convert.ToInt32(Console.ReadLine());

                        Student upstd = new Student
                        {
                            Id = upid,
                            Name = upname,
                            Marks = upmarks
                        };

                        bool isUpdated = await stdRepo.UpdateStudentAsync(upstd);
                        Console.WriteLine(isUpdated ? "Student Updated Successfully!" : "Failed to Update Student");
                        break;
                    case 3:
                        Console.WriteLine("Enter Student Id to Delete");
                        int delId = Convert.ToInt32(Console.ReadLine());

                        Student delstd = new Student
                        {
                            Id = delId
                        };

                        bool isDeleted = await stdRepo.DeleteStudentAsync(delId);
                        Console.WriteLine(isDeleted ? "Student Deleted Successfully!" : "Failed to Delete Student");
                        break;

                    case 4:
                        Console.WriteLine("Enter Student Id ");
                        int GetAllId = Convert.ToInt32(Console.ReadLine());

                        var students = await stdRepo.GetAllStudentAsync(GetAllId);
                        foreach (var student in students)
                        {
                            Console.WriteLine(student);
                        }
                        break;

                        case 5:
                            Console.WriteLine("Exit Successful");
                            exit = true;
                            break;

                    default:
                        Console.WriteLine("Invalid Choice!");
                        break;
                }

            }
        }
    }
}