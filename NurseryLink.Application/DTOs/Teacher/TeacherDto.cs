using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NurseryLink.Application.DTOs.Teacher
{
    public class TeacherDto
    {
        public int TeacherId { get; set; }
        public int AccountId { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public bool IsActive { get; set; }

    }
}
