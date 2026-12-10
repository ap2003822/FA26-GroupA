using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace AllianceMobileApp.Model
{
    [JsonSourceGenerationOptions(System.Text.Json.JsonSerializerDefaults.Web)]
    [JsonSerializable(typeof(LoginResponseModel))]
    [JsonSerializable(typeof(bool))]
    [JsonSerializable(typeof(int))]
    [JsonSerializable(typeof(string))]
    [JsonSerializable(typeof(string))]
    [JsonSerializable(typeof(UserModel))]
    [JsonSerializable(typeof(int))]
    [JsonSerializable(typeof(string))]
    [JsonSerializable(typeof(string))]
    [JsonSerializable(typeof(string))]
    public partial class LoginResponseCONTEXT : JsonSerializerContext;
}
