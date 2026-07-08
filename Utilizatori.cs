using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoGreen
{
    internal class Utilizatori
    {
        public static List<Utilizatori> _utilizatori = new List<Utilizatori>();

        public string Nume;
        public string Email;
        public string parola;
        public int PuncteRecompensa;
        public string DataInregistrare;

        public Utilizatori(string nume, string email, string parola, int puncteRecompensa, string dataInregistrare)
        {
            Nume = nume;
            Email = email;
            this.parola = parola;
            PuncteRecompensa = puncteRecompensa;
            DataInregistrare = dataInregistrare;
        }
    }
}
