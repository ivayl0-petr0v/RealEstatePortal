using Microsoft.EntityFrameworkCore;
using RealEstatePortal.Data;
using RealEstatePortal.Data.Models;
using RealEstatePortal.Data.Models.Enums;
using RealEstatePortal.Data.Repository;
using RealEstatePortal.Data.Repository.Contracts;
using RealEstatePortal.Services.Core;
using RealEstatePortal.Web.ViewModels.RealEstate;

namespace RealEstatePortal.Services.Tests.Services;

[TestFixture]
public class RealEstateServiceTests
{
    private RealEstateDbContext dbContext;
    private IBaseRepository baseRepository;
    private RealEstateService realEstateService;

    [SetUp]
    public void SetUp()
    {
        var options = new DbContextOptionsBuilder<RealEstateDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        dbContext = new RealEstateDbContext(options);

        baseRepository = new BaseRepository(dbContext);

        realEstateService = new RealEstateService(baseRepository);
    }

    [TearDown]
    public void TearDown()
    {
        if (baseRepository is IDisposable disposableRepo)
        {
            disposableRepo.Dispose();
        }

        if (dbContext != null)
        {
            dbContext.Dispose();
        }

        baseRepository = null!;
        dbContext = null!;
        realEstateService = null!;
    }

    [Test]
    public async Task ToggleFavoriteAsync_ShouldSuccessfullyAddFavorite()
    {
        var userId = "user123";
        var propertyId = Guid.NewGuid();

        var category = new Category { Name = "Apartment" };
        var city = new City { Name = "Sofia" };

        var agent = new Agent
        {
            Id = Guid.NewGuid(),
            UserId = "some-guid-string",
            FullName = "Ivan",
            Address = "Test Address",
            Description = "Test Description",
            PhoneNumber = "0888111222"
        };

        var property = new RealEstate
        {
            Id = propertyId,
            Price = 100000,
            Area = 75,
            TransactionType = TransactionType.Sale,
            Address = "Test Street 1",
            RoomsCount = 2,
            BedroomsCount = 1,
            BathroomsCount = 1,
            ConstructionType = "Brick",
            ConstructionYear = 2020,
            CompletionStatus = "Act 16",
            Furnishing = "Fully Furnished",
            TotalFloors = 5,
            RealEstateFloor = 3,
            Description = "This is a very long test description for the property...",
            IsDeleted = false,
            Category = category,
            City = city,
            Agent = agent
        };

        await dbContext.Agents.AddAsync(agent);
        await dbContext.RealEstates.AddAsync(property);
        await dbContext.SaveChangesAsync();

        var result = await realEstateService.ToggleFavoriteAsync(propertyId.ToString(), userId);

        Assert.IsTrue(result);
        var count = await dbContext.UserFavoriteRealEstates.CountAsync();
        Assert.That(count, Is.EqualTo(1));
    }

    [Test]
    public async Task ToggleFavoriteAsync_ShouldRemoveFavorite_WhenAlreadyExists()
    {
        var userId = "user123";
        var propertyId = Guid.NewGuid();

        var agent = new Agent
        {
            UserId = "agent-id",
            FullName = "Ivan",
            Address = "A",
            Description = "D",
            PhoneNumber = "08"
        };

        var property = new RealEstate
        {
            Id = propertyId,
            Agent = agent,
            Address = "A",
            Description = "D",
            Price = 10,
            ConstructionType = "B",
            CompletionStatus = "A",
            Furnishing = "F",
            Area = 1,
            TransactionType = TransactionType.Sale,
            Status = Status.Available
        };

        var favorite = new UserFavoriteRealEstate
        {
            UserId = userId,
            RealEstateId = propertyId
        };

        await dbContext.Agents.AddAsync(agent);
        await dbContext.RealEstates.AddAsync(property);
        await dbContext.UserFavoriteRealEstates.AddAsync(favorite);
        await dbContext.SaveChangesAsync();

        var result = await realEstateService.ToggleFavoriteAsync(propertyId.ToString(), userId);

        Assert.IsFalse(result);

        var count = await dbContext.UserFavoriteRealEstates.CountAsync();
        Assert.AreEqual(0, count);
    }

