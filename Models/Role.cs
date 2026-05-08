using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace ELearning.Models
{
    public class Role
    {
        [Key]
        public int RoleId { get; set; }

        [Required]
        [StringLength(50)]
        public string RoleName { get; set; }

        [StringLength(255)]
        public string Description { get; set; }

        public virtual ICollection<User> Users { get; set; } = new List<User>();
    }
}
