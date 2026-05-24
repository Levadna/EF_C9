using Dapper;
using EF_C9.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace EF_C9
{
    // Определение класса Service
    public class Service
    {
        private readonly string _connectionString;  // Поле для хранения строки подключения

        // Конструктор класса Service
        public Service(string connectionString)
        {
            _connectionString = connectionString;   // Инициализация строки подключения
        }

        // Метод для добавления студента
        public void AddStudent(Student student)
        {
            using (var connection = new SqlConnection(_connectionString)) // Открытие соединения
            {
                var sql = "INSERT INTO Students (FirstName, LastName, BirthDate) VALUES (@FirstName, @LastName, @BirthDate)";
                connection.Execute(sql, student);   // Выполнение SQL запроса с использованием Dapper
            }
        }

        // Метод для добавления курса
        public void AddCourse(Course course)
        {
            using (var connection = new SqlConnection(_connectionString)) // Открытие соединения
            {
                var sql = "INSERT INTO Courses (CourseName, Description) VALUES (@CourseName, @Description)";
                connection.Execute(sql, course);   // Выполнение SQL запроса с использованием Dapper
            }
        }

        // Метод для зачисления студента на курс
        public void EnrollStudentInCourse(int studentId, int courseId)
        {
            using (var connection = new SqlConnection(_connectionString)) // Открытие соединения
            {
                var sql = "INSERT INTO StudentCourses (StudentId, CourseId) VALUES (@StudentId, @CourseId)";
                connection.Execute(sql, new { StudentId = studentId, CourseId = courseId }); // Выполнение SQL запроса с параметрами
            }
        }

        // Метод для получения студента по Id
        public Student GetStudent(int id)
        {
            using (var connection = new SqlConnection(_connectionString)) // Открытие соединения
            {
                var sql = "SELECT * FROM Students WHERE Id = @Id";
                return connection.QueryFirstOrDefault<Student>(sql, new { Id = id }); // Выполнение SQL запроса и возврат результата
            }
        }

        // Метод для получения курса по Id
        public Course GetCourse(int id)
        {
            using (var connection = new SqlConnection(_connectionString)) // Открытие соединения
            {
                var sql = "SELECT * FROM Courses WHERE Id = @Id";
                return connection.QueryFirstOrDefault<Course>(sql, new { Id = id }); // Выполнение SQL запроса и возврат результата
            }
        }

        // Метод для получения всех студентов
        public IEnumerable<Student> GetAllStudents()
        {
            using (var connection = new SqlConnection(_connectionString)) // Открытие соединения
            {
                var sql = "SELECT * FROM Students";
                return connection.Query<Student>(sql).ToList(); // Выполнение SQL запроса и возврат списка студентов
            }
        }

        // Метод для получения всех курсов
        public IEnumerable<Course> GetAllCourses()
        {
            using (var connection = new SqlConnection(_connectionString)) // Открытие соединения
            {
                var sql = "SELECT * FROM Courses";
                return connection.Query<Course>(sql).ToList(); // Выполнение SQL запроса и возврат списка курсов
            }
        }

        // Метод для получения курсов студента по его Id
        public IEnumerable<Course> GetCoursesByStudent(int studentId)
        {
            using (var connection = new SqlConnection(_connectionString)) // Открытие соединения
            {
                var sql = @"SELECT c.* 
                        FROM Courses c
                        JOIN StudentCourses sc ON c.Id = sc.CourseId
                        WHERE sc.StudentId = @StudentId";
                return connection.Query<Course>(sql, new { StudentId = studentId }).ToList(); // Выполнение SQL запроса и возврат списка курсов
            }
        }

        // Метод для обновления информации о студенте
        public void UpdateStudent(Student student)
        {
            using (var connection = new SqlConnection(_connectionString)) // Открытие соединения
            {
                var sql = "UPDATE Students SET FirstName = @FirstName, LastName = @LastName, BirthDate = @BirthDate WHERE Id = @Id";
                connection.Execute(sql, student); // Выполнение SQL запроса для обновления данных студента
            }
        }

        // Метод для обновления информации о курсе
        public void UpdateCourse(Course course)
        {
            using (var connection = new SqlConnection(_connectionString)) // Открытие соединения
            {
                var sql = "UPDATE Courses SET CourseName = @CourseName, Description = @Description WHERE Id = @Id";
                connection.Execute(sql, course); // Выполнение SQL запроса для обновления данных курса
            }
        }

        // Метод для удаления студента по его Id
        public void DeleteStudent(int id)
        {
            using (var connection = new SqlConnection(_connectionString)) // Открытие соединения
            {
                var sql = "DELETE FROM Students WHERE Id = @Id";
                connection.Execute(sql, new { Id = id }); // Выполнение SQL запроса для удаления студента
            }
        }

        // Метод для удаления курса по его Id
        public void DeleteCourse(int id)
        {
            using (var connection = new SqlConnection(_connectionString)) // Открытие соединения
            {
                var sql = "DELETE FROM Courses WHERE Id = @Id";
                connection.Execute(sql, new { Id = id }); // Выполнение SQL запроса для удаления курса
            }
        }
    }

}
