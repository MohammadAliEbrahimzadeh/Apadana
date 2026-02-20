using Apadana.Application.Interfaces;
using Apadana.Application.Services;
using Keycloak.Net;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);



builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<KeycloakService>();

builder.Services.AddControllers();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Apadana", Version = "v1" });

    c.CustomSchemaIds(type => type.FullName);

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
});

builder.Services.AddSingleton<KeycloakClient>(sp =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    var section = config.GetSection("Keycloak");

    var url = section["Url"] ?? "http://localhost:8080";
    var secret = section["ClientSecret"] ?? throw new InvalidOperationException("Keycloak:ClientSecret is required");

    var options = new KeycloakOptions(
        prefix: "",                          // ← Change this to empty string (no /auth/)
        adminClientId: section["AdminClientId"] ?? "Apadana-Api",
        authenticationRealm: "Apadana"
    );

    return new KeycloakClient(url, clientSecret: secret, options);
});



var app = builder.Build();

// Add these two lines in this order (before UseAuthorization / MapControllers is common & safe)
app.UseSwagger();
app.UseSwaggerUI();  // ← this enables the UI

// Optional: customize the UI if needed (but even without options it works)
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Apadana v1");
    // c.RoutePrefix = "swagger";  // this is already the default
    // c.InjectStylesheet("/custom.css");  // if you ever want custom styling
});

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
