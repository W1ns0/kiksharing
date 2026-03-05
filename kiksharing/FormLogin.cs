using kiksharing.Models;

namespace kiksharing
{
    public partial class FormLogin : Form
    {
        public User CurrentUser { get; private set; }
        
        public bool IsGuest { get; private set; }

        public FormLogin()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(txtEmail.Text) || String.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Введите почту и пароль", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            using (var db = new KiksharingContext())
            {
                var user = db.Users
                    .Where(w=>w.Email == txtEmail.Text && w.Pass == txtPassword.Text)
                    .FirstOrDefault();

                if (user != null)
                {
                    CurrentUser = user;
                    IsGuest = false;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                } else
                {
                    MessageBox.Show("Неверная почта или пароль", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnGuest_Click(object sender, EventArgs e)
        {
            CurrentUser = null;
            IsGuest = true;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
