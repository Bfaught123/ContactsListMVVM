using ContactsListMVVM.ViewModels;

namespace ContactsListMVVM.Views;

public partial class AddContactPage : ContentPage
{
    public AddContactPage()
    {
        InitializeComponent();
        BindingContext = new AddContactViewModel();
    }
}
