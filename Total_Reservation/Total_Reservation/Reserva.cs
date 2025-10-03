using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Total_Reservation
{
    public class Reserva
    {
        public string NombreCliente { get; set; }
        public Sala SalaReservada { get; set; }
        public DateTime FechaReserva { get; set; }
    }
}
