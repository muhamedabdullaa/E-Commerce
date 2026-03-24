using DomainLayer.Contracts;
using DomainLayer.Models.OrderModule;
using DomainLayer.Models.ProductModule;
using Microsoft.EntityFrameworkCore;
using Persistence.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Persistence
{
	public class DataSeeding(StoreDbContext _dbContext) : IDataSeeding
	{
		public async Task DataSeedAsync()
		{
			try
			{
				var PendingMigration = await _dbContext.Database.GetPendingMigrationsAsync();
				if (PendingMigration.Any())
				{
					await _dbContext.Database.MigrateAsync();
				}

				if (!_dbContext.ProductBrands.Any())
				{
					var ProductBrandsData = File.OpenRead(@"..\Infrastructure\\Persistence\\Data\\DataSeed\\brands.json");
					var Brands = await JsonSerializer.DeserializeAsync<List<ProductBrand>>(ProductBrandsData);

					if (Brands is not null && Brands.Any())
						 await _dbContext.ProductBrands.AddRangeAsync(Brands);

				}
				if (!_dbContext.ProductTypes.Any())
				{
					var ProductTypesData = File.OpenRead(@"..\Infrastructure\\Persistence\\Data\\DataSeed\\types.json");
					var types = await JsonSerializer.DeserializeAsync<List<ProductType>>(ProductTypesData);

					if (types is not null && types.Any())
						 await _dbContext.ProductTypes.AddRangeAsync(types);

				}
				if (!_dbContext.Products.Any())
				{
					var ProductsData = File.OpenRead(@"..\Infrastructure\\Persistence\\Data\\DataSeed\\products.json");
					var products =await JsonSerializer.DeserializeAsync<List<Product>>(ProductsData);
					if (products is not null && products.Any())
						await _dbContext.Products.AddRangeAsync(products);
				}
				if (!_dbContext.DeliveryMethods.Any())
				{
					var DeliveryData = File.OpenRead(@"..\Infrastructure\\Persistence\\Data\\DataSeed\\delivery .json");
					var Delivery = await JsonSerializer.DeserializeAsync<List<DeliveryMethod>>(DeliveryData);
					if( Delivery is not null && Delivery.Any())
						await _dbContext.AddRangeAsync(Delivery);
				}
				 await _dbContext.SaveChangesAsync();
			}
			catch (Exception ex)
			{

				Console.WriteLine($"Seeding Data Failed : {ex}");
			}
		}
	}
}
