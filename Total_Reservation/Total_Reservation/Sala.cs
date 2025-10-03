using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Total_Reservation
{
    public class Sala
    {
        public string Nombre { get; set; }
        public int Capacidad { get; set; }

        public static List<Sala> dameSalas()
        {
            Sala misala1 = new Sala { Capacidad = 100, Nombre = "Sala Norte" };
            Sala misala2 = new Sala { Capacidad = 200, Nombre = "Sala Sur" };
            Sala misala3 = new Sala { Capacidad = 300, Nombre = "Sala Este" };
            List<Sala> listaSalas = new List<Sala>();
            listaSalas.Add(misala1);
            listaSalas.Add(misala2);
            listaSalas.Add(misala3);
            return listaSalas;
        }
    }
}
