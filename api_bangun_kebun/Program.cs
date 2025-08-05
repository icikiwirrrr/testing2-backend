var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Add CORS policy to allow frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins(
                "http://localhost:4200", // Untuk Flutter di emulator/simulator
                "http://192.168.1.95:4200", // Untuk perangkat di jaringan lokal
                "https://3e1a5d38e275.ngrok-free.app" // Untuk ngrok
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// Add IConfiguration for accessing connection string and Cloudinary
builder.Services.AddSingleton<IConfiguration>(builder.Configuration);

// Add Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// app.UseHttpsRedirection(); // Dinonaktifkan untuk menghindari masalah HTTPS
app.UseCors("AllowFrontend");
app.UseAuthorization();
app.MapControllers();

// Configure to listen on specific IP and port
app.Urls.Add("http://192.168.1.95:7203");
app.Urls.Add("http://localhost:7203");
// app.Urls.Add("https://localhost:7203"); // Dinonaktifkan untuk pengujian

app.Run();