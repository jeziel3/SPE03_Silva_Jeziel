using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace TallerPractico_TreeView
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            TreeNode raiz = tvAsignaturas.Nodes.Add("Asignaturas");
            TreeNode programacion = raiz.Nodes.Add("Programacion");
            programacion.Nodes.Add("C#");
            programacion.Nodes.Add("Windows Forms");
            TreeNode redes = tvAsignaturas.Nodes.Add("Asignaturas");
            redes.Nodes.Add("Enrutamiento");
            redes.Nodes.Add("LAN");
            tvAsignaturas.ExpandAll();


        }










        private void tvAsignaturas_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node != null)
            {
                lblSeleccion.Text = "Elemento seleccionado: " + e.Node.Text;
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            TreeNode? padre = tvAsignaturas.SelectedNode;
            string nombre = txtAsignaturas.Text.Trim();

            if (padre == null || nombre == "")
            {
                MessageBox.Show(this, "Selecciona un nodo y escribe un nombre");
                return;
            }
            padre.Nodes.Add(nombre);
            padre.Expand();
            txtAsignaturas.Clear();
        }

        private void tvAsignaturas_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnExpandir_Click(object sender, EventArgs e)
        {
            tvAsignaturas.ExpandAll();
        }

        private void btnContraer_Click(object sender, EventArgs e)
        {
            tvAsignaturas.CollapseAll();
        }

        private void btnRaiz_Click(object sender, EventArgs e)

        {
            TreeNode? padre = tvAsignaturas.SelectedNode;
            string nombre = txtAsignaturas.Text.Trim();

            if (padre == null || nombre == "")
            {
                MessageBox.Show(this, "Selecciona un nodo y escribe un nombre");
                return;
            }

            tvAsignaturas.Nodes.Add(nombre);
            txtAsignaturas.Clear();
        }
    }
}
