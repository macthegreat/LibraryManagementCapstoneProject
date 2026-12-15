using Library.Api.Services.BookServices;
using Microsoft.AspNetCore.Mvc;
using Library.Api.DTOs.BookDto;
using Library.Api.Models;
using Library.Api.Services.BookServices;
using Library.Api.Services.MemberServices;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


// Add services to the container.

builder.Services.AddControllers();

//service registrations

builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<IMemberService , MemberService>();


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
