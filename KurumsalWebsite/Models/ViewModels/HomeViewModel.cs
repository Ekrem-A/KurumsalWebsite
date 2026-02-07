namespace KurumsalWebsite.Models.ViewModels
{
    public class HomeViewModel
    {
        public List<Slider> Sliders { get; set; } = new();
        public List<Service> Services { get; set; } = new();
        public AboutUs? AboutUs { get; set; }
        public List<TeamMember> TeamMembers { get; set; } = new();
        public Contact? Contact { get; set; }
        public SiteSettings? SiteSettings { get; set; }
    }
}
