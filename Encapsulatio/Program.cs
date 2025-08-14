using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Encapsulatio
{
    /*
     * Wrapping states and behaviour into a single unit is called as encapsulation.
     * binding varibales and methods is called as encapsulation.
     * Encapsulation is one of the core principles of oop 
     * it means hiding the internal state of an object and exposing only whats necessary 
     * throught controller access typically via properties or methods.
     * Why use encapsulation?
     * prevents unintended interference with internal data.
     * makes code more maintainable and secure 
     * allows validation and logic during data access.
     * 
     */
    class Bankaccount
    {
        private decimal balance;//encapsulated field

        public Bankaccount(decimal initialBalance)
        {
            balance = initialBalance;
        }
        public void Deposit(decimal amount)
        {
            if (amount > 0)
            {
                balance += amount;
            }

        }
        public void Withdraw(decimal amount)
        {
            if (amount <= balance)
            {
                balance -= amount;
            }
            else
            {
                Console.WriteLine("Insufficient funds");
            }
        }
        public decimal GetBalance()
        {
            return balance;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
                Bankaccount myaccount = new Bankaccount(10000);
                myaccount.Deposit(500);
                Console.WriteLine("Balance "+ myaccount.GetBalance());  
                myaccount.Withdraw(2000);
                Console.WriteLine("Balance is "+myaccount.GetBalance());
        }
    }
}
