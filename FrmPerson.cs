using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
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
            {
                MessageBox.Show("Please Fill The All TextBoxes !");
            }
            else
            {
                if (txtNCode.Text.CheckNational())
                {
                    var person = new Person();
                    person.FirstName = txtFName.Text;
                    person.LastName = txtLName.Text;
                    person.NationalCode = txtNCode.Text;
                    if (rdBtnFeamle.Checked)
                        person.Gender = "Female";
                    else if (rdBtnMale.Checked)
                        person.Gender = "Male";

                    var frmMain = Application.OpenForms["FrmMain"] as FrmMain;
                    frmMain.people.Add(person);
                    MessageBox.Show("Your Information Added successfully !");
                }
                else
                {
                    MessageBox.Show("Your National Code Is Not Correct! ");
                }
            }

        }

        private void txtFNameAndLName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && e.KeyChar != (char)Keys.Back)
                e.Handled = true;
        }

        private void txtNCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
                e.Handled = true;
        }

        public void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtFName.Text) ||
               string.IsNullOrEmpty(txtLName.Text) ||
               string.IsNullOrEmpty(txtNCode.Text))
            {
                MessageBox.Show("Please Fill The All TextBoxes !");
            }
            else
            {
                if (txtNCode.Text.CheckNational())
                {
                    var frmMain=new FrmMain();
                    var person = new Person();
                    person.FirstName = txtFName.Text;
                    person.LastName = txtLName.Text;
                    person.NationalCode = txtNCode.Text;
                    if (rdBtnFeamle.Checked)
                        person.Gender = "Female";
                    else if (rdBtnMale.Checked)
                        person.Gender = "Male";

                    frmMain = Application.OpenForms["FrmMain"] as FrmMain;
                    frmMain.people.Add(person);
                    
                    MessageBox.Show("Your Information Updated successfully !");
                }
                else
                {
                    MessageBox.Show("Your National Code Is Not Correct! ");
                }
            }
        }
    }
}
