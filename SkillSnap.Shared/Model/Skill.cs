using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace SkillSnap.Data.Model
{
    public class Skill
    {
        [Key]
        public int Id { get; set; }

        [Required] 
        public string Name { get; set; }

        public string Level { get; set; }

        [ForeignKey("PortfolioUserId")]
        public int PortfolioUserId { get; set; }

        public PortfolioUser PortfolioUser { get; set; }
    }
}
