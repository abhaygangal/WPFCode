using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.Extensions.Logging;
using Strxr.Trader.Common.Helpers;
using Strxr.Trader.Common.Interfaces;
using Strxr.Trader.Common.Utils;

namespace Strxr.Trader.Common.Authentication
{
    public class AppClaimTypes
    {
        public const string Subject = "sub";
        public const string IsEmailVerified = "email_verified";
        public const string Iss = "iss";
        public const string CognitoUser = "cognito:username";
        public const string OriginalJwtId = "origin_jti";
        public const string Aud = "aud";
        public const string EventId = "event_id";
        public const string TokenUse = "token_use";
        public const string AuthTime = "auth_time";
        public const string Name = "name";
        public const string Expiry = "exp";
        public const string IssuedAat = "iat";
        public const string JwtId = "jti";
        public const string Email = "email";
    }

    public class TokenClaims
    {
        public required string Subject { get; init; }
        public required string IsEmailVerified { get; init; }
        public required string Iss { get; init; }
        public required string CognitoUser { get; init; }
        public required string OriginalJwtId { get; init; }
        public required string Aud { get; init; }
        public required string EventId { get; init; }
        public required string TokenUse { get; init; }
        public DateTime AuthTime { get; init; }
        public required string Name { get; init; }
        public DateTime Expiry { get; init; }
        public DateTime IssuedAat { get; init; }
        public required string JwtId { get; init; }
        public required string Email { get; init; }
    }

    public class CustomAuthStateProvider(IApplicationState appState, IServicesHelper serviceHelper)
    {
        private string? _token;
        private readonly IApplicationState _appState = appState;
        private readonly ILogger<CustomAuthStateProvider> _logger = serviceHelper.LoggerFactory.CreateLogger<CustomAuthStateProvider>();

        public void SetToken(string? token)
        {
            _token = token;
            //Write token to disk
            if (!string.IsNullOrEmpty(_token))
            {
                var handler = new JwtSecurityTokenHandler();
                var jwtToken = handler.ReadJwtToken(_token);
                var tokenClaims = jwtToken.ToTokenClaims();
                //Store user credentials on Application state. We cannot get user from http context
                _appState.User = tokenClaims.CognitoUser;
                _appState.JwtTokenString = _token;
                _appState.LoggedInToApp = true;
                LocalStorageHelper.SaveToken(_token);
            }
            else
            {
                _appState.User = null;
                _appState.JwtTokenString = null;
                _appState.LoggedInToApp = false;

            }
        }

        private static List<Claim> GetClaimsFromToken(JwtSecurityToken jwtToken)
        {
            TokenClaims tokenClaims = jwtToken.ToTokenClaims();
            return
            [
                new Claim(AppClaimTypes.Subject, tokenClaims.Subject),
                new Claim(AppClaimTypes.IsEmailVerified,tokenClaims.IsEmailVerified),
                new Claim(AppClaimTypes.Iss,tokenClaims.Iss),
                new Claim(AppClaimTypes.CognitoUser,tokenClaims.CognitoUser),
                new Claim(AppClaimTypes.OriginalJwtId,tokenClaims.OriginalJwtId),
                new Claim(AppClaimTypes.Aud,tokenClaims.Aud),
                new Claim(AppClaimTypes.EventId,tokenClaims.EventId),
                new Claim(AppClaimTypes.TokenUse,tokenClaims.TokenUse),
                new Claim(AppClaimTypes.AuthTime,tokenClaims.AuthTime.ToAppFormatString()),
                new Claim(AppClaimTypes.Name, tokenClaims.Name),
                new Claim(AppClaimTypes.Expiry,tokenClaims.Expiry.ToAppFormatString()),
                new Claim(AppClaimTypes.IssuedAat,tokenClaims.IssuedAat.ToAppFormatString()),
                new Claim(AppClaimTypes.JwtId,tokenClaims.JwtId),
                new Claim(AppClaimTypes.Email,tokenClaims.Email)
            ];
        }

    }
}
