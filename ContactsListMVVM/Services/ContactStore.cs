using System.Collections.ObjectModel;
using ContactModel = ContactsListMVVM.Models.Contact;

namespace ContactsListMVVM.Services;

public static class ContactStore
{
    public static ObservableCollection<ContactModel> Contacts { get; } = new();
}