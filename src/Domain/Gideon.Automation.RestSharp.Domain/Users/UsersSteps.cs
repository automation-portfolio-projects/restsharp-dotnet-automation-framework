using System.Threading.Tasks;

using Gideon.Automation.RestSharp.Model.Domain.Users;
using Gideon.Automation.RestSharp.Model.Platform.Client;
using Gideon.Automation.RestSharp.Platform.Extensions;

namespace Gideon.Automation.RestSharp.Domain.Users;

public class UsersSteps : IUsersSteps
{
	private readonly IUsersApiClient _usersApiClient;

	public UsersSteps(
		IUsersApiClient usersApiClient)
	{
		_usersApiClient = usersApiClient;
	}

	public async Task<UsersResponseModel> GetUsersResponseAsync(
		string endpoint)
	{
		var response = await _usersApiClient.GetUsersResponseAsync(endpoint);
		return response.GetModel<UsersResponseModel>();
	}

	public async Task<ClientResponse> GetClientResponseAsync(
		string endpoint)
	{
		return await _usersApiClient.GetUsersResponseAsync(endpoint);
	}
}