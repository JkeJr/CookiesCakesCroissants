using System;
using System.Collections.Generic;
using System.Text;

namespace CookiesCakesCroissants
{
    public class Branch
    {
        public BranchEnums Type { get; init; }
        public string Username { get; init; }
        public string Password { get; init; }

        public Branch(BranchEnums type, string username, string password)
        {
            Type = type;
            Username = username;
            Password = password;
        }
    }
}
