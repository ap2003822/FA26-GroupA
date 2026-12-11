using System;
using System.Collections.Generic;
using System.Text;

namespace AllianceMobileApp.Utility
{
    public class AuthHandler : DelegatingHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage httpRequestMessage, CancellationToken cancellationToken)
        {
            var token = await SecureStorage.GetAsync("jwt_token");
            if(!string.IsNullOrEmpty(token))
            {
                httpRequestMessage.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }
            return await base.SendAsync(httpRequestMessage, cancellationToken);
        }
    }
}