    [Test]
    public async Task ToggleFavoriteAsync_ShouldReturnFalse_WhenUserIsOwner()
    {
        var userId = "same-user-id";
        var propertyId = Guid.NewGuid();

        var agent = new Agent
        {
            UserId = userId,
            FullName = "Ivan",
            Address = "A",
            Description = "D",
            PhoneNumber = "08"
        };
        var property = new RealEstate
        {
            Id = propertyId,
            Agent = agent,
            Address = "A",
            Description = "D",
            Price = 10,
            ConstructionType = "B",
            CompletionStatus = "A",
            Furnishing = "F",
            Area = 1,
            TransactionType = TransactionType.Sale,
            Status = Status.Available
        };

        await dbContext.Agents.AddAsync(agent);
        await dbContext.RealEstates.AddAsync(property);
        await dbContext.SaveChangesAsync();

        var result = await realEstateService.ToggleFavoriteAsync(propertyId.ToString(), userId);

        Assert.IsFalse(result, "The owner should not be able to add their own property to favorites.");

        var count = await dbContext.UserFavoriteRealEstates.CountAsync();
        Assert.That(count, Is.EqualTo(0), "No record should be added to the database.");
    }

    [Test]
    public async Task ToggleFavoriteAsync_ShouldReturnFalse_WhenPropertyDoesNotExist()
    {
        var userId = "user123";
        var nonExistentId = Guid.NewGuid().ToString();

        var result = await realEstateService.ToggleFavoriteAsync(nonExistentId, userId);

        Assert.IsFalse(result, "The method should return false for a non-existent property.");
    }

    [Test]
    public async Task ExistsByIdAsync_ShouldReturnTrue_WhenPropertyExistsAndNotDeleted()
    {
        var propertyId = Guid.NewGuid();

        var agent = new Agent
        {
            Id = Guid.NewGuid(),
            UserId = "test-user-id",
            FullName = "Test Agent",
            Address = "Test Address",
            Description = "Test Desc",
            PhoneNumber = "0888123456",
            IsDeleted = false
        };

        var property = new RealEstate
        {
            Id = propertyId,
            Agent = agent,
            Address = "A",
            Description = "D",
            Price = 10,
            ConstructionType = "B",
            CompletionStatus = "A",
            Furnishing = "F",
            Area = 1,
            TransactionType = TransactionType.Sale,
            Status = Status.Available,
            IsDeleted = false
        };

        await dbContext.Agents.AddAsync(agent);
        await dbContext.RealEstates.AddAsync(property);
        await dbContext.SaveChangesAsync();

        var result = await realEstateService.ExistsByIdAsync(propertyId.ToString());

        Assert.IsTrue(result, "The method should return true for an existing property with a valid agent.");
    }

    [Test]
    public async Task ExistsByIdAsync_ShouldReturnFalse_WhenPropertyIsDeleted()
    {
        var propertyId = Guid.NewGuid();
        var property = new RealEstate
        {
            Id = propertyId,
            Address = "A",
            Description = "D",
            Price = 10,
            ConstructionType = "B",
            CompletionStatus = "A",
            Furnishing = "F",
            Area = 1,
            TransactionType = TransactionType.Sale,
            Status = Status.Available,
            IsDeleted = true
        };
        await dbContext.RealEstates.AddAsync(property);
        await dbContext.SaveChangesAsync();

        var result = await realEstateService.ExistsByIdAsync(propertyId.ToString());

        Assert.IsFalse(result, "Should return false because the property is marked as deleted.");
    }

    [Test]
    public async Task IsAgentIdOwnerOfRealEstateIdAsync_ShouldReturnTrue_WhenAgentIsOwner()
    {
        var propertyId = Guid.NewGuid();
        var agentId = Guid.NewGuid();

        var agent = new Agent
        {
            Id = agentId,
            UserId = "user-id",
            FullName = "Ivan",
            Address = "A",
            Description = "D",
            PhoneNumber = "08"
        };

        var property = new RealEstate
        {
            Id = propertyId,
            AgentId = agentId,
            Agent = agent,
            Address = "A",
            Description = "D",
            Price = 10,
            ConstructionType = "B",
            CompletionStatus = "A",
            Furnishing = "F",
            Area = 1,
            TransactionType = TransactionType.Sale,
            Status = Status.Available
        };

        await dbContext.Agents.AddAsync(agent);
        await dbContext.RealEstates.AddAsync(property);
        await dbContext.SaveChangesAsync();

        var result = await realEstateService.IsAgentIdOwnerOfRealEstateIdAsync(propertyId.ToString(), agentId.ToString());

        Assert.IsTrue(result);
    }

