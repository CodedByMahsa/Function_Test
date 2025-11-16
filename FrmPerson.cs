using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PeacticeDGV
{
    public partial class FrmPerson : Form
    {
        public FrmPerson()
        {
            InitializeComponent();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtFName.Text) ||
                string.IsNullOrEmpty(txtLName.Text) ||
                string.IsNullOrEmpty(txtNCode.Text))
                MessageBox.Show("Please Fill The All TextBoxes !");
            
            else
            {
                var person = new Person();
                person.FirstName = txtFName.Text;
                person.LastName = txtLName.Text;
                person.NationalCode = txtNCode.Text;
                if (rdBtnFeamle.Checked)
                    person.Gender = "Female";
                else if (rdBtnMale.Checked)
                    person.Gender = "Male";

                var frmFirst = Application.OpenForms["FrmMain"] as FrmMain;
                frmFirst.people.Add(person);
            }
            MessageBox.Show("Your Information Added Successfully !");
        }

        private void txtFNameAndLName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && e.KeyChar != (char)Keys.Back)
                e.Handled = true;
        }

        private void txtNCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar!=(char)Keys.Back)
                e.Handled = true;
        }
    }
}
