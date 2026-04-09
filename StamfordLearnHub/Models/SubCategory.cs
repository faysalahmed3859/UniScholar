using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System;

namespace StamfordLearnHub.Models
{
    public class SubCategory
    {
        public Guid Id { get; set; }

        [Required]
        public string Name { get; set; }

        public string SubCategoryStatus { get; set; }

        /* FK → Category */
        public Guid CategoryId { get; set; }
        public Category Category { get; set; }

        /* Navigation (optional but professional) */
        public ICollection<AcademicResource> AcademicResources { get; set; }
    }
}
