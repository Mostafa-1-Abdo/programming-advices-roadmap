using System;

namespace Contacts.Data
{
    internal class clDataAccessSettings
    {
        public static string ConnectionInfo = Environment.GetEnvironmentVariable("CONTACTS_CONNECTION_STRING")
            ?? "Server=.;Database=Contacts;Integrated Security=True;";
    }
}
