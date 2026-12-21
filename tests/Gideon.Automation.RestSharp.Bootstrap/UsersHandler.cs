using System.Net;
using System.Text;

namespace Gideon.Automation.RestSharp.Bootstrap;

internal sealed class UsersHandler : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        var path = request.RequestUri!.PathAndQuery;
        var file = path switch
        {
            "/api/users?page=1" => "page1.json",
            "/api/users?page=2" => "page2.json",
            "/api/users?page=100" => "empty.json",
            _ => null
        };
        if (request.Method != HttpMethod.Get || file is null)
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound));

        var json = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", file));
        return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
        {
            RequestMessage = request,
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        });
    }
}
