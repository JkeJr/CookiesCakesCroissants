using OliveBranchBakes.Objects.Customers;
using System;
using System.Collections.Generic;
using System.Text;

namespace CookiesCakesCroissants
{
    public static class AdminAccountManager
    {
        private const string PathAccounts = @"..\..\..\AdminAccounts.txt";
        private const string Delimiter = "|";

        public static List<string[]> GetAdminAccounts()
        {
            // create the object for the input stream for a text file
            using StreamReader textIn =
                new StreamReader(
                new FileStream(PathAccounts, FileMode.OpenOrCreate, FileAccess.Read));

            // create the list
            List<string[]> accounts = new();

            // read the data from the file and store it in the list
            while (textIn.Peek() != -1)
            {
                string row = textIn.ReadLine() ?? "";
                string[] user = row.Split(Delimiter); //split the row into an array using Delimiter

                // username|password
                if (user.Length == 2)
                {
                    accounts.Add(user);
                }
            }
            return accounts;
        }
        public static string toString()
        {
            string result = "";

            List<string[]> accounts = GetAdminAccounts();
            foreach (string[] account in accounts)
            {
                result += $"Username: {account[0]} | Password: {account[1]}\n";
            }

            return result;
        }
        /// <summary>
        /// Intended to be called to confirm if an inputted username and password are valid credentials to enter the Admin console
        /// </summary>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <returns>True if valid Login info, false if invalid</returns>
        public static bool Login(string username, string password)
        {
            List<string[]> accounts = GetAdminAccounts();
            
            // check each password in the list of admin accounts
            foreach (string[] account in accounts)
                // automatically fails if the username is not correct, as multiple people can have the same password
                if (username == account[0] && password == account[1])
                    return true;

            return false;
        }
    }
}
