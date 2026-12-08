using GymManagmentSystem.Context;
using GymManagmentSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MVC04.DataSeeding
{



    public static class GymDataSeeding
    {
        public static async Task SeedAsync(GymDBContext dBContext, string seedfilespath, ILogger logger, CancellationToken ct = default)
        {
            try
            {
                if (!await dBContext.Plans.AnyAsync(ct))
                {
                    var plans = LoadDataFromJsonFile<Plan>("Plans.Json", seedfilespath);
                    if (plans.Count > 0)
                    {
                        dBContext.Plans.AddRange(plans);
                        logger.LogInformation("Seeded{count} plans.", plans.Count);
                    }
                }
                if (dBContext.ChangeTracker.HasChanges())
                {
                    await dBContext.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Gym data seeding fail.");
                throw;
            }
        }
        private static List<T> LoadDataFromJsonFile<T>(string FileName, string FolderName)
        {
            var FilePath = Path.Combine(FolderName, FileName);//Files/Plans.json.
            if (!File.Exists(FilePath))
                throw new FileNotFoundException($"Seed data file not found:{FileName}");
            var data = File.ReadAllText(FilePath);//read file data string
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
            };
            options.Converters.Add(new JsonStringEnumConverter());
            return JsonSerializer.Deserialize<List<T>>(data, options) ?? [];
        }

    }
}

