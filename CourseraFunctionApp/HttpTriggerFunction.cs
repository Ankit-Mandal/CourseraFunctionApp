using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace CourseraFunctionApp;

public class HttpTriggerFunction(ILogger<HttpTriggerFunction> logger)
{
    private readonly ILogger<HttpTriggerFunction> _logger = logger;

    [Function("HttpTriggerFunction")]
    public async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Function, "get", "post")] HttpRequest req)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");

        var method = req.Method;
        string? name = req.Query["name"];
        string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
        dynamic? data = JsonConvert.DeserializeObject(requestBody);
        name ??= data?.name;

        string responseMessage = String.IsNullOrEmpty(name)
            ? "This Http triggered function executed successfully. Pass a name in the query string or in the request body for a personalised response"
            : $"Hello {name}. This Http triggered function executed successfully.";

        return new OkObjectResult($"HTTP Method used : {method}.\n" + responseMessage);
    }
}