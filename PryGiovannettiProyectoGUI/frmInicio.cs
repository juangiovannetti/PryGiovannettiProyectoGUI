namespace PryGiovannettiProyectoGUI
{
    public partial class FrmRegistro : Form
    {
        public FrmRegistro()
        {
            InitializeComponent();
        }

        private void btnAceptar_Click_1(object sender, EventArgs e)
        {
            //Se utilizan para hacer comentarios en el codigo
            //Forecolor es la letra
            //BackColor el color de fondo
            lblResultado.Text = txtNombre.Text;
            lblResultado.BackColor = Color.SkyBlue;
            lblResultado.ForeColor = Color.Black;
            MessageBox.Show("Hola Visual Studio");
        }
    }
}