    [Test]
    public async Task DeleteRealEstateAsync_ShouldSetIsDeletedToTrue()
    {
        var propertyId = Guid.NewGuid();

        var agent = new Agent
        {
            Id = Guid.NewGuid(),
            UserId = "test-user-id",
            FullName = "Test Agent",
            Address = "Test Address",
            Description = "Test Desc",
            PhoneNumber = "0888123456",
            IsDeleted = false
        };

        var property = new RealEstate
        {
            Id = propertyId,
            Agent = agent,
            Address = "A",
            Description = "D",
            Price = 10,
            ConstructionType = "B",
            CompletionStatus = "A",
            Furnishing = "F",
            Area = 1,
            TransactionType = TransactionType.Sale,
            Status = Status.Available,
            IsDeleted = false
        };

        await dbContext.RealEstates.AddAsync(property);
        await dbContext.SaveChangesAsync();

        await realEstateService.DeleteRealEstateAsync(propertyId.ToString());

        var deletedProperty = await dbContext.RealEstates.FindAsync(propertyId);
        Assert.IsNotNull(deletedProperty);
        Assert.IsTrue(deletedProperty.IsDeleted, "The IsDeleted flag should be set to true.");
    }

    [Test]
    public async Task GetTopThreeRealEstatesAsync_ShouldReturnMaxThreeRecords_OrderedByIdDescending()
    {
        var category = new Category { Name = "House" };
        var city = new City { Name = "Varna" };

        var agent = new Agent
        {
            Id = Guid.NewGuid(),
            UserId = "test-user-id",
            FullName = "Test Agent",
            Address = "Test Address",
            Description = "Test Desc",
            PhoneNumber = "0888123456",
            IsDeleted = false
        };

        for (int i = 1; i <= 4; i++)
        {
            await dbContext.RealEstates.AddAsync(new RealEstate
            {
                Id = Guid.NewGuid(),
                Agent = agent,
                Address = $"Address {i}",
                Description = $"Desc {i}",
                Price = 100 * i,
                ConstructionType = "B",
                CompletionStatus = "A",
                Furnishing = "F",
                Area = 100,
                TransactionType = TransactionType.Sale,
                Status = Status.Available,
                IsDeleted = false,
                Category = category,
                City = city
            });
        }

        await dbContext.SaveChangesAsync();

        var result = await realEstateService.GetTopThreeRealEstatesAsync();

        var resultList = result.ToList();

        Assert.That(resultList.Count, Is.EqualTo(3), "Should return exactly 3 properties, even if there are more in DB.");

        Assert.IsNotNull(resultList[0].Title);
        Assert.IsNotNull(resultList[0].Address);
    }

    [Test]
    public async Task GetDetailsByIdAsync_ShouldReturnNull_WhenGuidIsInvalid()
    {
        var invalidGuid = "not-a-valid-guid-string";

        var result = await realEstateService.GetDetailsByIdAsync(invalidGuid);

        Assert.IsNull(result, "Should return null when the provided ID cannot be parsed to a GUID.");
    }

    [Test]
    public async Task GetDetailsByIdAsync_ShouldReturnNull_WhenPropertyIsDeleted()
    {
        var propertyId = Guid.NewGuid();
        var property = new RealEstate
        {
            Id = propertyId,
            Address = "A",
            Description = "D",
            Price = 10,
            ConstructionType = "B",
            CompletionStatus = "A",
            Furnishing = "F",
            Area = 1,
            TransactionType = TransactionType.Sale,
            Status = Status.Available,
            IsDeleted = true
        };

        await dbContext.RealEstates.AddAsync(property);
        await dbContext.SaveChangesAsync();

        var result = await realEstateService.GetDetailsByIdAsync(propertyId.ToString());

        Assert.IsNull(result, "Deleted properties should not be returned in details.");
    }

