using System.Threading.Tasks;

using Gideon.Automation.RestSharp.Model.Platform.Client;

namespace Gideon.Automation.RestSharp.Model.Domain.Users;

public interface IUsersSteps
{
	Task<UsersResponseModel> GetUsersResponseAsync(string endpoint);
	Task<ClientResponse> GetClientResponseAsync(string endpoint);
}