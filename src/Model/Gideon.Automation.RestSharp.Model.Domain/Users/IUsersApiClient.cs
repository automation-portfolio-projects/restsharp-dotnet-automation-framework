using System.Threading.Tasks;

using Gideon.Automation.RestSharp.Model.Platform.Client;

namespace Gideon.Automation.RestSharp.Model.Domain.Users;

public interface IUsersApiClient
{
	Task<ClientResponse> GetUsersResponseAsync(string endpoint);
}