using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using System.Net;

namespace Nexus.Functions;

public class HttpGetFunction
{
    [Function("NexusHttpGet")]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(
            AuthorizationLevel.Function,
            "get",
            Route = "nexus/status")]
        HttpRequestData request)
    {
        var response =
            request.CreateResponse(HttpStatusCode.OK);

        await response.WriteAsJsonAsync(new
        {
            application = "Nexus Management System",
            status = "Healthy",
            utc = DateTime.UtcNow
        });

        return response;
    }
}