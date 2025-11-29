using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using ShoppingMartAPI.Data;
using ShoppingMartAPI.Services;
using ShoppingMartAPI.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Add DbContext
builder.Services.AddDbContext<ShoppingMartDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add custom services
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IOrderService, OrderService>();

// Add JWT Authentication
var jwtSecretKey = builder.Configuration["Jwt:SecretKey"] ?? throw new InvalidOperationException("JWT secret key not found");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecretKey)),
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:3000", "http://localhost:5173") // React dev servers
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo 
    { 
        Title = "Shopping Mart API", 
        Version = "v1",
        Description = "Secure Online Shopping Mart API with Password-Protected DLL"
    });
    
    // Add JWT Authentication to Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
// Enable Swagger in all environments for testing
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Shopping Mart API v1");
    c.RoutePrefix = string.Empty; // Serve Swagger UI at root
});

app.UseHttpsRedirection();

app.UseCors("AllowFrontend");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Ensure database is created and seed data
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ShoppingMartDbContext>();
    try
    {
        context.Database.EnsureCreated();
        
        // Seed admin user if not exists
        if (!context.Users.Any(u => u.Email == "admin@shop.com"))
        {
            context.Users.Add(new ShoppingMartAPI.Models.User
            {
                Username = "admin",
                Email = "admin@shop.com",
                HashedPassword = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                Role = "admin"
            });
            context.SaveChanges();
        }
        
        // Seed products if not exists
        if (!context.Products.Any())
        {
            var products = new List<ShoppingMartAPI.Models.Product>
            {
                new() { Name = "Gaming Laptop", Description = "High-performance laptop with RTX 4060 GPU", Price = 1299.99m, Stock = 15, Category = "Electronics", ImageUrl = "https://images.unsplash.com/photo-1603302576837-37561b2e2302?w=400" },
                new() { Name = "Wireless Mouse", Description = "Ergonomic wireless mouse with RGB lighting", Price = 29.99m, Stock = 50, Category = "Electronics", ImageUrl = "https://images.unsplash.com/photo-1527864550417-7fd91fc51a46?w=400" },
                new() { Name = "Mechanical Keyboard", Description = "RGB mechanical keyboard with Cherry MX switches", Price = 89.99m, Stock = 30, Category = "Electronics", ImageUrl = "https://images.unsplash.com/photo-1587829741301-dc798b83add3?w=400" },
                new() { Name = "4K Monitor", Description = "27-inch 4K UHD monitor with HDR support", Price = 399.99m, Stock = 20, Category = "Electronics", ImageUrl = "https://images.unsplash.com/photo-1527443224154-c4a3942d3acf?w=400" },
                new() { Name = "USB-C Hub", Description = "7-in-1 USB-C hub with multiple ports", Price = 49.99m, Stock = 40, Category = "Accessories", ImageUrl = "https://images.unsplash.com/photo-1625948515291-69613efd103f?w=400" },
                new() { Name = "Wireless Headphones", Description = "Noise-cancelling over-ear headphones", Price = 199.99m, Stock = 25, Category = "Electronics", ImageUrl = "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=400" },
                new() { Name = "Smartphone", Description = "Latest flagship smartphone with 5G", Price = 799.99m, Stock = 35, Category = "Electronics", ImageUrl = "https://images.unsplash.com/photo-1511707171634-5f897ff02aa9?w=400" },
                new() { Name = "Tablet", Description = "10-inch tablet with stylus support", Price = 449.99m, Stock = 18, Category = "Electronics", ImageUrl = "https://images.unsplash.com/photo-1561154464-82e9adf32764?w=400" },
                new() { Name = "Smart Watch", Description = "Fitness tracking smartwatch with GPS", Price = 249.99m, Stock = 45, Category = "Electronics", ImageUrl = "https://images.unsplash.com/photo-1523275335684-37898b6baf30?w=400" },
                new() { Name = "External SSD", Description = "1TB portable SSD with USB 3.2", Price = 129.99m, Stock = 60, Category = "Storage", ImageUrl = "https://images.unsplash.com/photo-1531492746076-161ca9bcad58?w=400" }
            };
            context.Products.AddRange(products);
            context.SaveChanges();
        }
    }
    catch (Exception ex)
    {
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred creating the database.");
    }
}

app.Run();
