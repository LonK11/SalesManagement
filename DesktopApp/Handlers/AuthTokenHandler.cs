using DesktopApp.Models;
using System.Net.Http;
using System.Net.Http.Headers;

namespace DesktopApp.Handlers
{
    public class AuthTokenHandler : DelegatingHandler
    {
        private readonly UserSession _userSession;

        public AuthTokenHandler(UserSession userSession)
        {
            _userSession = userSession;
        }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            if (!string.IsNullOrWhiteSpace(_userSession.Token))
            {
                request.Headers.Authorization =
                    new AuthenticationHeaderValue(
                        "Bearer",
                        _userSession.Token);
            }

            return base.SendAsync(request, cancellationToken);
        }
    }
}