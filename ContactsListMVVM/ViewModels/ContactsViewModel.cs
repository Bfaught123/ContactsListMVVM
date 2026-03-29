using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ContactsListMVVM.Services;
using ContactsListMVVM.Views;
using ContactModel = ContactsListMVVM.Models.Contact;

namespace ContactsListMVVM.ViewModels;

public partial class ContactsViewModel : ObservableObject
{
    public ObservableCollection<ContactModel> Contacts => ContactStore.Contacts;

    [ObservableProperty]
    private ContactModel? selectedContact;

    partial void OnSelectedContactChanged(ContactModel? value)
    {
        if (value != null)
        {
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                await OpenDetails(value);
                SelectedContact = null;
            });
        }
    }

    [RelayCommand]
    private async Task OpenDetails(ContactModel contact)
    {
        await Application.Current.MainPage.Navigation.PushAsync(new ContactDetailsPage(contact));
    }

    [RelayCommand]
    private async Task GoToAddContact()
    {
        await Application.Current.MainPage.Navigation.PushAsync(new AddContactPage());
    }
}