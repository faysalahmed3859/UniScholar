using StamfordLearnHub.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StamfordLearnHub.ViewModels
{
    public class UserProfileViewModel
    {
        public ApplicationUser User { get; set; }
        public EditUserViewModel EditUser { get; set; }
        public List<MakePost> Posts { get; set; }
        public List<AcademicResource> AcademicResources { get; set; }
    }
}

