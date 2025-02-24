using Database_Layer.Enums;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Database_Layer.Models
{
    public class ApplicationUser : IdentityUser
    {
        //Props die niet standaard in de IdentityUser inbegrepen waren
        public string Address { get; set; } 
        public string Name { get; set; }
        public virtual CustomerCardType CustomerCard { get; set; } = CustomerCardType.Geen; // Standaard heeft een klant geen kaart
    }
}
