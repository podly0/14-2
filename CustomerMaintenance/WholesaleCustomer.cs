using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerMaintenance
{
    public class WholesaleCustomer : Customer
    {

        public WholesaleCustomer() : base()
        {
            FirstName = "New";
            LastName = "Customer";
            Email = "";
            Company = "";
        }

        public WholesaleCustomer (string firstName, string lastName, string email, string company) : base(firstName, lastName, email)
        {
            Company = company;
        }

        public string Company { get; set; } = "";
        public override string GetDisplayText() =>
            $"{base.GetDisplayText()}, ({Company})";
    }
}
