using AllianceMobileApp.Model;
using AllianceMobileApp.Utility;
using CommunityToolkit.Mvvm.ComponentModel;
using Refit;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace AllianceMobileApp.ViewModel
{
    [QueryProperty(nameof(Item),"Item")]
    public partial class ItemDetailsViewModel : ObservableObject
    {

        Item item;
        public Item Item
        {
            get => item;
            set
            {
                item = value;
                OnPropertyChanged();
            }
        }
        

        public ItemDetailsViewModel()
        {

        }
    }
}
