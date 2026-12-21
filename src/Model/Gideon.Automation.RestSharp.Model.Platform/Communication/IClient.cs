using System.Threading.Tasks;

using Gideon.Automation.RestSharp.Model.Platform.Client;

namespace Gideon.Automation.RestSharp.Model.Platform.Communication
{
	public interface IClient
	{
		Task<ClientResponse> ExecuteAsync(ClientRequest request);
	}
}
