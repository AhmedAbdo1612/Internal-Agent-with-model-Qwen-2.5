using Api_Internal_Agent.Common.AI;
using Api_Internal_Agent.Common.AI.AITools;
using Api_Internal_Agent.Common.Data;
using Api_Internal_Agent.Common.Interfaces;
using Api_Internal_Agent.Common.Settings;
using Api_Internal_Agent.Features.AgentChat;
using Api_Internal_Agent.Features.Booking;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});
builder.Services.AddDbContext<ApplicationDbContext>(opt =>
    opt.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.Configure<LlamaServerOptions>(
    builder.Configuration.GetSection(LlamaServerOptions.SectionName));
builder.Services.AddScoped<AgentFactory>();

builder.Services.AddScoped<IAgentTool, SearchServicesTool>();
builder.Services.AddScoped<IAgentTool, BookServiceTool>();
builder.Services.AddScoped<IAgentTool, InquireBookingTool>();

builder.Services.AddScoped<ChatHandler>();

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await DatabaseSeeder.SeedAsync(db);
}
app.UseCors();
app.UseDefaultFiles(); 
app.UseStaticFiles();
app.UseHttpsRedirection();
app.MapChatEndpoint();
app.MapConfirmBookingEndpoint();

app.Run();

