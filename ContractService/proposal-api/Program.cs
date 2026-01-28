using Application;
using Infra.Data;
using Infra.Data.Context;
using Infra.RabbitMqProducer;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddPostgreSqlDatabase(builder.Configuration);
builder.Services.ApplicationService();
builder.Services.AddRabbitMQService(builder.Configuration);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ProposalContext>();
    dbContext.Database.Migrate();
}

app.UseSwagger();
app.UseSwaggerUI(op =>
{
    op.SwaggerEndpoint("/swagger/v1/swagger.json", "ProposalService Api");
});

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
