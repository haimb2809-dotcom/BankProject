using System;

namespace BankProject
{
  
    public class Customer
    {
        private string id;
        private string name;
        private string phoneNumber;

        public Customer(string id, string name, string phoneNumber)
        {
            this.id = id;
            this.name = name;
            this.phoneNumber = phoneNumber;
        }

        public void PrintDetails()
        {
            Console.WriteLine("ID: " + id);
            Console.WriteLine("Name: " + name);
            Console.WriteLine("Phone: " + phoneNumber);
        }

        public string GetName()
        {
            return name;
        }
    }

   
    public class BankAccount
    {
        protected int accountNumber;
        protected double balance;
        protected Customer customerOwner;

        public BankAccount(int accountNumber, double balance, Customer customerOwner)
        {
            this.accountNumber = accountNumber;
            this.balance = balance;
            this.customerOwner = customerOwner;
        }

        public void Deposit(double amount)
        {
            if (amount > 0)
            {
                balance = balance + amount;
                Console.WriteLine("Money deposited");
            }
            else
            {
                Console.WriteLine("Invalid amount");
            }
        }

        public virtual void Withdraw(double amount)
        {
            if (amount <= balance)
            {
                balance = balance - amount;
                Console.WriteLine("Money withdrawn");
            }
            else
            {
                Console.WriteLine("Not enough money");
            }
        }

        public virtual void PrintBalance()
        {
            Console.WriteLine("Balance: " + balance);
        }

        public int GetAccountNumber()
        {
            return accountNumber;
        }

        public Customer GetCustomerOwner()
        {
            return customerOwner;
        }
    }

 
    public class CheckingAccount : BankAccount
    {
        private double overdraftLimit;

        public CheckingAccount(int accountNumber, double balance, Customer customerOwner, double overdraftLimit)
            : base(accountNumber, balance, customerOwner)
        {
            this.overdraftLimit = overdraftLimit;
        }

        public override void Withdraw(double amount)
        {
            if (amount <= balance + overdraftLimit)
            {
                balance = balance - amount;
                Console.WriteLine("Money withdrawn");
            }
            else
            {
                Console.WriteLine("Cannot withdraw, limit reached");
            }
        }

        public override void PrintBalance()
        {
            Console.WriteLine("Balance: " + balance);
            Console.WriteLine("Overdraft Limit: " + overdraftLimit);
        }
    }


    public class BankBranch
    {
        private int branchNumber;
        private string address;
        private CheckingAccount[] accounts;
        private int count;

        public BankBranch(int branchNumber, string address)
        {
            this.branchNumber = branchNumber;
            this.address = address;
            accounts = new CheckingAccount[20];
            count = 0;
        }

        public void AddAccount(CheckingAccount account)
        {
            if (count < 20)
            {
                accounts[count] = account;
                count++;
            }
            else
            {
                Console.WriteLine("Branch is full");
            }
        }

        public void PrintAccounts()
        {
            Console.WriteLine("Branch Number: " + branchNumber);
            Console.WriteLine("Address: " + address);

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine("-------------------");
                Console.WriteLine("Account Number: " + accounts[i].GetAccountNumber());
                Console.WriteLine("Owner Name: " + accounts[i].GetCustomerOwner().GetName());
                accounts[i].PrintBalance();
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Customer c1 = new Customer("123456789", "Haim", "0501111111");
            Customer c2 = new Customer("987654321", "Ofer", "0522222222");

            CheckingAccount a1 = new CheckingAccount(1001, 5000, c1, 1000);
            CheckingAccount a2 = new CheckingAccount(1002, 2000, c2, 500);

            BankBranch b1 = new BankBranch(1, "NATANYA");

            b1.AddAccount(a1);
            b1.AddAccount(a2);

            a1.Deposit(500);
            a1.Withdraw(6000);

            a2.Withdraw(2300);

            b1.PrintAccounts();
        }
    }
}
