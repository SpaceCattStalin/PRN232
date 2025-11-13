using ElectricVManagement.GrpcService.BaoTDQ.Services;
using ElectricVManagement.Services.BaoTDQ;
using ElectricVManagement.Services.BaoTDQ.Interface;
using ElectricVManagement.Services.BaoTDQ.Interfaces;
using ElectricVManagement.Services.BaoTDQ.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddGrpc();
builder.Services.AddScoped<IServiceProviders, ServiceProviders>();
builder.Services.AddScoped<ICustomerBaoTdqService, CustomerBaoTdqService>();
//builder.Services.AddScoped<SalesConsultantService>();
builder.Services.AddCors(o =>
{
    o.AddPolicy("AllowBlazor", p =>
    {
        p.WithOrigins("https://localhost:7033")
         .AllowAnyMethod()
         .AllowAnyHeader()
         .WithExposedHeaders("Grpc-Status", "Grpc-Message", "Grpc-Encoding", "Grpc-Accept-Encoding");
    });
});

var app = builder.Build();
app.UseGrpcWeb();

// Configure the HTTP request pipeline.
app.UseCors();

app.MapGrpcService<GreeterService>();
app.MapGrpcService<CustomersBaoTdqGRPCService>().EnableGrpcWeb().RequireCors("AllowBlazor"); ;
app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client. To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909");


app.Run();
