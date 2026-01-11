using System;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();

            // Subscribe to embedded controls' change events so dashboard refreshes when books change.
            var issueCtrl = issueBooks1 as IssueBooks;
            if (issueCtrl != null)
                issueCtrl.BooksChanged += (s, e) => (dashboard1 as Dashboard)?.refreshData();

            var addCtrl = addBooks1 as AddBooks;
            if (addCtrl != null)
                addCtrl.BooksChanged += (s, e) => (dashboard1 as Dashboard)?.refreshData();

            var returnCtrl = returnBooks1 as ReturnBooks;
            if (returnCtrl != null)
                returnCtrl.BooksChanged += (s, e) => (dashboard1 as Dashboard)?.refreshData();
        }

        // Centralized show/hide and optional refresh logic to avoid duplicated code and incorrect casts.
        private void ShowPanel(Control toShow)
        {
            // hide all known panels/controls
            dashboard1.Visible = false;
            addBooks1.Visible = false;
            issueBooks1.Visible = false;
            resevation1.Visible = false;
            returnBooks1.Visible = false;
            loanProcess1.Visible = false;
            inquryProcess1.Visible = false;

            // show requested panel
            if (toShow != null)
                toShow.Visible = true;

            // refresh if the shown control exposes refresh/display methods
            var aForm = toShow as AddBooks;
            if (aForm != null) { aForm.refreshData(); return; }

            var rForm = toShow as ReturnBooks;
            if (rForm != null) { rForm.refreshData(); return; }

            var iForm = toShow as IssueBooks;
            if (iForm != null) { iForm.displayBookIssuedData(); return; }
        }

        private void btnAdd_Books_Click(object sender, EventArgs e)
        {
            ShowPanel(addBooks1);
        }

        private void btnLoan_Process_Click(object sender, EventArgs e)
        {
            ShowPanel(loanProcess1);
        }

        private void lblExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnLog_out_Click(object sender, EventArgs e)
        {
            DialogResult check = MessageBox.Show("Are you sure you want to log out?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (check == DialogResult.Yes)
            {
                frmLogin frmLogin = new frmLogin();
                frmLogin.Show();
                this.Hide();
            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlAdmin_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnReturn_Process_Click(object sender, EventArgs e)
        {
            ShowPanel(returnBooks1);
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            ShowPanel(dashboard1);

            Dashboard dForm = dashboard1 as Dashboard;
            if (dForm != null)
            {
                dForm.refreshData();
            }
        }

        private void btnAdd_Books_Click_1(object sender, EventArgs e)
        {
            ShowPanel(addBooks1);
        }

        private void btnIssue_Books_Click(object sender, EventArgs e)
        {
            // Show the embedded IssueBooks control instead of creating a separate form instance.
            ShowPanel(issueBooks1);
        }

        private void btnResevation_Click(object sender, EventArgs e)
        {
            ShowPanel(resevation1);
        }

        private void btnInqury_Process_Click(object sender, EventArgs e)
        {
            ShowPanel(inquryProcess1);
        }
    }
}
