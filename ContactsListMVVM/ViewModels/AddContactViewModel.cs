using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ContactsListMVVM.Services;
using ContactsListMVVM.Views;
using Microsoft.Maui.Controls;
using System.Threading.Tasks;
using ContactModel = ContactsListMVVM.Models.Contact;

namespace ContactsListMVVM.ViewModels;

public partial class AddContactViewModel : ObservableObject
{
    [ObservableProperty]
    private string name = string.Empty;

    [ObservableProperty]
    private string email = string.Empty;

    [ObservableProperty]
    private string phoneNumber = string.Empty;

    [ObservableProperty]
    private string description = string.Empty;

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Email))
            return;

        ContactStore.Contacts.Add(new ContactModel
        {
            Name = Name,
            Email = Email,
            PhoneNumber = PhoneNumber,
            Description = Description
        });

        Name = string.Empty;
        Email = string.Empty;
        PhoneNumber = string.Empty;
        Description = string.Empty;

        await Application.Current.MainPage.Navigation.PushAsync(new ContactsPage());
    }

    [RelayCommand]
    private async Task GoToContactsAsync()
    {
        await Application.Current.MainPage.Navigation.PushAsync(new ContactsPage());
    }
}