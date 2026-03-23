using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DMKDZ1;

public partial class UserPanel : UserControl
{
    private readonly User _user;

    public event EventHandler<UserEventArgs>? DeleteRequested;

    const string DEFAULT_PROFILE_PICTURE_URL = "https://cdn-icons-png.freepik.com/512/10337/10337609.png";

    public UserPanel( User user )
    {
        InitializeComponent();

        _user = user;

        ArgumentNullException.ThrowIfNull( user );

        label_name.Text = user.Name;
        label_nickname.Text = user.Nickname;
        label_age.Text = $"Вік: { user.Age }";

        try
        {
            pictureBox_pp.Load( !string.IsNullOrWhiteSpace( user.ProfilePictureUrl ) ? user.ProfilePictureUrl : DEFAULT_PROFILE_PICTURE_URL );
        }
        catch
        {
            pictureBox_pp.LoadAsync( DEFAULT_PROFILE_PICTURE_URL ); // Fallback to default image if loading fails

            // Load method can throw exceptions for various reasons (invalid URL, network issues, etc.)
            // But LoadAsync will just fail silently and set the PictureBox to an error image. (If DEFAULT_PROFILE_PICTURE_URL is also unavailable)
        }
    }

    private void button_delete_Click( object sender, EventArgs e )
    {
        // Confirm deletion with the user before raising the event
        var result = MessageBox.Show(
            $"Видалити користувача { _user.Name } ({ _user.Nickname })?",
            "Підтвердження видалення",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning
        );
        
        if ( result != DialogResult.Yes )
            return;

        // Invoke event and notify subscribers
        DeleteRequested?.Invoke( this, new UserEventArgs( _user ) );
    }
}