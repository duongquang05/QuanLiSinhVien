using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace lanDauVietCode
{
    public class Student
    {
        
        public const string DataFile = "D:\\Csharp\\lanDauVietCode\\data.txt";

        public string Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }

        
        public static List<Student> ReadStudentsFromFile()
        {
            string path = DataFile;
            var list = new List<Student>();
            if (!File.Exists(path)) return list;

            string[] lines = File.ReadAllLines(path);
            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] parts = line.Split(',');
                if (parts.Length == 3 && int.TryParse(parts[2].Trim(), out int age))
                {
                    list.Add(new Student
                    {
                        Id = parts[0].Trim(),
                        Name = parts[1].Trim(),
                        Age = age
                    });
                }
            }
            return list;
        }

        
        public static void SaveStudentsToFile(List<Student> students)
        {
            string path = DataFile;
            var lines = students.Select(s => $"{s.Id},{s.Name},{s.Age}");
            File.WriteAllLines(path, lines);
        }

        
        public static void ShowStudents(List<Student> students)
        {
            Console.WriteLine("\n----- Danh sách sinh viên -----");
            if (students.Count == 0)
            {
                Console.WriteLine("(Rỗng)");
                return;
            }
            foreach (var sv in students)
            {
                Console.WriteLine($"ID: {sv.Id}, Họ tên: {sv.Name}, Tuổi: {sv.Age}");
            }
        }

        
        public static void AddStudent(List<Student> students)
        {
            Console.Write("Nhập ID: ");
            string id = Console.ReadLine().Trim();

            Console.Write("Nhập họ tên: ");
            string name = Console.ReadLine().Trim();

            int age;
            while (true)
            {
                Console.Write("Nhập tuổi: ");
                string input = Console.ReadLine().Trim();
                if (int.TryParse(input, out age) && age >= 0)
                    break;
                Console.WriteLine("Tuổi không hợp lệ. Vui lòng nhập số nguyên không âm.");
            }

            students.Add(new Student { Id = id, Name = name, Age = age });
            Console.WriteLine(" Đã thêm sinh viên!");
        }

        // Xóa sinh viên theo ID
        public static void RemoveStudent(List<Student> students)
        {
            Console.Write("Nhập ID sinh viên cần xóa: ");
            string id = Console.ReadLine().Trim();

            var sv = students.FirstOrDefault(s => s.Id == id);
            if (sv != null)
            {
                students.Remove(sv);
                Console.WriteLine(" Đã xóa sinh viên!");
            }
            else
            {
                Console.WriteLine(" Không tìm thấy sinh viên có ID này!");
            }
        }

        
        public static void EditStudent(List<Student> students)
        {
            Console.Write("Nhập ID sinh viên cần sửa: ");
            string id = Console.ReadLine().Trim();
            var sv = students.FirstOrDefault(s => s.Id == id);
            if (sv == null)
            {
                Console.WriteLine(" Không tìm thấy sinh viên có ID này!");
                return;
            }

            Console.Write($"Tên hiện tại ({sv.Name}) - Nhập tên mới (enter để giữ nguyên): ");
            string newName = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newName)) sv.Name = newName.Trim();

            Console.Write($"Tuổi hiện tại ({sv.Age}) - Nhập tuổi mới (enter để giữ nguyên): ");
            string newAgeStr = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newAgeStr) && int.TryParse(newAgeStr.Trim(), out int newAge) && newAge >= 0)
            {
                sv.Age = newAge;
            }

            Console.WriteLine(" Đã cập nhật sinh viên!");
        }
    }
 }