using Application.Orders.Commands;
using Application.Orders.Queries;
using Infrastructure.DependencyInjection;
using Infrastructure.Persistence;
using MediatR;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreateOrderCommand).Assembly));
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin());
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await DbInitializer.InitializeAsync(db);
}

app.UseSwagger();
app.UseSwaggerUI();
app.UseCors();

app.MapPost("/api/orders", async (IMediator mediator, CreateOrderCommand command) =>
{
    var id = await mediator.Send(command);
    return Results.Ok(id);
});

app.MapGet("/api/orders/{id:guid}", async (IMediator mediator, Guid id) =>
{
    var order = await mediator.Send(new GetOrderQuery(id));
    return order is null ? Results.NotFound() : Results.Ok(order);
});

app.Run();
