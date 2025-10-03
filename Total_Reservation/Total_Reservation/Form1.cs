namespace Total_Reservation
{
    public partial class Form1 : Form
    {
        private List<Sala> salas;
        private List<Reserva> listaReservas = new List<Reserva>(); 
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            Reserva laReserva = new Reserva();
            Sala laElegida = (Sala)comboBox1.SelectedItem;
            laReserva.SalaReservada = laElegida;
            laReserva.NombreCliente = textBox1.Text;
            laReserva.FechaReserva = dateTimePicker1.Value;

            listaReservas.Add(laReserva);

            MessageBox.Show("La sala elegida es: " + laElegida.Nombre + " Y su capacidad es: " + laElegida.Capacidad);
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox1.DataSource = Sala.dameSalas();
            comboBox1.DisplayMember = "Nombre";
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
