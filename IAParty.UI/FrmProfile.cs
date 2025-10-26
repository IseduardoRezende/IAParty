using IAParty.Domain.Entities;
using IAParty.Domain.Services.Interfaces;

namespace IAParty.UI
{
    public partial class FrmProfile : Form
    {
        private readonly IProfileService _profileService;

        public FrmProfile(IProfileService profileService)
        {
            InitializeComponent();

            _profileService = profileService;
        }

        private async void btnSet_ClickAsync(object sender, EventArgs e)
        {
            var profile = new Profile
            {
                Name = txtName.Text,
                Bio = txtBio.Text
            };

            await _profileService.CreateAsync(profile);

            FrmProfile_LoadAsync(sender, e);
        }

        private async void FrmProfile_LoadAsync(object sender, EventArgs e)
        {
            lvItems.Items.Clear();

            var profiles = await _profileService.GetAllAsync();

            List<ListViewItem> listViews = [];

            foreach (var profile in profiles)
            {
                listViews.Add(new ListViewItem
                {
                    Text = profile.Name,
                    Tag = profile
                });
            }

            lvItems.Items.AddRange([.. listViews]);
        }

        private async void btnUpdate_ClickAsync(object sender, EventArgs e)
        {
            var profile = new Profile
            {
                Name = txtName.Text,
                Bio = txtBio.Text
            };

            await _profileService.UpdateAsync(profile);

            FrmProfile_LoadAsync(sender, e);
        }
    }
}
