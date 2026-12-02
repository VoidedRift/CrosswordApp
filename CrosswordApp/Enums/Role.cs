using System;

namespace CrosswordApp.Enums
{
    //I used an enum here because its really easy to add new roles into it. Making LoggedOut and implementing it into the solution was sound. Its for easier maintenance if needed too. 
    public enum Role
    {
        LoggedOut = -1,
        Player = 0,
        Admin = 1
    }
}