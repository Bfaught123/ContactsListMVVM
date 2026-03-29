using ContactModel = ContactsListMVVM.Models.Contact;

namespace ContactsListMVVM.Views;

public partial class ContactDetailsPage : ContentPage
{
    public ContactDetailsPage(ContactModel contact)
    {
        InitializeComponent();
        BindingContext = contact;
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}