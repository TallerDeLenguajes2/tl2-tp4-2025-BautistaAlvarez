var builder = WebApplication.CreateBuilder(args);
//----------------activar Swagger---------------------
//1) En la terminal poner dotnet add packageSwashbuckle.AspNetCore 
//2) Agregar ----- builder.Services.AddSwaggerGen(); -----
//3) Agregar esto en el pipeline 
/*
app.UseSwaggerUI(c =>
{
    app.UseSwaggerUI(c =>
        {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Mi API v1"); // ruta del documento OpenAPI
        c.RoutePrefix= string.Empty; // configura para que, si navegamos la raíz podamos ver la UI de swagger
        });
*/
//4) Agregar esto al csproject del proyecto "tl2-tp4-2025-BautistaAlvarez.csproj", los propertygroup no iria solo generate y nowarn
/*
    <PropertyGroup>
      <GenerateDocumentationFile>true</GenerateDocumentationFile>
      <NoWarn>$(NoWarn);1591</NoWarn>
    </PropertyGroup>
*/
//----------------activar Swagger---------------------
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
//2)
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    //3) Agregar
    app.UseSwaggerUI(c =>
        {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Mi API v1"); // ruta del documento OpenAPI
        c.RoutePrefix= string.Empty; // configura para que, si navegamos la raíz podamos ver la UI de swagger
        });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
