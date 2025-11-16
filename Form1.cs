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
            var frm = new FrmPerson();
            frm.ShowDialog();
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

        
    }
}
