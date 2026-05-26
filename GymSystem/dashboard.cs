using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace GymSystem
{
    public partial class dashboard : Form
    {
        public dashboard()
        {
            InitializeComponent();
        }


        private void newMember_Click(object sender, EventArgs e)
        {
            newMember member = new newMember();
            member.ShowDialog();
        }

        private void logout_click(object sender, EventArgs e)
        {

            Application.Exit();
        }

        private void searchMemberBtn_Click(object sender, EventArgs e)
        {
            searchMember search = new searchMember();
            search.ShowDialog();

        }

        private void suspendMemberBtn_Click(object sender, EventArgs e)
        {
            suspendMember suspend = new suspendMember();
            suspend.ShowDialog();
        }

        private void equipmentBtn_Click(object sender, EventArgs e)
        {
            equipment q = new equipment();
            q.ShowDialog();
        }
    }
}
