using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RecipeBookMini.Data;
using RecipeBookMini.Data.Entities;
using RecipeBookMini.Data.Enums;
using RecipeBookMini.Services;
using RecipeBookMini.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace RecipeBookMini
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<RecipeDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
            {
                options.SignIn.RequireConfirmedAccount = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
                options.Password.RequiredUniqueChars = 0;
            })
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<RecipeDbContext>();

            // Add services to the container.
            builder.Services.AddControllersWithViews(options =>
            {
                options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
            });

            // Register the RecipeService
            builder.Services.AddScoped<IRecipeService, RecipeService>();

            // Register AutoMapper
            builder.Services.AddAutoMapper(cfg =>
            {
                cfg.AddMaps(typeof(Program).Assembly);
            });

            builder.Services.AddRazorPages();

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                var db = services.GetRequiredService<RecipeDbContext>();
                await db.Database.MigrateAsync();

                var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

                string[] roles = { "Chef", "User" };

                foreach (var roleName in roles)
                {
                    if (!await roleManager.RoleExistsAsync(roleName))
                    {
                        var result = await roleManager.CreateAsync(
                            new IdentityRole(roleName));

                        if (!result.Succeeded)
                        {
                            throw new InvalidOperationException(
                                string.Join("; ",
                                    result.Errors.Select(e => e.Description)));
                        }
                    }
                }

                if (!await db.Categories.AnyAsync())
                {
                    db.Categories.AddRange(
                    new Category { CategoryId = Guid.NewGuid(), Name = "Appetizer", Type = CategoryType.Appetizer },
                    new Category { CategoryId = Guid.NewGuid(), Name = "Starter", Type = CategoryType.Starter },
                    new Category { CategoryId = Guid.NewGuid(), Name = "Soup", Type = CategoryType.Soup },
                    new Category { CategoryId = Guid.NewGuid(), Name = "Salad", Type = CategoryType.Salad },
                    new Category { CategoryId = Guid.NewGuid(), Name = "Main Course", Type = CategoryType.MainCourse },
                    new Category { CategoryId = Guid.NewGuid(), Name = "Side Dish", Type = CategoryType.SideDish },
                    new Category { CategoryId = Guid.NewGuid(), Name = "Dessert", Type = CategoryType.Dessert },
                    new Category { CategoryId = Guid.NewGuid(), Name = "Pastry", Type = CategoryType.Pastry },
                    new Category { CategoryId = Guid.NewGuid(), Name = "Bread", Type = CategoryType.Bread },
                    new Category { CategoryId = Guid.NewGuid(), Name = "Snack", Type = CategoryType.Snack },
                    new Category { CategoryId = Guid.NewGuid(), Name = "Beverage", Type = CategoryType.Beverage },
                    new Category { CategoryId = Guid.NewGuid(), Name = "Sauce", Type = CategoryType.Sauce },
                    new Category { CategoryId = Guid.NewGuid(), Name = "Breakfast", Type = CategoryType.Breakfast }
                    );
                    await db.SaveChangesAsync();
                }
            }

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapRazorPages();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            await app.RunAsync();
        }
    }
}
