using cc.falaqfood.api.Data;
using cc.falaqfood.api.Hubs;
using cc.falaqfood.api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSignalR();

// in-memory store just for the prototype..
builder.Services.AddSingleton<InMemoryStore>();

builder.Services.AddScoped<IAgentService, AgentService>();
builder.Services.AddScoped<ICrmService, CrmService>();      // mocked CRM
builder.Services.AddScoped<ICallService, CallService>();

// these are mocking only, later we will add real telephony service
builder.Services.AddSingleton<ITelephonyService, TelephonyService>();
builder.Services.AddSingleton<ICallEventPublisher, LoggingCallEventPublisher>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularDev", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAngularDev");
app.UseAuthorization();
app.UseDefaultFiles();  
app.UseStaticFiles();
app.MapControllers();
app.MapHub<PresenceHub>("/hubs/presence");

app.Run();