using AllianceMobileApp.Model;
using Refit;
using System;
using System.Collections.Generic;
using System.Text;

namespace AllianceMobileApp.Utility
{
    public interface IInventoryService
    {
        [Get("/Item/GetAllItems")]
        Task<GetAllItemsResponseModel> GetItemsAsync();

        [Get("/Item/GetItem?={Id}")]
        Task<GetItemResponseModel> GetItem(int Id);

        [Post("/User/LoginUser")]
        Task<IApiResponse<LoginResponseModel>> Login([Body] UserModel userModel);
        
        [Post("/Item/AddSupplyStock?={}")]
        Task<ChangeStockResponseModel> AddSupplyStock(int item_Id, int amountToAdd);


        //[Post("/User/LoginUser?=")]
    }
}
