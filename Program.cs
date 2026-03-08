using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using FlavorFolio.Components;
using FlavorFolio.Components.Account;
using FlavorFolio.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<IdentityUserAccessor>();
builder.Services.AddScoped<IdentityRedirectManager>();
builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();

builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = IdentityConstants.ApplicationScheme;
        options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
    })
    .AddIdentityCookies();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddIdentityCore<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();

builder.Services.AddSingleton<IEmailSender<ApplicationUser>, IdentityNoOpEmailSender>();

var app = builder.Build();

// Auto-apply migrations and seed data on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();

    // Seed sample recipes if the database is empty
    if (!db.Recipes.Any())
    {
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var seedUser = await userManager.FindByEmailAsync("demo@flavorfolio.com");
        if (seedUser is null)
        {
            seedUser = new ApplicationUser
            {
                UserName = "demo@flavorfolio.com",
                Email = "demo@flavorfolio.com",
                EmailConfirmed = true
            };
            await userManager.CreateAsync(seedUser, "Demo123!");
        }

        db.Recipes.AddRange(
            new Recipe
            {
                Title = "Classic Pancakes",
                Description = "Fluffy homemade pancakes perfect for a weekend breakfast.",
                Ingredients = "1 1/2 cups all-purpose flour\n3 1/2 tsp baking powder\n1 tbsp sugar\n1 1/4 cups milk\n1 egg\n3 tbsp melted butter",
                Steps = "Mix dry ingredients together.\nMake a well and pour in milk, egg, and butter.\nMix until smooth.\nHeat a griddle over medium-high heat.\nPour batter onto griddle and cook until bubbles form.\nFlip and cook until golden brown.",
                Category = "Breakfast",
                IsPublic = true,
                UserId = seedUser.Id,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Recipe
            {
                Title = "Caesar Salad",
                Description = "A crisp and creamy classic Caesar salad with homemade dressing.",
                Ingredients = "1 head romaine lettuce\n1/2 cup croutons\n1/4 cup parmesan cheese\n2 tbsp olive oil\n1 tbsp lemon juice\n1 tsp Dijon mustard\n1 clove garlic, minced\n1 anchovy fillet",
                Steps = "Wash and chop the romaine lettuce.\nBlend olive oil, lemon juice, mustard, garlic, and anchovy into a dressing.\nToss lettuce with dressing.\nTop with croutons and shaved parmesan.",
                Category = "Lunch",
                IsPublic = true,
                UserId = seedUser.Id,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Recipe
            {
                Title = "Spaghetti Bolognese",
                Description = "A rich and hearty Italian meat sauce served over spaghetti.",
                Ingredients = "400g spaghetti\n500g ground beef\n1 onion, diced\n2 cloves garlic, minced\n400g crushed tomatoes\n2 tbsp tomato paste\n1 tsp oregano\n1 tsp basil\nSalt and pepper to taste",
                Steps = "Cook spaghetti according to package directions.\nBrown ground beef in a large pan.\nAdd onion and garlic, cook until soft.\nStir in crushed tomatoes, tomato paste, and herbs.\nSimmer for 20 minutes.\nServe sauce over spaghetti.",
                Category = "Dinner",
                IsPublic = true,
                UserId = seedUser.Id,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Recipe
            {
                Title = "Chocolate Chip Cookies",
                Description = "Chewy and delicious homemade chocolate chip cookies.",
                Ingredients = "2 1/4 cups all-purpose flour\n1 tsp baking soda\n1 tsp salt\n1 cup butter, softened\n3/4 cup sugar\n3/4 cup brown sugar\n2 eggs\n2 tsp vanilla extract\n2 cups chocolate chips",
                Steps = "Preheat oven to 375°F (190°C).\nMix flour, baking soda, and salt.\nBeat butter and sugars until creamy.\nAdd eggs and vanilla to butter mixture.\nGradually blend in flour mixture.\nStir in chocolate chips.\nDrop spoonfuls onto baking sheet.\nBake for 9 to 11 minutes or until golden brown.",
                Category = "Dessert",
                IsPublic = true,
                UserId = seedUser.Id,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Recipe
            {
                Title = "Mango Smoothie",
                Description = "A refreshing tropical mango smoothie, perfect for hot days.",
                Ingredients = "1 cup frozen mango chunks\n1 banana\n1/2 cup yogurt\n1/2 cup orange juice\n1 tbsp honey",
                Steps = "Add all ingredients to a blender.\nBlend until smooth.\nPour into a glass and serve immediately.",
                Category = "Beverage",
                IsPublic = true,
                UserId = seedUser.Id,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Recipe
            {
                Title = "Veggie Stir-Fry",
                Description = "A quick and healthy vegetable stir-fry with a savory sauce.",
                Ingredients = "1 cup broccoli florets\n1 bell pepper, sliced\n1 carrot, julienned\n1 cup snap peas\n2 tbsp soy sauce\n1 tbsp sesame oil\n1 tsp ginger, grated\n2 cloves garlic, minced\nCooked rice for serving",
                Steps = "Heat sesame oil in a wok over high heat.\nAdd garlic and ginger, stir for 30 seconds.\nAdd broccoli and carrot, stir-fry for 3 minutes.\nAdd bell pepper and snap peas, cook 2 more minutes.\nPour in soy sauce and toss to coat.\nServe over cooked rice.",
                Category = "Vegan",
                IsPublic = true,
                UserId = seedUser.Id,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        );
        await db.SaveChangesAsync();
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Add additional endpoints required by the Identity /Account Razor components.
app.MapAdditionalIdentityEndpoints();

app.Run();
