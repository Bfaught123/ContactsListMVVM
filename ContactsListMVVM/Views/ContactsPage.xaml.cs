using ContactsListMVVM.ViewModels;

namespace ContactsListMVVM.Views;

public partial class ContactsPage : ContentPage
{
    public ContactsPage()
    {
        InitializeComponent();
        BindingContext = new ContactsViewModel();
    }
}
