using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.SemanticKernel; // Brings in core SK abstractions if needed
using Npgsql;

namespace Sample_AI_Learning
{
    public static class VectorDbConfigurationExtensions
    {
        public static IServiceCollection ConfigureVectorDatabase(this IServiceCollection services, IConfiguration configuration)
        {
            string connectionString = configuration.GetConnectionString("PostgresConnection")
                ?? throw new InvalidOperationException("PostgreSQL connection string 'PostgresConnection' not found.");

            // 1. Build the PostgreSQL data source and explicitly enable the Vector extension
            var dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);
            dataSourceBuilder.UseVector();
            var dataSource = dataSourceBuilder.Build();

            // 2. Register the NpgsqlDataSource as a singleton
            services.AddSingleton<NpgsqlDataSource>(dataSource);

            // 3. Register the Postgres Vector Store natively.
            // This extension method automatically resolves the registered NpgsqlDataSource.
            services.AddPostgresVectorStore();

            return services;
        }
    }
}