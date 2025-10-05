using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blazor.Model
{
   
    public class Category
    {
        [Key]
        public string Id { get; set; }

        [Required]
        public string Type { get; set; }
    }
}
