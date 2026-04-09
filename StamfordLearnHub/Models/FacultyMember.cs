using System.ComponentModel.DataAnnotations;
using System;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations.Schema;

namespace StamfordLearnHub.Models
{
    public class FacultyMember
    {
        public Guid Id { get; set; }

        [Required]
        public string FullName { get; set; }

        public string Designation { get; set; }

        public string Email { get; set; }

        public string PhoneNumber { get; set; }

        public string ProfileImagePath { get; set; }

        public string Education { get; set; }

        public string ResearchInterest { get; set; }

        public string WorkExperience { get; set; }

        public string Publications { get; set; }
        public string Description { get; set; }
        public string FacultyMemberStatus { get; set; }

        /* Foreign Key */
        public Guid DepartmentId { get; set; }
        public Department Department { get; set; }
        [NotMapped]
        public IFormFile ImageFile { get; set; }

    }
}
