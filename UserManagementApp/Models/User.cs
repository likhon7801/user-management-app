using System.Reflection.Emit;

namespace UserManagementApp.Models
{
    public enum UserStatus { Unverified, Active, Blocked }

    public class User
    {
        public User(string name, string email)
        {
            Name = name;
            Email = email.Trim();
        }
        public int Id { get; private set; }
        public string Name { get; private set; } = "";
        public string Email { get; private set; } = "";
        public string PasswordHash { get; private set; } = "";
        public void SetPasswordHash(string PasswordHash) => this.PasswordHash = PasswordHash;
        public bool IsEmailConfirmed { get;private set; }
        // IMPORTANT: confirming an e-mail never unblocks a user
        public void ConfirmEmail() => IsEmailConfirmed = true;
        public bool IsBlocked { get; private set; }
        public void Block() => IsBlocked = true;
        public void Unblock() => IsBlocked = false;

       // public string ConfirmationToken { get; private set; } = IdGenerator.getUniqIdValue();
        public DateTime? LastLoginTime { get; private set; }
        public void RecordLogin(DateTime dateTime)=>LastLoginTime=dateTime;
        public DateTime RegisteredAt { get; private set; } = DateTime.UtcNow;

        public UserStatus Status =>
            IsBlocked ? UserStatus.Blocked
            : IsEmailConfirmed ? UserStatus.Active
            : UserStatus.Unverified;

    }
}
