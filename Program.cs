using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace lanDauVietCode
{

    class Program
    {
        static string path = "D:\\Csharp\\lanDauVietCode\\data.txt";
        
        static void Main(string[] args  )
        {
            Console.OutputEncoding = Encoding.UTF8;
            var students = Student.ReadStudentsFromFile();
            

            while (true)
            {
                Console.WriteLine("\n===== MENU =====");
                Console.WriteLine("1. Xem danh sách sinh viên");
                Console.WriteLine("2. Thêm sinh viên");
                Console.WriteLine("3. Xóa sinh viên");
                Console.WriteLine("4. Sửa sinh viên");
                Console.WriteLine("5. Thoát");
                Console.Write("Chọn: ");
                string choice = Console.ReadLine().Trim();

                switch (choice)
                {
                    case "1":
                        Student.ShowStudents(students);
                        break;
                    case "2":
                        Student.AddStudent(students);
                        Student.SaveStudentsToFile(students);
                        break;
                    case "3":
                        Student.RemoveStudent(students);
                        Student.SaveStudentsToFile(students);
                        break;
                    case "4":
                        Student.EditStudent(students);
                        Student.SaveStudentsToFile(students);
                        break;
                    case "5":
                        return; // thoát chương trình
                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ!");
                        break;
                }
            }
        }
    }
}