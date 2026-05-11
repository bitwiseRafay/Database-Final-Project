namespace HR_management_system
{
    public partial class frmDashboard : Form
    {
        public frmDashboard()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnEmployees_MouseEnter(object sender, EventArgs e)
        {
            btnEmployees.BackColor = ColorTranslator.FromHtml("#2E5F8A");
        }

        private void btnEmployees_MouseLeave(object sender, EventArgs e)
        {
            btnEmployees.BackColor = ColorTranslator.FromHtml("#1B3A5C");
        }

        private void btnPayroll_MouseEnter(object sender, EventArgs e)
        {
            btnPayroll.BackColor = ColorTranslator.FromHtml("#2E5F8A");
        }

        private void btnPayroll_MouseLeave(object sender, EventArgs e)
        {
            btnPayroll.BackColor = ColorTranslator.FromHtml("#1B3A5C");
        }

        private void btnAttendence_MouseEnter(object sender, EventArgs e)
        {
            btnAttendence.BackColor = ColorTranslator.FromHtml("#2E5F8A");
        }

        private void btnAttendence_MouseLeave(object sender, EventArgs e)
        {
            btnAttendence.BackColor = ColorTranslator.FromHtml("#1B3A5C");
        }

        private void btnLeave_MouseEnter(object sender, EventArgs e)
        {
            btnLeave.BackColor = ColorTranslator.FromHtml("#2E5F8A");
        }

        private void btnLeave_MouseLeave(object sender, EventArgs e)
        {
            btnLeave.BackColor = ColorTranslator.FromHtml("#1B3A5C");
        }

        private void btnPerformance_MouseEnter(object sender, EventArgs e)
        {
            btnPerformance.BackColor = ColorTranslator.FromHtml("#2E5F8A");
        }

        private void btnPerformance_MouseLeave(object sender, EventArgs e)
        {
            btnPerformance.BackColor = ColorTranslator.FromHtml("#1B3A5C");
        }

        private void btnRecruitment_MouseEnter(object sender, EventArgs e)
        {
            btnRecruitment.BackColor = ColorTranslator.FromHtml("#2E5F8A");
        }

        private void btnRecruitment_MouseLeave(object sender, EventArgs e)
        {
            btnRecruitment.BackColor = ColorTranslator.FromHtml("#1B3A5C");
        }

        private void btnPerformance_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {

        }

        private void lblDescription_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox8_Click_1(object sender, EventArgs e)
        {

        }

        private void lblWelcome_MouseEnter(object sender, EventArgs e)
        {
            lblWelcome.ForeColor = ColorTranslator.FromHtml("#2E5F8A");
        }

        private void lblWelcome_MouseLeave(object sender, EventArgs e)
        {
            lblWelcome.ForeColor = ColorTranslator.FromHtml("#1B3A5C");
        }
    }
}
