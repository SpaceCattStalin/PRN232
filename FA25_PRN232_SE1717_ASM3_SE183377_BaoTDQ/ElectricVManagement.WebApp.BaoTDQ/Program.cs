using ElectricVManagement.WebApp.BaoTDQ;
using Grpc.Net.Client.Web;
using ElectricVManagement.WebApp.BaoTDQ.Protos;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Grpc.Net.Client;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

//builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });


builder.Services.AddScoped(services =>
{
    var backendUrl = "https://localhost:7218";

    var channel = GrpcChannel.ForAddress(backendUrl, new GrpcChannelOptions
    {
        HttpHandler = new GrpcWebHandler(new HttpClientHandler())
    });

    return new CustomersBaoTdqGRPC.CustomersBaoTdqGRPCClient(channel);
});

await builder.Build().RunAsync();
