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

        public static List<Branch> GetAdminAccounts()
        {
            // create the object for the input stream for a text file
            using StreamReader textIn =
                new StreamReader(
                new FileStream(PathAccounts, FileMode.OpenOrCreate, FileAccess.Read));

            // create the list
            List<Branch> accounts = new();

            // read the data from the file and store it in the list
            List<string> lines = new();
            while (textIn.Peek() != -1)
            {
                string row = textIn.ReadLine() ?? "";

                lines.Add(row);

                
            }

            // Loop through each line, set the BranchEnum by looking at the line index:
            // 0 = SconesNSweets, 1 = PleasantPastries, 2 = DalyOliveBranchBakes
            for (int i = 0; i < lines.Count; i++)
            {
                string[] user = lines[i].Split(Delimiter); //split the row into an array using Delimiter

                // username|password
                if (user.Length == 2)
                {
                    // Create Branch object and add it to list
                    Branch branch = new((BranchEnums)i, user[0], user[1]);

                    accounts.Add(branch);
                }
            }


            return accounts;
        }
        public static string toString()
        {
            string result = "";

            List<Branch> accounts = GetAdminAccounts();
            foreach (Branch branch in accounts)
            {
                result += $"Username: {branch.Username} | Password: {branch.Password}\n";
            }

            return result;
        }
        /// <summary>
        /// Intended to be called to confirm if an inputted username and password are valid credentials to enter the Admin console
        /// </summary>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <returns>True if valid Login info, false if invalid</returns>
        public static Branch Login(string username, string password)
        {
            List<Branch> accounts = GetAdminAccounts();
            
            // check each password in the list of admin accounts
            foreach (Branch account in accounts)
                // automatically fails if the username is not correct, as multiple people can have the same password
                if (username == account.Username && password == account.Password)
                    return account;

            return null;
        }
        public static Branch Login(string username, string password, BranchEnums? branch)
        {
            List<Branch> accounts = GetAdminAccounts();
            // check each password in the list of admin accounts
            foreach (Branch account in accounts)
                // automatically fails if the username is not correct, as multiple people can have the same password
                if (branch == account.Type && username == account.Username && password == account.Password)
                    return account;

            return null;
        }
    }
}
