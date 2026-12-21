using System;

using Gideon.Automation.RestSharp.Model.Platform.Client;

using Newtonsoft.Json;

using RestSharp;

namespace Gideon.Automation.RestSharp.Platform.Extensions
{
	public static class ClientExtensions
	{
		public static T GetModel<T>(this ClientResponse response, bool parseOnlySuccessStatus = true)
		{
			if (response is null)
			{
				throw new ApplicationException("Can not get model from null response");
			}

			if (parseOnlySuccessStatus && !response.IsSuccessfulStatusCode())
			{
				throw new ApplicationException(
					$"Can not get model from failed response, " +
					$"StatusCode: {response.StatusCode}, " +
					$"Response: {response.Content}");
			}

			return JsonConvert.DeserializeObject<T>(response.Content);
		}

		public static ClientRequest AddAuthorizationHeader(this ClientRequest request, string accessToken)
		{
			if (!string.IsNullOrWhiteSpace(accessToken)) request.AddHeader("Authorization", accessToken);
			return request;
		}

		public static bool IsSuccessfulStatusCode(this ClientResponse response)
		{
			return (int)response.StatusCode < 300 && (int)response.StatusCode >= 200;
		}
	}
}
