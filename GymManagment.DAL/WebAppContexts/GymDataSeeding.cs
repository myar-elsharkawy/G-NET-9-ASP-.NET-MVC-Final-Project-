using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using WebApp_MVC01.Models;
using WebApp_MVC01.WebAppContexts;

namespace GymManagment.DAL.WebAppContexts
{
    // static => helper , utility
    public static class GymDataSeeding
    {
        public static async Task SeedAsync(AppDbContext dbContext , string seedFolderPath , ILogger logger)
        {
            // Get Data fron JSON
            // check if table : plans has data or not
            try { 
            if (!await dbContext.Plans.AnyAsync())
            {
                // if yes seed
                // generic method for any Model
                var plans = LoadDataFromJsonFile<Plan>(seedFolderPath , "plans.json");
                if (plans.Any()) { 
                    dbContext.Plans.AddRange(plans);
                    logger.LogInformation($"Plans Seed with = {plans.Count()}");
                }
                if (dbContext.ChangeTracker.HasChanges()) { await dbContext.SaveChangesAsync(); }
                else { logger.LogInformation("Plans Already Seeded"); }
            }          
            }
            catch (Exception EX) {
                logger.LogInformation("seeding failed");
                throw;
            }
        }

        public static List<T> LoadDataFromJsonFile<T>(string folderPath, string fileName)
        {
            // File Path
            var filePath = Path.Combine(folderPath, fileName);
            if (!File.Exists(filePath))
            {
                //throw new FileNotFoundException("Not Found");
                throw new FileNotFoundException($"File not found: {filePath}");
            }

            // read data from json
            var data = File.ReadAllText(filePath);

            // option => ignore to case senstive
            var option = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };

            // json -> list
            return JsonSerializer.Deserialize<List<T>>(data, option) ?? [];
        }
    }
}
