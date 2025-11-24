using System.Security.Cryptography.X509Certificates;

namespace PeacticeDGV
{
    public partial class FrmMain : Form
    {
        public List<Person> people = new List<Person>();
        public FrmMain()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var frmp = new FrmPerson();
            frmp.btnInsert.Enabled = true;
            frmp.btnUpdate.Enabled = false;
            frmp.ShowDialog();
            FillDGV();

        }
        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgvPeople.Rows.Count > 0)
            {
                int rowIndex = dgvPeople.SelectedRows[0].Index;
                people.RemoveAt(rowIndex);
            }
            MessageBox.Show("Selected Information is Deleted !");
            FillDGV();
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            FillDGV();
        }
        private void FillDGV()
        {
            dgvPeople.DataSource = people.ToList();
        }
        private void btnEdit_Click(object sender, EventArgs e)
        {
           
            if (dgvPeople.SelectedRows.Count > 0)
            {
                var frm = new FrmPerson();
                var p=new Person();
                frm.btnInsert.Enabled = false;
                frm.btnUpdate.Enabled = true;
                p.SetValues(frm,dgvPeople,dgvPeople.SelectedRows[0].Index);
                people.RemoveAt(dgvPeople.SelectedRows[0].Index);
                frm.ShowDialog();
                FillDGV();
            }
            else
                MessageBox.Show("You Have to choose one Row!");
          
        }
    }
}
