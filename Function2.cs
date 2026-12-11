using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using System.Net;
using System.Text.Json;

namespace Nexus.Functions;

public class HttpPostFunction
{
    [Function("NexusHttpPost")]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(
            AuthorizationLevel.Function,
            "post",
            Route = "nexus/events")]
        HttpRequestData request)
    {
        try
        {
            using var document =
                await JsonDocument.ParseAsync(request.Body);

            if (document.RootElement.ValueKind !=
                JsonValueKind.Object)
            {
                throw new JsonException();
            }

            var response =
                request.CreateResponse(HttpStatusCode.Accepted);

            await response.WriteAsJsonAsync(new
            {
                accepted = true,
                receivedUtc = DateTime.UtcNow
            });

            return response;
        }
        catch (JsonException)
        {
            var response =
                request.CreateResponse(HttpStatusCode.BadRequest);

            await response.WriteStringAsync(
                "A valid JSON object is required.");

            return response;
        }
    }
}