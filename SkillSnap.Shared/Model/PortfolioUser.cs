using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SkillSnap.Data.Model
{
    public class PortfolioUser
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public string Name { get; set; }

        public string Bio { get; set; }
        public string ImageUrl { get; set; }

        public List<Project> Projects { get; set; }
        public List<Skill> Skills { get; set; }
    }
}
