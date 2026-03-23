namespace DMKDZ1;

public partial class Form1 : Form
{
    private readonly List<User> _users = [];

    public Form1()
    {
        InitializeComponent();
    }

    private bool IsValidUserInput()
    {
        if ( string.IsNullOrWhiteSpace( textBox_name.Text ) )
        {
            MessageBox.Show( "Будь ласка, введіть імя користувача.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error );
            return false;
        }
        if ( string.IsNullOrWhiteSpace( textBox_nickname.Text ) )
        {
            MessageBox.Show( "Будь ласка, введіть нікнейм користувача.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error );
            return false;
        }

        return true;
    }

    private void Form1_Load( object sender, EventArgs e )
    {

    }

    private void button_add_Click( object sender, EventArgs e )
    {
        if ( !IsValidUserInput() ) return;

        var user = new User
        {
            Name = textBox_name.Text,
            Nickname = "@" + textBox_nickname.Text,
            Age = (byte) numericUpDown_age.Value,
            ProfilePictureUrl = textBox_profilePictureUrl.Text,
        };

        _users.Add(user);
        var panel = new UserPanel( user );

        // Subscribe to delete event
        panel.DeleteRequested += ( s, evt ) =>
        {
            if ( evt?.User == null ) return;

            // Remove the user from the internal list
            _users.Remove( evt.User );

            // Remove and dispose the panel from the UI
            flowLayoutPanel_users.Controls.Remove( panel );
            panel.Dispose();
        };

        flowLayoutPanel_users.Controls.Add( panel );
    }
}