using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection.PortableExecutable;
using System.Text;
using Microsoft.Data.SqlClient;

namespace StudentDB
{
    internal class Student
    {
		private string connectionString ="Data Source=POS;Initial Catalog=StudentDB;Integrated Security=True;TrustServerCertificate=True";

		public SqlConnection CreateConnection()
        {
            var connection = new SqlConnection(connectionString);
            connection.Open();
			Console.WriteLine("Connection opened successfully");
			return connection;
		}

        public void GetAllStudents()
        {
            using var connection = CreateConnection();
            string commandText = "SELECT StudentID, FullName, Age FROM Students;";
            using SqlCommand command = new SqlCommand(commandText, connection);
            using SqlDataReader reader = command.ExecuteReader();
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    int id = reader.GetInt32(0);
                    string fullName = reader.GetString(1);
                    int age = reader.GetInt32(2);
                    Console.WriteLine($"Id: {id}, fullName: {fullName}, age: {age}");
                }

            }
            else
                Console.WriteLine("Students not found");
		}

		public void CreateStudent(string fullName, int age)
		{
			using var connection = CreateConnection();
			string commandText = "INSERT INTO Students (FullName, Age) VALUES (@FullName, @Age);";
			using SqlCommand command = new SqlCommand(commandText, connection);
			command.Parameters.AddWithValue("@FullName", fullName);
			command.Parameters.AddWithValue("@Age", age);
			
			int rowAffected = command.ExecuteNonQuery();
			if (rowAffected > 0)
			{
				Console.WriteLine("Command runs successfully!");

			}

			else
				Console.WriteLine("Command runs failed..");
		}

		public void SearchStudentByName(string fullName)
        {
			using var connection = CreateConnection();
            string commandText = "SELECT StudentID, FullName, Age FROM Students WHERE FullName = @FullName;";
			using SqlCommand command = new SqlCommand(commandText, connection);
            command.Parameters.AddWithValue("@FullName", fullName);
			using SqlDataReader reader = command.ExecuteReader();
			if (reader.HasRows)
			{
				while (reader.Read())
				{
					int id = reader.GetInt32(0);
					string fullName1 = reader.GetString(1);
					int age = reader.GetInt32(2);
                    Console.WriteLine("Student found:");
					Console.WriteLine($"Id: {id}, fullName: {fullName}, age: {age}");
				}

			}
			else
				Console.WriteLine("Students with this name doesnt exist");

		}

		public void UpdateStudentAge(int id, int newAge)
		{
			using var connection = CreateConnection();
            string commandText = "UPDATE Students SET Age = @newAge WHERE StudentID = @Id;";
			using SqlCommand command = new SqlCommand(commandText, connection);
			command.Parameters.AddWithValue("@newAge", newAge);
			command.Parameters.AddWithValue("@Id", id);
            int rowAffected = command.ExecuteNonQuery();
            if (rowAffected > 0)
            {
				Console.WriteLine("Command runs successfully!");
				
			}
                
            else
                Console.WriteLine("Command runs failed..");

		}

		public void DeleteStudentById(int id)
		{
			using var connection = CreateConnection();
			string commandText = "DELETE FROM Students WHERE StudentID = @Id ";
			using SqlCommand command = new SqlCommand(commandText, connection);
			command.Parameters.AddWithValue("@Id", id);
			int rowAffected = command.ExecuteNonQuery();
			if (rowAffected > 0)
			{
				Console.WriteLine("Command runs successfully!");
			}

			else
				Console.WriteLine("Command runs failed..");

		}

		public void Pagination(int pageNo, int pageSize)
		{
			using var connection = CreateConnection();
			string commandText = "SELECT StudentID, FullName, Age FROM Students ORDER BY StudentID OFFSET @PageNo ROWS FETCH NEXT @PageSize ROWS ONLY;";
			using SqlCommand command = new SqlCommand(commandText, connection);
			command.Parameters.AddWithValue("@pageSize", pageSize);
			command.Parameters.AddWithValue("@PageNo", pageNo);
			using SqlDataReader reader = command.ExecuteReader();
			if (reader.HasRows)
			{
				while (reader.Read())
				{
					int id = reader.GetInt32(0);
					string fullName = reader.GetString(1);
					int age = reader.GetInt32(2);
					Console.WriteLine($"Id: {id}, fullName: {fullName}, age: {age}");
				}

			}
			

		}

	}



}
