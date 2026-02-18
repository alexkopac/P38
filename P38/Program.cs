using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using P38.Data;
using P38.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IFileStorage, FileStorage>();


//DB
builder.Services.AddDbContext<DataBase>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddAutoMapper(typeof(P38.Mapping.MappingProfile).Assembly);

builder.Services.Configure<ApiBehaviorOptions>(o =>
{
    o.InvalidModelStateResponseFactory = ctx =>
    {
        var problem = new ValidationProblemDetails(ctx.ModelState)
        {
            Title = "Validation failed",
            Status = StatusCodes.Status400BadRequest,
            Type = "https:statues.com/400",
            Instance = ctx.HttpContext.Request.Path
        };
        problem.Extensions["traceId"] = ctx.HttpContext.TraceIdentifier;
        return new BadRequestObjectResult(problem);

    };
});

var app = builder.Build();

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var ex = context.Features.Get<IExceptionHandlerFeature>()?.Error;
        var status = ex switch
        {
            ArgumentNullException => StatusCodes.Status400BadRequest,
            ArgumentException => StatusCodes.Status400BadRequest,
            InvalidCastException => StatusCodes.Status400BadRequest,
            _ => StatusCodes.Status500InternalServerError

        };
        context.Response.StatusCode = status;
        var problem = new ProblemDetails
        {
            Title = status switch
            {
                400 => "Bad request",
                404 => "Not found",
                409 => "Conflict",
                _ => "Server error"
            },
            Status = status,
            Type = "https:statues.com/400",
            Instance = context.Request.Path,
            Detail = app.Environment.IsDevelopment() ? ex.Message : null
        };
        problem.Extensions["traceId"]= context.TraceIdentifier;

        await Results.Problem(problem).ExecuteAsync(context);
    });
});
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.UseStaticFiles();

app.Run();
