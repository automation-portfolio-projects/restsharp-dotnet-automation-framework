using RestSharp;

namespace Gideon.Automation.RestSharp.Model.Platform.Client
{
	public class ClientRequest : RestRequest
	{
		public ClientRequest(string uri, Method method)
			: base(uri, method)
		{
		}
	}
}
