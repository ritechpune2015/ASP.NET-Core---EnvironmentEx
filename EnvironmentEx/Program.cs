var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();


if (app.Environment.IsDevelopment())
{
	app.MapGet("/", () => "Your Application is running in development environment!");
}
else if (app.Environment.IsProduction())
{
	app.MapGet("/", () => "Your Application is running in Production environment!");
}
else if (app.Environment.IsStaging())
{
	app.MapGet("/", () => "Your Application is running in Staging Environment!!");
}
else if (app.Environment.IsEnvironment("UAT"))
{
	app.MapGet("/", () => "Your Application is running in UAT Environment!!");
}



	app.Run();
