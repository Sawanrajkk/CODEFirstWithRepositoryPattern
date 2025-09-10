using Microsoft.EntityFrameworkCore;
using WebAPIRepo.Data;
using WebAPIRepo.Controllers;
using WebAPIRepo.Repos;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddScoped<ICustomerRepo, CustomerRepo>();
builder.Services.AddControllers();
builder.Services.AddDbContext<CustomerDbContext>
    (options=>options.UseSqlServer(builder.Configuration.GetConnectionString("CustomerConStr")));
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();


app.Run();
