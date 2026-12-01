using System.Net;

ProxyMode proxyMode = ProxyMode.Authenticated;
if (args.Length > 0)
{
    if (args is not ["--proxy-mode", var value] || !int.TryParse(value, out int proxyModeValue))
    {
        Console.Error.WriteLine("Usage: MinimalProxyDemo [--proxy-mode <integer>]");
        return 2;
    }

    proxyMode = proxyModeValue switch
    {
        0 => ProxyMode.Disabled,
        1 => ProxyMode.Anonymous,
        _ => ProxyMode.Authenticated
    };
}

const string targetUrl = "https://www.tsv-heumaden.de";

using var handler = new HttpClientHandler
{
    UseProxy = proxyMode != ProxyMode.Disabled,
    DefaultProxyCredentials = proxyMode is ProxyMode.Disabled or ProxyMode.Anonymous
        ? null
        : CredentialCache.DefaultNetworkCredentials
};
using var client = new HttpClient(handler);

try
{
    using HttpResponseMessage response = await client.GetAsync(targetUrl);
    string body = await response.Content.ReadAsStringAsync();

    Console.WriteLine($"GET {targetUrl}");
    Console.WriteLine($"Status: {(int)response.StatusCode} {response.ReasonPhrase}");
    Console.WriteLine($"Response length: {body.Length} characters");

    return response.IsSuccessStatusCode ? 0 : 1;
}
catch (HttpRequestException exception)
{
    Console.Error.WriteLine($"Request failed: {exception.Message}");
    return 1;
}

enum ProxyMode
{
    Disabled = 0,
    Anonymous = 1,
    Authenticated = 2
}
