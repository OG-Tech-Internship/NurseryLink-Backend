using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NurseryLink.Application.DTOs.Student
{
    public class CreateStudentDto
    {
        public string FullName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string StudentCode { get; set; } = string.Empty;
        public int ClassId { get; set; }
    }
}
