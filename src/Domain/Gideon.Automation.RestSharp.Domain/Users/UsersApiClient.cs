using Gideon.Automation.RestSharp.Model.Domain.Users;
using Gideon.Automation.RestSharp.Model.Platform.Client;
using Gideon.Automation.RestSharp.Model.Platform.Communication;
using Gideon.Automation.RestSharp.Platform.Client;

namespace Gideon.Automation.RestSharp.Domain.Users;

public class UsersApiClient(IClient client) : ApiClientBase(client), IUsersApiClient
{
    public Task<ClientResponse> GetUsersResponseAsync(string endpoint) => ExecuteGetAsync(endpoint);
}
