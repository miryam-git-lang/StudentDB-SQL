using System.Diagnostics;
using System.Reflection.Metadata;
using StudentDB;

var Student = new Student();

Student.CreateConnection();

Console.WriteLine("MENU:");
Console.WriteLine("1 — Create new student");
Console.WriteLine("2 - Delete student by id");
Console.WriteLine("3 - Search student by name");
Console.WriteLine("4 - Update student age");
Console.WriteLine("5 - Get all students");
Console.WriteLine("6 - Pagination");

int number = int.Parse(Console.ReadLine());
while (number != 7)
{
	if (number == 1)
	{
		Console.WriteLine("Enter Students name");
		string name2 = Console.ReadLine();
		Console.WriteLine("Enter Students age");
		int age = int.Parse(Console.ReadLine());
		Student.CreateStudent(name2, age);

	}
	else if (number == 2)
	{
		Console.WriteLine("Enter Students id");
		int id2 = int.Parse(Console.ReadLine());
		Student.DeleteStudentById(id2);
	}
	else if (number == 3)
	{
		Console.WriteLine("Enter Students name");
		string name = Console.ReadLine();
		Student.SearchStudentByName(name);

	}
	else if (number == 4)
	{
		Console.WriteLine("Enter Students id");
		int id1 = int.Parse(Console.ReadLine());
		Console.WriteLine("Enter Students new age");
		int newAge = int.Parse(Console.ReadLine());
		Student.UpdateStudentAge(id1, newAge);
	}
	else if (number == 5)
	{
		Student.GetAllStudents();
	}

	else if (number == 6)
	{

		Console.WriteLine("Enter page No");
		int pageNo = int.Parse(Console.ReadLine());
		Console.WriteLine("Enter page size");
		int pageSize = int.Parse(Console.ReadLine());
		Student.Pagination(pageNo, pageSize);

	}
	else if (number == 7)
		break;
	else
	{
		Console.WriteLine("Wrong choice");

	}
	Console.WriteLine("Choose:");
	number = int.Parse(Console.ReadLine());
}










