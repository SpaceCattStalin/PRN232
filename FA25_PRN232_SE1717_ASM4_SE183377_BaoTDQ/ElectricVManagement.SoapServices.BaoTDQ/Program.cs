using ElectricVManagement.Services.BaoTDQ;
using ElectricVManagement.Services.BaoTDQ.Interfaces;
using ElectricVManagement.SoapServices.BaoTDQ.SoapServices;
using SoapCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddScoped<IServiceProviders, ServiceProviders>();
builder.Services.AddScoped<ICustomersBaoTDQSoapService, CustomersBaoTDQSoapService>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSoapCore();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseRouting();


app.UseHttpsRedirection();

app.UseAuthorization();

app.UseSoapEndpoint<ICustomersBaoTDQSoapService>("/CustomerBaoTDQSoapService.asmx", new SoapEncoderOptions());

app.MapControllers();

app.Run();
