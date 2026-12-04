using CommerceApp.Contracts.Carts;
using CommerceApp.Contracts.Products;
using CommerceApp.Data;
using CommerceApp.Services.Products;
using Microsoft.EntityFrameworkCore;
using CommerceApp.Services.Carts;
using CommerceApp.Contracts.Orders;
using CommerceApp.Services.Orders;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi;
using CommerceApp.Models;
using CommerceApp.Data.Seed;
using CommerceApp.DTOs.Auth;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

// Swagger configuration
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "Opaque",
        In = ParameterLocation.Header,
        Description = "Enter your access token."
    });

    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });
});

// DbContext configuration
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(
        connectionString,
        ServerVersion.AutoDetect(connectionString)
    ));

builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IOrdersService, OrderService>();
builder.Services.AddIdentityApiEndpoints<ApplicationUser>(
    
    options =>
    {
        //User configuration
        options.User.RequireUniqueEmail = true;

        //password configuration
        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireNonAlphanumeric = true;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddAuthorization();

var app = builder.Build();

//seed roles
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    await RoleSeeder.SeedRolesAsync(roleManager);
}

//authentication and authorization endpoint
app.MapPost("/api/auth/register", async(
    RegisterDto dto, 
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole> RoleManager,
    ApplicationDbContext db)=>
{
    //Basic validation
    if(string.IsNullOrWhiteSpace(dto.FullName) ||
        string.IsNullOrWhiteSpace(dto.Email) ||
        string.IsNullOrWhiteSpace(dto.PhoneNumber) ||
        string.IsNullOrWhiteSpace(dto.Password))
    {
        return Results.BadRequest(new
        {
           message = "please provide all required registration details." 
        });
    }

    if(dto.Password != dto.ConfirmPassword)
    {
        return Results.BadRequest(new
        {
           message = "Passwords do not match" 
        });
    }

    if(dto.Address == null ||
        string.IsNullOrWhiteSpace(dto.Address.AddressLine1) ||
        string.IsNullOrWhiteSpace(dto.Address.City) ||
        string.IsNullOrWhiteSpace(dto.Address.County) ||
        string.IsNullOrWhiteSpace(dto.Address.Country))
    {
        return Results.BadRequest(new
        {
            message = "Please provide a valid address. "
        });
    }

    //create the application user
    var user = new ApplicationUser
    {
        UserName = dto.Email.Trim(),
        Email = dto.Email.Trim(),
        FullName = dto.FullName.Trim(),
        PhoneNumber = dto.FullName.Trim()
    };

    await using var transaction = await db.Database.BeginTransactionAsync();
    var result = await userManager.CreateAsync(user, dto.Password);

    if(!result.Succeeded)
    {
        return Results.BadRequest(new
        {
            errors = result.Errors.Select(e => e.Description)
        });
    }

    //Assign the customer role
    if(!await RoleManager.RoleExistsAsync("Customer"))
    {
        await transaction.RollbackAsync();

        return Results.Problem("Customer role has not been configured.",
        statusCode: StatusCodes.Status500InternalServerError);
    }

    var roleResult = await userManager.AddToRoleAsync(user, "Customer");
    if(!roleResult.Succeeded)
    {
        await transaction.RollbackAsync();

        return Results.BadRequest(new
        {
            errors = roleResult.Errors.Select(e =>e.Description)
        });
    }

    //save the user's initial address
    var address = new UserAddress
    {
        UserId = user.Id,
        AddressLine1 = dto.Address.AddressLine1.Trim(),
        AddressLine2 = dto.Address.AddressLIne2?.Trim(),
        City = dto.Address.City.Trim(),
        County = dto.Address.County.Trim(),
        PostalCode = dto.Address.PostalCode?.Trim(),
        Country = dto.Address.Country.Trim(),
        IsDefault = true
    };
    
    db.UserAddresses.Add(address);
    await db.SaveChangesAsync();
    await transaction.CommitAsync();

    return Results.Created(
        $"/api/auth/register/{user.Id}",
        new
        {
            message = "Registration successful.",
            userId = user.Id,
            email = user.Email
        });
})
.AllowAnonymous();



// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapIdentityApi<ApplicationUser>();

app.UseCors("AngularPolicy");

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
