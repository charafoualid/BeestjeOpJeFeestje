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
    }
}
