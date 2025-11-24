using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using BelanjaYukAPI.Data;
using BelanjaYukAPI.Models;

namespace BelanjaYukAPI.Helpers
{
    public static class IdGenerator
    {
        public static async Task<string> GenerateIdAsync(ApplicationDbContext context, string prefix, string tableName, string idColumn)
        {
            Console.WriteLine($"=== IdGenerator DEBUG ===");
            Console.WriteLine($"  Prefix: {prefix}");
            Console.WriteLine($"  TableName: {tableName}");
            Console.WriteLine($"  IdColumn: {idColumn}");

            try
            {
                string lastId = null;

                switch (tableName)
                {
                    case "MsUser":
                        lastId = await context.MsUsers
                            .AsNoTracking() 
                            .OrderByDescending(x => x.IdUser)
                            .Select(x => x.IdUser)
                            .FirstOrDefaultAsync();
                        break;

                    case "MsUserPassword":
                        lastId = await context.MsUserPasswords
                            .AsNoTracking() 
                            .OrderByDescending(x => x.IdUserPassword)
                            .Select(x => x.IdUserPassword)
                            .FirstOrDefaultAsync();
                        break;

                    case "TrHomeAddress":
                        lastId = await context.TrHomeAddresses
                            .AsNoTracking() 
                            .OrderByDescending(x => x.IdHomeAddress)
                            .Select(x => x.IdHomeAddress)
                            .FirstOrDefaultAsync();
                        break;

                    case "LtCategory":
                        lastId = await context.LtCategories
                            .AsNoTracking() 
                            .OrderByDescending(x => x.IdCategory)
                            .Select(x => x.IdCategory)
                            .FirstOrDefaultAsync();
                        break;

                    case "MsProduct":
                        lastId = await context.MsProducts
                            .AsNoTracking() 
                            .OrderByDescending(x => x.IdProduct)
                            .Select(x => x.IdProduct)
                            .FirstOrDefaultAsync();
                        break;

                    case "TrBuyerCart":
                        lastId = await context.TrBuyerCarts
                            .AsNoTracking()
                            .OrderByDescending(x => x.IdBuyerCart)
                            .Select(x => x.IdBuyerCart)
                            .FirstOrDefaultAsync();
                        break;

                    case "TrBuyerTransaction":
                        lastId = await context.TrBuyerTransactions
                            .AsNoTracking() 
                            .OrderByDescending(x => x.IdBuyerTransaction)
                            .Select(x => x.IdBuyerTransaction)
                            .FirstOrDefaultAsync();
                        break;

                    case "TrBuyerTransactionDetail":
                        lastId = await context.TrBuyerTransactionDetails
                            .AsNoTracking()
                            .OrderByDescending(x => x.IdBuyerTransactionDetail)
                            .Select(x => x.IdBuyerTransactionDetail)
                            .FirstOrDefaultAsync();
                        break;

                    case "MsUserSeller":
                        lastId = await context.MsUserSellers
                            .AsNoTracking() 
                            .OrderByDescending(x => x.IdUserSeller)
                            .Select(x => x.IdUserSeller)
                            .FirstOrDefaultAsync();
                        break;

                    case "TrProductImages":
                        lastId = await context.TrProductImages
                            .AsNoTracking()
                            .OrderByDescending(x => x.IdProductImages)
                            .Select(x => x.IdProductImages)
                            .FirstOrDefaultAsync();
                        break;

                    default:
                        throw new ArgumentException($"Table {tableName} tidak didukung di IdGenerator");
                }

                Console.WriteLine($"  LastId from DB: {lastId ?? "NULL"}");

                int nextNumber = 1;

                if (!string.IsNullOrEmpty(lastId) && lastId.StartsWith(prefix))
                {
                    var numberPart = lastId.Substring(prefix.Length);
                    Console.WriteLine($"  Number part: {numberPart}");

                    if (int.TryParse(numberPart, out int parsed))
                    {
                        nextNumber = parsed + 1;
                        Console.WriteLine($"  Parsed successfully: {parsed}, Next: {nextNumber}");
                    }
                    else
                    {
                        Console.WriteLine($"  Failed to parse number part: {numberPart}");
                    }
                }
                else
                {
                    Console.WriteLine($"  LastId is empty or doesn't start with prefix, using nextNumber = 1");
                }

                var generatedId = $"{prefix}{nextNumber:D3}";
                Console.WriteLine($"  Generated ID: {generatedId}");
                Console.WriteLine($"=== IdGenerator END ===");

                return generatedId;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  ERROR in IdGenerator: {ex.Message}");
                Console.WriteLine($"  StackTrace: {ex.StackTrace}");
                throw;
            }
        }
    }
}