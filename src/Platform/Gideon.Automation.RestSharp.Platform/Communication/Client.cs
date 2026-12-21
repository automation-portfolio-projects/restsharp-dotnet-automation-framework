using Gideon.Automation.RestSharp.Model.Platform.Client;
using Gideon.Automation.RestSharp.Model.Platform.Communication;

using RestSharp;

namespace Gideon.Automation.RestSharp.Platform.Communication;

public class Client(IRestClient restClient) : IClient
{
    public async Task<ClientResponse> ExecuteAsync(ClientRequest request)
    {
        var response = await restClient.ExecuteAsync(request);
        if ((int)response.StatusCode == 0)
            throw new HttpRequestException($"Request failed ({response.ResponseStatus})", response.ErrorException);

        return new ClientResponse
        {
            Content = response.Content,
            ContentType = response.ContentType,
            StatusCode = response.StatusCode,
            ResponseUri = response.ResponseUri?.AbsoluteUri,
            Request = request,
            RawBytes = response.RawBytes
        };
    }
}
