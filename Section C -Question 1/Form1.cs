using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Section_C__Question_1
{
    public partial class Form1 : Form
    {
        
        private class MobilePhone
        {
            public string MobileCode { get; set; }
            public string Make { get; set; }
            public int Quantity { get; set; }
        }

        private List<MobilePhone> tblMobilePhones = new List<MobilePhone>();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                tblMobilePhones.Add(new MobilePhone
                {
                    MobileCode = txtCode.Text,
                    Make = txtMake.Text,
                    Quantity = int.Parse(txtQuantity.Text)
                });
                lblOutput.Text = "Record Added";
            }
            catch
            {
                lblOutput.Text = "Error adding record. Check inputs.";
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            
            string code = txtCode.Text;
            var phone = tblMobilePhones.Find(p => p.MobileCode == code);
            if (phone != null)
            {
                tblMobilePhones.Remove(phone);
                lblOutput.Text = "Record Found and Deleted"; 
            }
            else
            {
                lblOutput.Text = "Record NOT Found";
            }
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            
            string code = txtCode.Text;
            var phone = tblMobilePhones.Find(p => p.MobileCode == code);
            if (phone != null)
            {
                txtMake.Text = phone.Make;
                txtQuantity.Text = phone.Quantity.ToString();
                lblOutput.Text = "Record Found"; 
            }
            else
            {
                lblOutput.Text = "Record NOT Found";
            }
        }
    }
}
