using Microsoft.AspNetCore.Http;
using StamfordLearnHub.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System;
using Microsoft.AspNetCore.Mvc;

namespace StamfordLearnHub.ViewModels
{
    public class FacultyMemberVm
    {
        public Guid Id { get; set; }

        [Required]
        [RegularExpression(@"^[A-Za-z\s]+$", ErrorMessage = "Please enter a valid name.")]
        public string FullName { get; set; }
        [RegularExpression(@"^[A-Za-z\s]+$", ErrorMessage = "Please enter a valid Designation")]
        public string Designation { get; set; }
        [Required(ErrorMessage = "Please Enter  Email")]
        [EmailAddress]
        [Remote(action: "IsEmailInUse", controller: "Faculty")]
        public string Email { get; set; }
        [RegularExpression(@"^(?:\+88|88)?01[3-9]\d{8}$", ErrorMessage = "Please Enter valid BD Phone Number")]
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
    
        [NotMapped]
        public IFormFile ImageFile { get; set; }
    }
}
