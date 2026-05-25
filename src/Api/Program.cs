using Database.Repositories;
using Model.Dtos;
using Model.Interfaces;
using Service.Customers;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Swagger reads API metadata and XML comments to generate interactive documentation.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

// The API project is the composition root. It wires service contracts to implementations.
builder.Services.AddSingleton<ICustomerRepository, InMemoryCustomerRepository>();
builder.Services.AddScoped<ICustomerService, CustomerService>();

var app = builder.Build();

// Swagger UI is enabled for this starter project so the endpoints can be explored quickly.
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Api Clean Architecture v1");
    options.RoutePrefix = "swagger";
});

app.MapGet("/", () => Results.Ok(new { Name = "Api Clean Architecture", Status = "Running" }))
    .WithName("GetApiStatus")
    .WithSummary("Returns API status.")
    .WithDescription("Use this endpoint to verify that the API application is running.")
    .Produces(StatusCodes.Status200OK);

app.MapGet("/api/customers", async (ICustomerService customers, CancellationToken cancellationToken) =>
{
    // Controllers or endpoints stay thin: they call services and translate results to HTTP.
    var result = await customers.GetAllAsync(cancellationToken);
    return Results.Ok(result);
})
    .WithName("GetCustomers")
    .WithSummary("Returns all customers.")
    .WithDescription("Gets customers through the service layer without exposing persistence details.")
    .Produces<IReadOnlyCollection<CustomerResponse>>(StatusCodes.Status200OK);

app.MapGet("/api/customers/{id:guid}", async (Guid id, ICustomerService customers, CancellationToken cancellationToken) =>
{
    var result = await customers.GetByIdAsync(id, cancellationToken);
    return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Errors);
})
    .WithName("GetCustomerById")
    .WithSummary("Returns a customer by id.")
    .WithDescription("Returns a customer when the id exists; otherwise returns a 404 response.")
    .Produces<CustomerResponse>(StatusCodes.Status200OK)
    .Produces<IReadOnlyCollection<string>>(StatusCodes.Status404NotFound);

app.MapPost("/api/customers", async (CreateCustomerRequest request, ICustomerService customers, CancellationToken cancellationToken) =>
{
    var result = await customers.CreateAsync(request, cancellationToken);
    return result.IsSuccess ? Results.Created($"/api/customers/{result.Value!.Id}", result.Value) : Results.BadRequest(result.Errors);
})
    .WithName("CreateCustomer")
    .WithSummary("Creates a customer.")
    .WithDescription("Validates the request in the service layer, stores the customer, and returns the created resource.")
    .Accepts<CreateCustomerRequest>("application/json")
    .Produces<CustomerResponse>(StatusCodes.Status201Created)
    .Produces<IReadOnlyCollection<string>>(StatusCodes.Status400BadRequest);

app.Run();

public partial class Program;