    [Test]
    public async Task GetAllRealEstatesAsync_ShouldReturnPaginatedAndSortedResults()
    {
        var agent = new Agent
        {
            Id = Guid.NewGuid(),
            UserId = "u1",
            FullName = "A",
            Address = "A",
            PhoneNumber = "1",
            Description = "D"
        };
        var category = new Category { Name = "Apartment" };
        var city = new City { Name = "Sofia" };

        await dbContext.Agents.AddAsync(agent);

        for (int i = 1; i <= 3; i++)
        {
            await dbContext.RealEstates.AddAsync(new RealEstate
            {
                Id = Guid.NewGuid(),
                Agent = agent,
                Category = category,
                City = city,
                Address = $"Addr {i}",
                Description = "D",
                Price = 100 * i,
                ConstructionType = "C",
                CompletionStatus = "C",
                Furnishing = "F",
                TransactionType = TransactionType.Sale,
                IsDeleted = false
            });
        }
        await dbContext.SaveChangesAsync();

        var query = new AllRealEstatesQueryModel
        {
            CurrentPage = 1,
            RealEstatesPerPage = 2,
            Sorting = "price_desc"
        };

        var result = await realEstateService.GetAllRealEstatesAsync(query);

        Assert.That(result.TotalRealEstatesCount, Is.EqualTo(3), "Total count should reflect all matching records in DB.");
        Assert.That(result.RealEstates.Count(), Is.EqualTo(2), "Should return only the requested number of items per page.");
        Assert.That(result.RealEstates.First().Price, Is.EqualTo(300), "The most expensive property should be first.");
    }

    [Test]
    public async Task GetAllRealEstatesAsync_ShouldFilterBySearchTerm()
    {
        var agent = new Agent
        {
            Id = Guid.NewGuid(),
            UserId = "u1",
            FullName = "A",
            Address = "A",
            PhoneNumber = "1",
            Description = "D"
        };
        var category = new Category { Name = "House" };
        var cityVarna = new City { Name = "Varna" };
        var citySofia = new City { Name = "Sofia" };

        await dbContext.Agents.AddAsync(agent);

        await dbContext.RealEstates.AddAsync(new RealEstate
        {
            Id = Guid.NewGuid(),
            Agent = agent,
            Category = category,
            City = cityVarna,
            Address = "Sea side",
            Description = "D",
            Price = 100,
            ConstructionType = "C",
            CompletionStatus = "C",
            Furnishing = "F"
        });

        await dbContext.RealEstates.AddAsync(new RealEstate
        {
            Id = Guid.NewGuid(),
            Agent = agent,
            Category = category,
            City = citySofia,
            Address = "Mladost",
            Description = "D",
            Price = 100,
            ConstructionType = "C",
            CompletionStatus = "C",
            Furnishing = "F"
        });
        await dbContext.SaveChangesAsync();

        var query = new AllRealEstatesQueryModel { SearchTerm = "var" };

        var result = await realEstateService.GetAllRealEstatesAsync(query);

        Assert.That(result.TotalRealEstatesCount, Is.EqualTo(1));
        Assert.IsTrue(result.RealEstates.First().Address.Contains("Varna"), "Should return the property matching the search term.");
    }

    [Test]
    public async Task GetAllForAdminAsync_ShouldReturnOnlyNonDeletedEstates()
    {
        var agent = new Agent
        {
            Id = Guid.NewGuid(),
            UserId = "u1",
            FullName = "AdminAgent",
            Address = "A",
            PhoneNumber = "1",
            Description = "D"
        };

        var user = new ApplicationUser
        {
            Id = "u1",
            Email = "agent@test.com",
            UserName = "agent"
        };

        agent.User = user;

        var category = new Category { Name = "Office" };
        var city = new City { Name = "Sofia" };

        await dbContext.Users.AddAsync(user);
        await dbContext.Agents.AddAsync(agent);

        await dbContext.RealEstates.AddAsync(new RealEstate
        {
            Id = Guid.NewGuid(),
            Agent = agent,
            Category = category,
            City = city,
            Address = "Active",
            Description = "D",
            Price = 10,
            ConstructionType = "C",
            CompletionStatus = "C",
            Furnishing = "F",
            IsDeleted = false
        });

        await dbContext.RealEstates.AddAsync(new RealEstate
        {
            Id = Guid.NewGuid(),
            Agent = agent,
            Category = category,
            City = city,
            Address = "Deleted",
            Description = "D",
            Price = 10,
            ConstructionType = "C",
            CompletionStatus = "C",
            Furnishing = "F",
            IsDeleted = true
        });

        await dbContext.SaveChangesAsync();

        var result = await realEstateService.GetAllForAdminAsync();

        Assert.That(result.Count(), Is.EqualTo(1), "Should only return non-deleted properties.");
        Assert.That(result.First().AgentEmail, Is.EqualTo("agent@test.com"), "Should correctly map the Agent's User Email.");
    }

