using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Dignus.Data
{
    /// <summary>
    /// Design-time factory for creating DignusContextNew instances during EF migrations.
    /// It automatically locates the correct appsettings.json from the startup project (Recruiter or Candidate).
    /// </summary>
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<DignusContextNew>
    {
        public DignusContextNew CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<DignusContextNew>();

            var currentDir = Directory.GetCurrentDirectory();
            string backendProjectPath;

            if (Directory.Exists(Path.Combine(currentDir, "..", "Dignus.Recruiter.Back")))
                backendProjectPath = Path.Combine(currentDir, "..", "Dignus.Recruiter.Back");
            else if (Directory.Exists(Path.Combine(currentDir, "..", "Dignus.Candidate.Back")))
                backendProjectPath = Path.Combine(currentDir, "..", "Dignus.Candidate.Back");
            else
                throw new DirectoryNotFoundException(
                    "Nenhum projeto backend encontrado (Recruiter.Back ou Candidate.Back)."
                );

            var configuration = new ConfigurationBuilder()
                .SetBasePath(backendProjectPath)
                .AddJsonFile("appsettings.json", optional: false)
                .AddJsonFile("appsettings.Development.json", optional: true)
                .Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection");

            if (string.IsNullOrEmpty(connectionString))
                throw new InvalidOperationException(
                    $" Connection string 'DefaultConnection' não encontrada em {backendProjectPath}"
                );

            optionsBuilder.UseNpgsql(connectionString);

            return new DignusContextNew(optionsBuilder.Options);
        }
    }
}
