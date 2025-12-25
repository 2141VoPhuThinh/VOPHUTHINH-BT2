using System;
using System.Collections.Generic;
using System.Linq;

namespace StudentLinqDemo
{
	class Program
	{
		static void Main(string[] args)
		{
			var students = new List<Student>()
			{
				new Student(1, "An Nguyen", 16),
				new Student(2, "Binh Le", 14),
				new Student(3, "Anh Tran", 17),
				new Student(4, "Cuong Pham", 18),
				new Student(5, "Dat Vo", 19),
				new Student(6, "Alicia Hoang", 15),
			};

			int choice;

			do
			{
				Console.Clear();
				Console.WriteLine("===== MENU QUAN LY HOC SINH BANG LINQ =====");
				Console.WriteLine("1. In danh sach toan bo hoc sinh");
				Console.WriteLine("2. Tim hoc sinh co tuoi tu 15 den 18");
				Console.WriteLine("3. Tim hoc sinh co ten bat dau bang chu 'A'");
				Console.WriteLine("4. Tinh tong tuoi tat ca hoc sinh");
				Console.WriteLine("5. Tim hoc sinh co tuoi lon nhat");
				Console.WriteLine("6. Sap xep hoc sinh theo tuoi tang dan");
				Console.WriteLine("0. Thoat chuong trinh");
				Console.Write("Chon chuc nang: ");

				bool isNumber = int.TryParse(Console.ReadLine(), out choice);
				if (!isNumber)
				{
					choice = -1;
				}

				Console.WriteLine("\n================ KET QUA ================\n");

				switch (choice)
				{
					case 1:
						PrintList(students);
						break;

					case 2:
						PrintList(students.Where(s => s.Age >= 15 && s.Age <= 18));
						break;

					case 3:
						PrintList(students.Where(
							s => s.Name.StartsWith("A", StringComparison.OrdinalIgnoreCase)));
						break;

					case 4:
						Console.WriteLine($"Tong tuoi = {students.Sum(s => s.Age)}");
						break;

					case 5:
						int maxAge = students.Max(s => s.Age);
						Console.WriteLine($"Tuoi lon nhat = {maxAge}");
						PrintList(students.Where(s => s.Age == maxAge));
						break;

					case 6:
						PrintList(students.OrderBy(s => s.Age));
						break;

					case 0:
						Console.WriteLine("Thoat chuong trinh...");
						break;

					default:
						Console.WriteLine("Lua chon khong hop le. Vui long chon lai!");
						break;
				}

				if (choice != 0)
				{
					Console.WriteLine("\nNhan phim bat ky de quay lai menu...");
					Console.ReadKey();
				}

			} while (choice != 0);
		}

		// ===== HÀM PHẢI ĐẶT Ở ĐÂY =====
		static void PrintList(IEnumerable<Student> list)
		{
			if (!list.Any())
			{
				Console.WriteLine("(Khong co du lieu)");
				return;
			}

			foreach (var s in list)
			{
				Console.WriteLine(s);
			}
		}
	}
}
