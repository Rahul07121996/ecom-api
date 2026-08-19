using EcomAPI.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();



builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactPolicy", policy =>
    {
        policy
            .WithOrigins(
            "http://localhost:3000",
             "http://localhost:5173",
            "https://purple-ground-0df8fc100.7.azurestaticapps.net"
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});


var app = builder.Build();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
   
//}

app.UseSwagger();
app.UseSwaggerUI();
// app.UseHttpsRedirection(); // Disabled for local Docker dev — no HTTPS inside container

app.UseCors("ReactPolicy");

app.UseAuthorization();

app.MapControllers();

app.Run();
