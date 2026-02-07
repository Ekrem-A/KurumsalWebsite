namespace KurumsalWebsite.Models.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalMessages { get; set; }
        public int UnreadMessages { get; set; }
        public int TotalServices { get; set; }
        public int TotalTeamMembers { get; set; }
        public List<ContactMessage> RecentMessages { get; set; } = new();
    }
}
