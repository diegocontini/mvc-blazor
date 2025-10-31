using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Text.Json;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using Mvc.Models;

namespace Mvc.Services
{
    public class CustomAuthStateProvider : AuthenticationStateProvider
    {
        private readonly IJSRuntime _jsRuntime;
        private readonly string _storageKey = "authData";
        private readonly int _sessionTimeoutSeconds = 30;

        private ClaimsPrincipal anonymous => new ClaimsPrincipal(new ClaimsIdentity());
        private ClaimsPrincipal authenticatedUser;

        public User CurrentUser { get; private set; }

        public CustomAuthStateProvider(IJSRuntime jsRuntime)
        {
            _jsRuntime = jsRuntime;
        }

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            try
            {
                var storedAuthDataJson = await _jsRuntime.InvokeAsync<string>("localStorage.getItem", _storageKey);
                
                if (string.IsNullOrEmpty(storedAuthDataJson))
                    return new AuthenticationState(anonymous);

                var authData = JsonSerializer.Deserialize<AuthData>(storedAuthDataJson);
                
                if (authData == null || IsSessionExpired(authData.ExpirationTime))
                {
                    await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", _storageKey);
                    return new AuthenticationState(anonymous);
                }
                
                CurrentUser = authData.User;
                var identity = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name, CurrentUser.Username),
                    new Claim(ClaimTypes.Role, CurrentUser.Role)
                }, "Custom Authentication");
                
                authenticatedUser = new ClaimsPrincipal(identity);
                return new AuthenticationState(authenticatedUser);
            }
            catch
            {
                // If any error occurs, return anonymous user
                return new AuthenticationState(anonymous);
            }
        }

        public async Task LoginAsync(User user)
        {
            CurrentUser = user;
            
            var identity = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role)
            }, "Custom Authentication");
            
            authenticatedUser = new ClaimsPrincipal(identity);
            
            // Store auth data in local storage
            var authData = new AuthData
            {
                User = user,
                ExpirationTime = DateTime.Now.AddSeconds(_sessionTimeoutSeconds)
            };
            
            await _jsRuntime.InvokeVoidAsync(
                "localStorage.setItem",
                _storageKey,
                JsonSerializer.Serialize(authData));
            
            NotifyAuthenticationStateChanged(
                Task.FromResult(new AuthenticationState(authenticatedUser)));
        }

        public async Task LogoutAsync()
        {
            CurrentUser = null;
            await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", _storageKey);
            
            NotifyAuthenticationStateChanged(
                Task.FromResult(new AuthenticationState(anonymous)));
        }
        
        private bool IsSessionExpired(DateTime expirationTime)
        {
            return DateTime.Now > expirationTime;
        }
        
        // Class to store authentication data with expiration time
        private class AuthData
        {
            public User User { get; set; }
            public DateTime ExpirationTime { get; set; }
        }
    }
}
