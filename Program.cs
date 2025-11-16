using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MiProyecto.Repositorios; 

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();


builder.Services.AddScoped<ProductoRepository>();
builder.Services.AddScoped<PresupuestoRepository>();


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(); 



var app = builder.Build();




if (app.Environment.IsDevelopment())
{

    app.UseSwagger();

    app.UseSwaggerUI();
}

app.UseHttpsRedirection();


app.UseRouting(); 

app.UseAuthorization();


app.MapControllers(); 

app.Run();