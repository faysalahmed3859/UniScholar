using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace StamfordLearnHub.Models
{
    public class Department
    {
        public Guid Id { get; set; }
        [Required]
        public string Name { get; set; }
        public string Description { get; set; }
        public string DepartmentImagePath { get; set; }
        public string DepartmentStatus { get; set; }
        public ICollection<FacultyMember> FacultyMembers { get; set; }
        [NotMapped]
        public IFormFile ImageFile { get; set; }

    }
}
