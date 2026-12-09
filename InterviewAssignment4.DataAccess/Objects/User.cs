using System;

namespace InterviewAssignment4.DataAccess.Objects
{
    public class User
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = String.Empty;
        public string DisplayName { get; set; } = String.Empty;
        public string PasswordHash { get; set; } = String.Empty;
    }
}
