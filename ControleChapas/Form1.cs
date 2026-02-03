using System.Data;

namespace ControleChapas
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Database.Initialize();
            CarregarRegistrosDoDia();
            AtualizarTotais();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            using var connection = Database.GetConnection();
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"INSERT INTO chapas_registro(data_registro, numero_op, cliente, nome_trabalho, quantidade_chapas, operador, criado_em)VALUES($data, $op, $cliente, $trabalho, $quantidade, $operador, $criadoEm);";

            command.Parameters.AddWithValue("$data", dtpData.Value.ToString("yyyy-MM-dd"));
            command.Parameters.AddWithValue("$op", txtOP.Text);
            command.Parameters.AddWithValue("$cliente", txtCliente.Text);
            command.Parameters.AddWithValue("$trabalho", txtTrabalho.Text);
            command.Parameters.AddWithValue("$quantidade", (int)numQuantidade.Value);
            command.Parameters.AddWithValue("$operador", txtOperador.Text);
            command.Parameters.AddWithValue("$criadoEm", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

            command.ExecuteNonQuery();

            MessageBox.Show("Registro salvo com sucesso!");

            LimparCampos();
            CarregarRegistrosDoDia();
            AtualizarTotais();
        }

        private void LimparCampos()
        {
            txtOP.Clear();
            txtCliente.Clear();
            txtTrabalho.Clear();
            numQuantidade.Value = 0;
            txtOperador.Clear();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void CarregarRegistrosDoDia()
        {
            using var connection = Database.GetConnection();
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"SELECT 
            data_registro AS Data,
            numero_op AS OP,
            cliente AS Cliente,
            nome_trabalho AS Trabalho,
            quantidade_chapas AS Chapas,
            operador AS Operador
            FROM chapas_registro
            WHERE data_registro = $data
            ORDER BY criado_em;";

            command.Parameters.AddWithValue("$data", dtpData.Value.ToString("yyyy-MM-dd"));

            using var reader = command.ExecuteReader();

            var table = new DataTable();
            table.Load(reader);

            dgvRegistros.DataSource = table;
        }
        
        private void AtualizarTotais()
        {
            using var connection = Database.GetConnection();
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
            SELECT IFNULL(SUM(quantidade_chapas), 0)
            FROM chapas_registro
            WHERE data_registro = $data;";

            command.Parameters.AddWithValue("$data", dtpData.Value.ToString("yyyy-MM-dd"));

            var total = Convert.ToInt32(command.ExecuteScalar());

            int caixas = total / 50;
            int restantes = total % 50;

            lblTotalChapas.Text = $"Total de Chapas: {total}";
            lblCaixas.Text = $"Caixas Completas: {caixas}";
            lblRestantes.Text = $"Chapas Restantes: {restantes}";
        }


        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }
    }
}
