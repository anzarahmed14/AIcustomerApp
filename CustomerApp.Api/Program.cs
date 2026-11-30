using CustomerApp.Api.Exceptions;
using CustomerApp.Application.Common.Behaviors;
using CustomerApp.Application.Features.Customers.Commands.CreateCustomer;
using CustomerApp.Application.Features.Product.Commands.CreateProduct;
using CustomerApp.Application.Interfaces;
using CustomerApp.Infrastructure.Data;
using CustomerApp.Infrastructure.Repositories;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using CustomerApp.AI;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<CustomerDbContext>(options =>
{
    options.UseSqlServer(connectionString, b => b.MigrationsAssembly("CustomerApp.Api"));
});
builder.Services.AddControllers();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrderDetailRepository, OrderDetailRepository>();
builder.Services.AddScoped<IPaymentMethodRepository, PaymentMethodRepository>();

builder.Services.AddValidatorsFromAssemblyContaining<CreateProductCommand>();

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssemblyContaining<CreateProductCommand>();

    cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
});

builder.Services.AddExceptionHandler<ValidationExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddCustomerAppAI(builder.Configuration);

var app = builder.Build();
app.UseExceptionHandler();
// Configure the HTTP request pipeline.

app.UseAuthorization();

app.MapControllers();

app.Run();
