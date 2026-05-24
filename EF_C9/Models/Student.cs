using System;
using System.Collections.Generic;
using System.Text;

namespace EF_C9.Models
{
    public class Student
    {
        public int Id { get; set; }                 // Идентификатор студента
        public string FirstName { get; set; }       // Имя студента
        public string LastName { get; set; }        // Фамилия студента
        public DateTime BirthDate { get; set; }     // Дата рождения студента
    }

}
