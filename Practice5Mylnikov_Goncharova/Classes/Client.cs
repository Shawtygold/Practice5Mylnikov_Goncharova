using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Practice5Mylnikov_Goncharova.Classes
{
    public class Client
    {
        public string Token { get; set; }
        public string Name { get; set; }
        public DateTime DataConnect { get; set; }

        public Client()
        {
            Random random = new Random();
            string Chars = "QWERTYUIOPASDFGHJKLZXCVBNMqwertyuiopasdfghjklzxcvbnm0123456789";

            this.Token = new string(Enumerable.Repeat(Chars, 15).Select(x => x[random.Next(Chars.Length)]).ToArray());
            this.DataConnect = DateTime.Now;
        }
    }
}
