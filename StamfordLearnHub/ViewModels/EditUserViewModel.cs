using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace StamfordLearnHub.ViewModels
{
    public class EditUserViewModel
    {
        public EditUserViewModel()
        {
            Claims = new List<string>();
            Roles = new List<string>();
        }

        public string Id { get; set; }

        [Required]
        public string UserName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Display(Name = "Profile Image")]
        public IFormFile UserImage { get; set; }

        [Display(Name = "Cover Photo")]
        public IFormFile CoverPhoto { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string UserImagePath { get; set; }     // <-- REQUIRED
        public string CoverPhotoPath { get; set; }    // <-- REQUIRED (missing before)

        public List<string> Claims { get; set; }

        public IList<string> Roles { get; set; }
    }

}

