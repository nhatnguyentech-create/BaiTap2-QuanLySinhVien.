namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Student> students = new List<Student>()
            {
                new Student(1, "An", 15),
                new Student(2, "Binh", 16),
                new Student(3, "Anh", 18),
                new Student(4, "Cuong", 20),
                new Student(5, "Dung", 17),
                new Student(6, "Hoa", 14)
            };

            // a. In danh sách toàn bộ học sinh
            Console.WriteLine("a. Danh sach toan bo hoc sinh:");
            foreach (var s in students)
            {
                Console.WriteLine($"{s.Id} - {s.Name} - {s.Age}");
            }

            // b. Tìm học sinh có tuổi từ 15 đến 18
            Console.WriteLine("\nb. Hoc sinh co tuoi tu 15 den 18:");
            var ageStudents = students.Where(s => s.Age >= 15 && s.Age <= 18);

            foreach (var s in ageStudents)
            {
                Console.WriteLine($"{s.Name} - {s.Age}");
            }

            // c. Tìm học sinh có tên bắt đầu bằng chữ A
            Console.WriteLine("\nc. Hoc sinh co ten bat dau bang chu A:");
            var nameStudents = students.Where(s => s.Name.StartsWith("A"));

            foreach (var s in nameStudents)
            {
                Console.WriteLine($"{s.Name} - {s.Age}");
            }

            // d. Tính tổng tuổi tất cả học sinh
            int totalAge = students.Sum(s => s.Age);
            Console.WriteLine("\nd. Tong tuoi cua tat ca hoc sinh: " + totalAge);

            // e. Tìm học sinh có tuổi lớn nhất
            int maxAge = students.Max(s => s.Age);
            var oldestStudents = students.Where(s => s.Age == maxAge);

            Console.WriteLine("\ne. Hoc sinh co tuoi lon nhat:");
            foreach (var s in oldestStudents)
            {
                Console.WriteLine($"{s.Name} - {s.Age}");
            }

            // f. Sắp xếp học sinh theo tuổi tăng dần
            Console.WriteLine("\nf. Danh sach hoc sinh sau khi sap xep tuoi tang dan:");
            var sortedStudents = students.OrderBy(s => s.Age);

            foreach (var s in sortedStudents)
            {
                Console.WriteLine($"{s.Id} - {s.Name} - {s.Age}");
            }

            Console.ReadKey();
        }
    }
}
