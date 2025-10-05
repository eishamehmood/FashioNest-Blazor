using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blazor.Model
{
    public class Order
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string Country { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Address { get; set; }

        public string City { get; set; }

        public string Zip { get; set; }

        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Payment Method is required.")]
        public string PaymentMethod { get; set; } // Options: CreditCard, DebitCard, CashOnDelivery

        // Card Details (will only be used for CreditCard or DebitCard)
        public string CardName { get; set; }

        public string CardNumber { get; set; }
        public DateTime CreatedDate { get; set; }  
        
        public decimal bill { get; set; }

        public string userId { get; set; }
       

    }
}
