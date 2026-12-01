using System.Net;
using System.Diagnostics.Tracing;

// default is authenticated proxy
ProxyMode proxyMode = ProxyMode.Authenticated;
if (args.Length > 0)
{
    if (args is not ["--proxy-mode", var value] || !int.TryParse(value, out int proxyModeValue))
    {
        Console.Error.WriteLine("Usage: MinimalProxyDemo [--proxy-mode <integer>]");
        return 2;
    }
    // set proxy mode based on the provided value
    proxyMode = proxyModeValue switch
    {
        0 => ProxyMode.Disabled,
        1 => ProxyMode.Anonymous,
        _ => ProxyMode.Authenticated
    };
}

// target URL
const string targetUrl = "https://echo.free.beeceptor.com/";

// use HttpClientHandler with proxy settings
using var handler = new HttpClientHandler
{
    UseProxy = proxyMode != ProxyMode.Disabled,
    DefaultProxyCredentials = proxyMode is ProxyMode.Disabled or ProxyMode.Anonymous
        ? null
        : CredentialCache.DefaultNetworkCredentials
};
using var client = new HttpClient(handler);
using var networkEvents = new NetworkEventListener();

try
{
    // display proxy information based on the current proxy mode
    if (proxyMode == ProxyMode.Disabled)
    {
        Console.WriteLine("Proxy: disabled");
    }
    else
    {
        Uri targetUri = new(targetUrl);
        IWebProxy effectiveProxy = handler.Proxy ?? HttpClient.DefaultProxy;
        bool bypassed = effectiveProxy.IsBypassed(targetUri);
        Uri? proxyUri = bypassed ? null : effectiveProxy.GetProxy(targetUri);

        Console.WriteLine($"Proxy: {(proxyUri is null ? "direct (bypassed)" : proxyUri)}");
        Console.WriteLine($"Proxy authentication: {(proxyMode == ProxyMode.Authenticated ? "default network credentials" : "disabled")}");
    }

    // send GET request to the target URL and display response information
    using HttpResponseMessage response = await client.GetAsync(targetUrl);
    string body = await response.Content.ReadAsStringAsync();

    // display response body for debugging purposes
    Console.WriteLine($"GET {targetUrl}");
    Console.WriteLine($"Status: {(int)response.StatusCode} {response.ReasonPhrase}");
    Console.WriteLine($"Response length: {body.Length} characters");

    return response.IsSuccessStatusCode ? 0 : 1;
}
catch (HttpRequestException exception)
{
    // display error message for failed HTTP request
    Console.Error.WriteLine($"Request failed: {exception.Message}");
    return 1;
}

enum ProxyMode
{
    Disabled = 0,
    Anonymous = 1,
    Authenticated = 2
}

sealed class NetworkEventListener : EventListener
{
    private static readonly string[] RelevantEventNames =
    [
        "Request",
        "Response",
        "Connect",
        "Proxy",
        "Auth",
        "Handshake",
        "Challenge"
    ];

    protected override void OnEventSourceCreated(EventSource eventSource)
    {
        if (eventSource.Name is "System.Net.Http" or "System.Net.Security")
        {
            EnableEvents(eventSource, EventLevel.Informational, EventKeywords.All);
        }
    }

    protected override void OnEventWritten(EventWrittenEventArgs eventData)
    {
        if (!RelevantEventNames.Any(
                term => eventData.EventName?.Contains(term, StringComparison.OrdinalIgnoreCase) == true))
        {
            return;
        }

        string details = eventData.Payload is null
            ? string.Empty
            : $" {string.Join(", ", eventData.Payload)}";
        Console.Error.WriteLine($"[{eventData.EventSource.Name}/{eventData.EventName}]{details}");
    }
}
