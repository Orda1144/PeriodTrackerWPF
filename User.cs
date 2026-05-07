using System;

namespace PeriodTrackerWPF.Models
{
    public class User
    {
        public string UserId { get; set; } = "";
        public string Username { get; set; } = "";
        public string Email { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string? ProfilePicture { get; set; }
        public int CycleLength { get; set; } = 28;
        public int PeriodLength { get; set; } = 5;
        public DateTime? LastPeriodStart { get; set; }
        public bool IsIrregular { get; set; } = false;
        public bool IsCycleVisibleToFriends { get; set; } = false;
        public bool IsEmailConfirmed { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}