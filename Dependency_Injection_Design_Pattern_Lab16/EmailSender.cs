using System;
using System.Collections.Generic;
using System.Text;

namespace Dependency_Injection_Design_Pattern_Lab16
{
    internal class EmailSender : IMessageSender
    {
        public void SendMessage(string message)
        {
            Console.WriteLine("Email: " + message);
        }

    }
}
