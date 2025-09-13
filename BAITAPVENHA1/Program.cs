using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAITAPVENHA1
{
   
    internal class Program
    {
        public class Student
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public int Age { get; set; }
        }
        public static void Menu()
        {
            Console.WriteLine("1. In cac hoc sinh co tuoi tu 15 den 18");
            Console.WriteLine("2. In cac hoc sih co ten bat dau bang chu A");
            Console.WriteLine("3. In ong so tuoi cua tat ca hoc sinh trong danh sach");
            Console.WriteLine("4. In hoc sinh co tuoi lon nhat");
            Console.WriteLine("5. Sap xep danh sach hoc sinh theo tuoi tang dan");
            Console.WriteLine("6. In danh sach hoc sinh");
            Console.WriteLine("0. Thoat");
        }
        // Nhap 1 hoc sinh
        public static Student Nhap1HS()
        {
            Student student = new Student();
            Console.Write("Nhap Id: ");
            student.Id = int.Parse(Console.ReadLine());
            Console.Write("Nhap Ten: ");
            student.Name = Console.ReadLine();
            Console.Write("Nhap Tuoi: ");
            student.Age = int.Parse(Console.ReadLine());
            return student;
        }
        // Nhap danh sach hoc sinh
        public static void In1HS(Student student)
        {
            Console.WriteLine(student.Id + "---" + student.Name + "---" + student.Age);
        }
        // In danh sach hoc sinh
        public static void InHS15den18(List<Student> students)
        {
            students.Where(s => s.Age >= 15 && s.Age <= 18).ToList().ForEach(s => In1HS(s));
        }
        // In cac hoc sinh co ten bat dau bang chu A
        public static void InHSTenBatDauBangA(List<Student> students)
        {
            students.Where(s => s.Name.StartsWith("A")).ToList().ForEach(s => In1HS(s));
        }
        // In tong so tuoi cua tat ca hoc sinh trong danh sach
        public static void InTongSoTuoi(List<Student> students)
        {
            Console.WriteLine("Tong so tuoi cua tat ca hoc sinh la: " + students.Sum(s => s.Age));
        }
        // In hoc sinh co tuoi lon nhat
        public static void InHSLonNhat(List<Student> students)
        {
            int maxAge = students.Max(studient => studient.Age);
            students.Where(s => s.Age == maxAge).ToList().ForEach(s => In1HS(s));
        }
        // Sap xep danh sach hoc sinh theo tuoi tang dan
        public static void SapXepTheoTuoi(List<Student> students)
        {
            students.OrderBy(s => s.Age).ToList().ForEach(s => In1HS(s));
        }
        static void Main(string[] args)
        {
            List<Student> students = new List<Student>();
            while (true)
            {
                students.Add(Nhap1HS());
                Console.WriteLine("ban co muon nhap tiep khong (1(co)/(any)(khong)");
                var input = Console.ReadLine();
                if (input != "1") break;

            }
            Console.WriteLine("Danh sach hoc sinh vua nhap la: ");
            students.ForEach(i => In1HS(i));
            Menu();
            do
            {
                Console.WriteLine("Moi ban chon hanh dong muon thuc hien");
                var choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        InHS15den18(students);
                        break;
                    case "2":
                        InHSTenBatDauBangA(students);
                        break;
                    case "3":
                        InTongSoTuoi(students);
                        break;
                    case "4":
                        InHSLonNhat(students);
                        break;
                    case "5":
                        SapXepTheoTuoi(students);
                        break;
                    case "6":
                        Console.WriteLine("Danh sach hoc sinh la: ");
                        students.ForEach(i => In1HS(i));
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Lua chon khong hop le, vui long chon lai");
                        break;
                }
                Menu();
            } while (true);

        }
    }
}
