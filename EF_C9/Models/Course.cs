using System;
using System.Collections.Generic;
using System.Text;

namespace EF_C9.Models
{
    public class Course
    {
        public int Id { get; set; }                 // Идентификатор курса
        public string CourseName { get; set; }      // Название курса
        public string Description { get; set; }     // Описание курса
    }

}
