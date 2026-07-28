using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NurseryLink.Application.DTOs.Classes
{
    public class ClassRequestDto
    {
        public string ClassName { get; set; } = string.Empty;
        public int TeacherId { get; set; }
    }
}