    [Test]
    public async Task GetRealEstateForEditByIdAsync_ShouldReturnCorrectModel_WithFeaturesAndImages()
    {
        var propertyId = Guid.NewGuid();
        var agent = new Agent
        {
            Id = Guid.NewGuid(),
            UserId = "u1",
            FullName = "A",
            Address = "A",
            PhoneNumber = "1",
            Description = "D"
        };
        var feature = new Feature { Id = 1, Name = "Pool" };
        var property = new RealEstate
        {
            Id = propertyId,
            Agent = agent,
            Address = "A",
            Description = "D",
            Price = 10,
            ConstructionType = "B",
            CompletionStatus = "C",
            Furnishing = "F",
            Exposure = "South, East",
            IsDeleted = false
        };

        property.RealEstateFeatures.Add(new RealEstateFeature { Feature = feature });
        property.RealEstateImages.Add(new RealEstateImage { ImageUrl = "/test/img.jpg" });

        await dbContext.Agents.AddAsync(agent);
        await dbContext.RealEstates.AddAsync(property);
        await dbContext.SaveChangesAsync();

        var result = await realEstateService.GetRealEstateForEditByIdAsync(propertyId.ToString());

        Assert.IsNotNull(result);
        Assert.That(result.SelectedExposures.Count, Is.EqualTo(2), "Should correctly split the Exposure string.");
        Assert.IsTrue(result.SelectedExposures.Contains("South"));
        Assert.That(result.SelectedFeatureIds.Count, Is.EqualTo(1), "Should map existing feature IDs.");
        Assert.That(result.SelectedFeatureIds.First(), Is.EqualTo(1));
        Assert.That(result.ExistingImageUrls.Count, Is.EqualTo(1), "Should map existing image URLs.");
    }

    [Test]
    public async Task IsFavoriteAsync_ShouldReturnTrue_WhenUserHasFavorited()
    {
        var userId = "user-123";
        var propertyId = Guid.NewGuid();

        var agent = new Agent
        {
            Id = Guid.NewGuid(),
            UserId = "u1",
            FullName = "Test Agent",
            Address = "A",
            PhoneNumber = "1",
            Description = "D",
            IsDeleted = false
        };

        var property = new RealEstate
        {
            Id = propertyId,
            Agent = agent,
            Address = "A",
            Description = "D",
            Price = 10,
            ConstructionType = "B",
            CompletionStatus = "A",
            Furnishing = "F",
            Area = 1,
            TransactionType = TransactionType.Sale,
            Status = Status.Available,
            IsDeleted = false
        };

        await dbContext.Agents.AddAsync(agent);
        await dbContext.RealEstates.AddAsync(property);

        await dbContext.UserFavoriteRealEstates.AddAsync(new UserFavoriteRealEstate
        {
            UserId = userId,
            RealEstateId = propertyId
        });

        await dbContext.SaveChangesAsync();

        var result = await realEstateService.IsFavoriteAsync(propertyId.ToString(), userId);

        Assert.IsTrue(result, "Should return true because the property is valid, has an agent, and is in the user's favorites.");
    }

    [Test]
    public async Task IsFavoriteAsync_ShouldReturnFalse_WhenUserHasNotFavorited()
    {
        var result = await realEstateService.IsFavoriteAsync(Guid.NewGuid().ToString(), "user-123");

        Assert.IsFalse(result);
    }
}