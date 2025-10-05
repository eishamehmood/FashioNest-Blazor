using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Blazor.Model
{
    // This class resolves many-to-many cardinality between Orders and Products
    public class OrderDescription
    {
        public int orderId { get; set; } // Use PascalCase for properties

        public int Id { get; set; } 

        // These are the properties of the Product class
        [Column("Id")]
        public string productId { get; set; }

       
    }
}
