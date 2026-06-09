using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Http.HttpResults;
using MusicalApi.Aplication.Services;
using MusicalApi.Domain.Entities;
using MusicalApi.Domain.Interfaces;
using MusicalApi.Api.Controllers;
using MusicalApi.Infrastructure.Repositories;

var builder = WebApplication.CreateSlimBuilder(args);

 builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.TypeInfoResolverChain.Insert(0, AppJsonSerializerContext.Default);
}); 

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddScoped<UserController>();
builder.Services.AddScoped<UserServices>();
builder.Services.AddScoped<IUserRepository, UserRepository>(); 

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}


app.MapGet("/",()=>"Bienvenido a la API Musical");

app.MapGet("/users", (UserController userController) =>
{
    return userController.GetAllUsersAsync();   
}).WithName("GetAllUsers").WithTags("Users");

app.Run();

 public record Todo(int Id, string? Title, DateOnly? DueBy = null, bool IsComplete = false);

[JsonSerializable(typeof(Todo[]))]
[JsonSerializable(typeof(User))]
[JsonSerializable(typeof(List<User>))]
[JsonSerializable(typeof(Role))]
internal partial class AppJsonSerializerContext : JsonSerializerContext
{

} 
