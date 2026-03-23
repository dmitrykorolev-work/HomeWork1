using System;
using System.Collections.Generic;
using System.Text;

namespace DMKDZ1;

public class UserEventArgs
{
    public UserEventArgs(User user) => User = user;
    public User User { get; }
}
