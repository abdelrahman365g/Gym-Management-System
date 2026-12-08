using System.Text.Json;
using System.Text.Json.Serialization;
using GymManagementSystem.Context;
using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.DataSeeding;

public static class GymDataSeeding
{
    public static async Task SeedAsync(GymDbContext context, string filesPath, ILogger logger,  CancellationToken token = default)
    {
        try
        {
            if (!await context.Plans.AnyAsync(token))
            {
                var plans = LoadDataFromJson<Plan>("plans.json", filesPath);
                if(plans.Count > 0)
                {
                    context.Plans.AddRange(plans);
                    logger.LogInformation("Seeded {Count} plans.", plans.Count);
                }
            }
            if(context.ChangeTracker.HasChanges())
            {
                await context.SaveChangesAsync(token);
            }
        }
        catch (Exception e)
        {
            logger.LogError(e, "An error occurred while seeding Plans data.");
            Console.WriteLine(e);
            throw;
        }
    }
    
    private static List<T> LoadDataFromJson<T>(string fileName, string filesPath)
    {
        var filePath = Path.Combine(filesPath, fileName);
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"The file '{fileName}' was not found in the '{filesPath}' directory.");
        }

        var jsonData = File.ReadAllText(filePath);
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
        };
        options.Converters.Add(new JsonStringEnumConverter());
        return JsonSerializer.Deserialize<List<T>>(jsonData, options) ?? [];
    }
}