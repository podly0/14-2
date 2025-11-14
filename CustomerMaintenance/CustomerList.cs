namespace CustomerMaintenance
{
    public class CustomerList : List<Customer>
    {
        public List<Customer> customers;

        public CustomerList() :base()
        {
            customers = new List<Customer>();
        }

        public delegate void ChangeHandler(CustomerList customers);
        public event ChangeHandler Changed = null!;

        public new Customer this[int i]
        {
            get => base[i];
            set
            {
                base[i] = value;
                if (Changed != null)
                    Changed(this);
            }
        }

        public void Fill()
        {
            var list = CustomerDB.GetCustomers();
            base.Clear();
            if (list != null) 
            { 
                base.AddRange(list);
                Changed?.Invoke(this);
            }
        }

        public void Save() => CustomerDB.SaveCustomers(this);

        public new void Add(Customer customer)
        {
            base.Add(customer);
            if (Changed != null)
                Changed(this);
        }

        public new void Remove(Customer customer) 
        { 
            base.Remove(customer);
            if (Changed != null)
                Changed(this);
        }

        public static CustomerList operator + (CustomerList list, Customer c)
        {
            list.Add(c);
            return list;
        }

        public static CustomerList operator - (CustomerList list, Customer c)
        {
            list.Remove(c);
            return list;
        }

    }
}
