This is a minimal demo how to use dotnet (core) behind a proxy server that might require proxy authentication.
It will rely on the default proxy settings to discover the proxy server URL and port
- on Windows these are the Windows system proxy settings which support PAC URL and DNS/DHCP proxy discovery
- since dotnet core the environment variables http_proxy and HTTPS_PROXY will be evaluated and overwrite the Windows proxy settings
- if one uses a local proxy like PX (HTTPS_PROXY=http://127.0.0.1:3128), which injects proxy authentication, then activating proxy authentication in the dotnet code is optional. Else it is mandatory. 
