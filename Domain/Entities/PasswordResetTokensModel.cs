namespace FitTrackerBackend.Domain.Entities
{
    public class PasswordResetTokensModel
    {
        public int Id { get; set; }

        // Foreign key (UsersModel Id)
        public Guid UserId { get; set; }
        public UsersModel User { get; set; } = null!;

        public required string Token { get; set; }

        public DateTime ExpiresAt { get; set; }

        public bool Used { get; set; }
    }
}
