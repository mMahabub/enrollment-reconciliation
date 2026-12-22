var builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("api", "../EnrollmentReconciliation.Api/EnrollmentReconciliation.Api.csproj")
    .WithHttpHealthCheck("/health");

builder.Build().Run();
