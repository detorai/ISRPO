using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WhereIsMyMind.Models;

namespace WhereIsMyMind.Context
{
    public static class UserData
    {
        public static User? CurrentUser { get; set; }
    }
}
