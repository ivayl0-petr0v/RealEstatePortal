using Microsoft.EntityFrameworkCore;
using RealEstatePortal.Data;
using RealEstatePortal.Data.Models;
using RealEstatePortal.Data.Repository;
using RealEstatePortal.Data.Repository.Contracts;
using RealEstatePortal.Services.Core;
using RealEstatePortal.Web.ViewModels.Agent;

namespace RealEstatePortal.Services.Tests.Services;

[TestFixture]
public class AgentServiceTests
{
    private RealEstateDbContext dbContext;
    private IBaseRepository baseRepository;
    private IAgentRepository agentRepository;
    private AgentService agentService;

    [SetUp]
    public void SetUp()
    {
        var options = new DbContextOptionsBuilder<RealEstateDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        dbContext = new RealEstateDbContext(options);

        baseRepository = new BaseRepository(dbContext);
        agentRepository = new AgentRepository(dbContext);

        agentService = new AgentService(agentRepository, baseRepository);
    }

    [TearDown]
    public void TearDown()
    {
        if (baseRepository is IDisposable disposableRepo)
        {
            disposableRepo.Dispose();
        }

        if (agentRepository is IDisposable disposableAgentRepo)
        {
            disposableAgentRepo.Dispose();
        }

        if (dbContext != null)
        {
            dbContext.Dispose();
        }

        baseRepository = null!;
        agentRepository = null!;
        dbContext = null!;
        agentService = null!;
    }

    [Test]
    public async Task CreateAgentAsync_ShouldSuccessfullyCreateAgentAndLanguages()
    {
        var userId = "user123";
        var model = new AgentFormModel
        {
            FullName = "Ivan Ivanov",
            PhoneNumber = "0888123456",
            Address = "Sofia, Center",
            Description = "Top agent in Sofia.",
            SpokenLanguages = "English, Spanish"
        };

        await dbContext.Languages.AddAsync(new Language { Name = "English" });
        await dbContext.SaveChangesAsync();

        await agentService.CreateAgentAsync(userId, model);

        var createdAgent = await dbContext.Agents
            .Include(a => a.SpokenLanguages)
            .ThenInclude(sl => sl.Language)
            .FirstOrDefaultAsync(a => a.UserId == userId);

        Assert.IsNotNull(createdAgent, "The agent should be saved in the database.");
        Assert.That(createdAgent.FullName, Is.EqualTo(model.FullName));
        Assert.That(createdAgent.SpokenLanguages.Count, Is.EqualTo(2), "Two languages should be attached.");
        Assert.IsTrue(createdAgent.SpokenLanguages.Any(l => l.Language.Name == "Spanish"), "Spanish should be created as a new language.");
    }

    [Test]
    public async Task GetAgentDetailsByIdAsync_ShouldReturnCorrectDetails_WhenIdIsValid()
    {
        var agentId = Guid.NewGuid();
        var userId = "user123";

        var user = new ApplicationUser { Id = userId, Email = "ivan@test.com", UserName = "ivan@test.com" };

        var agent = new Agent
        {
            Id = agentId,
            UserId = userId,
            User = user,
            FullName = "Ivan Ivanov",
            Address = "Test Address",
            PhoneNumber = "0888123456",
            Description = "Test Desc",
            IsDeleted = false
        };

        await dbContext.Users.AddAsync(user);
        await dbContext.Agents.AddAsync(agent);
        await dbContext.SaveChangesAsync();

        var result = await agentService.GetAgentDetailsByIdAsync(agentId.ToString());

        Assert.IsNotNull(result, "Should return details for a valid agent.");
        Assert.That(result.FullName, Is.EqualTo(agent.FullName));
        Assert.That(result.Email, Is.EqualTo("ivan@test.com"));
        Assert.That(result.AvatarUrl, Is.EqualTo("/images/default-avatar.png"), "Should apply default avatar if null.");
    }

    [Test]
    public async Task GetAgentDetailsByIdAsync_ShouldReturnNull_WhenIdIsInvalid()
    {
        var invalidGuid = "not-a-guid";

        var result = await agentService.GetAgentDetailsByIdAsync(invalidGuid);

        Assert.IsNull(result, "The method should return null for an invalid GUID string.");
    }

    [Test]
    public async Task DeleteAgentAsync_ShouldSetIsDeletedToTrue()
    {
        var agentId = Guid.NewGuid();
        var agent = new Agent
        {
            Id = agentId,
            UserId = "user123",
            FullName = "To Be Deleted",
            Address = "Test",
            PhoneNumber = "123",
            Description = "Test",
            IsDeleted = false
        };

        await dbContext.Agents.AddAsync(agent);
        await dbContext.SaveChangesAsync();

        await agentService.DeleteAgentAsync(agentId.ToString());

        var deletedAgent = await dbContext.Agents.FindAsync(agentId);
        Assert.IsNotNull(deletedAgent);
        Assert.IsTrue(deletedAgent.IsDeleted, "The agent IsDeleted flag should be set to true (Soft Delete).");
    }

    [Test]
    public async Task GetAgentIdByUserIdAsync_ShouldReturnAgentId_WhenUserIsAgentAndNotDeleted()
    {
        var agentId = Guid.NewGuid();
        var userId = "user123";
        var agent = new Agent
        {
            Id = agentId,
            UserId = userId,
            FullName = "Active Agent",
            Address = "Test",
            PhoneNumber = "123",
            Description = "Test",
            IsDeleted = false
        };

        await dbContext.Agents.AddAsync(agent);
        await dbContext.SaveChangesAsync();

        var result = await agentService.GetAgentIdByUserIdAsync(userId);

        Assert.IsNotNull(result);
        Assert.That(result, Is.EqualTo(agentId.ToString()), "Should return the correct Agent ID for the given User ID.");
    }

    [Test]
    public async Task GetAgentIdByUserIdAsync_ShouldReturnNull_WhenAgentIsDeleted()
    {
        var userId = "user123";
        var agent = new Agent
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            FullName = "Deleted Agent",
            Address = "Test",
            PhoneNumber = "123",
            Description = "Test",
            IsDeleted = true
        };

        await dbContext.Agents.AddAsync(agent);
        await dbContext.SaveChangesAsync();

        var result = await agentService.GetAgentIdByUserIdAsync(userId);

        Assert.IsNull(result, "Should return null if the agent is marked as deleted.");
    }

    [Test]
    public async Task GetTopFourAgentsAsync_ShouldReturnMaxFourRecords()
    {
        for (int i = 1; i <= 6; i++)
        {
            await dbContext.Agents.AddAsync(new Agent
            {
                Id = Guid.NewGuid(),
                UserId = $"user{i}",
                FullName = $"Agent {i}",
                Address = "Sofia",
                PhoneNumber = $"088800000{i}",
                Description = "Test",
                IsDeleted = false
            });
        }
        await dbContext.SaveChangesAsync();

        var result = await agentService.GetTopFourAgentsAsync();

        Assert.IsNotNull(result);
        Assert.That(result.Count(), Is.EqualTo(4), "Should return exactly 4 agents, even if there are 6 in the DB.");
    }

    [Test]
    public async Task EditAgentAsync_ShouldUpdateAgentDetailsAndLanguages()
    {
        var agentId = Guid.NewGuid();
        var userId = "user123";
        var language = new Language { Id = 1, Name = "English" };
        var agent = new Agent
        {
            Id = agentId,
            UserId = userId,
            FullName = "Old Name",
            PhoneNumber = "0888000000",
            Address = "Old Address",
            Description = "Old Description",
            SpokenLanguages = new List<AgentLanguage> { new AgentLanguage { Language = language } }
        };

        await dbContext.Languages.AddAsync(language);
        await dbContext.Agents.AddAsync(agent);
        await dbContext.SaveChangesAsync();

        var editModel = new AgentFormModel
        {
            FullName = "New Name",
            PhoneNumber = "0888123456",
            Address = "New Address",
            Description = "New Description",
            SpokenLanguages = "Spanish, German"
        };

        await agentService.EditAgentAsync(agentId.ToString(), editModel);

        var updatedAgent = await dbContext.Agents
            .Include(a => a.SpokenLanguages)
            .ThenInclude(sl => sl.Language)
            .FirstOrDefaultAsync(a => a.Id == agentId);

        Assert.IsNotNull(updatedAgent);
        Assert.That(updatedAgent.FullName, Is.EqualTo(editModel.FullName), "Name should be updated.");
        Assert.That(updatedAgent.PhoneNumber, Is.EqualTo(editModel.PhoneNumber), "Phone should be updated.");
        Assert.That(updatedAgent.SpokenLanguages.Count, Is.EqualTo(2), "Should have exactly 2 new languages.");
        Assert.IsTrue(updatedAgent.SpokenLanguages.Any(l => l.Language.Name == "Spanish"));
    }

    [Test]
    public async Task UserWithPhoneNumberExistsAsync_ShouldReturnTrue_WhenPhoneExists()
    {
        var phone = "0888123456";
        await dbContext.Agents.AddAsync(new Agent
        {
            Id = Guid.NewGuid(),
            UserId = "u1",
            FullName = "Ivan",
            Address = "Sofia",
            PhoneNumber = phone,
            Description = "Desc"
        });
        await dbContext.SaveChangesAsync();

        var result = await agentService.UserWithPhoneNumberExistsAsync(phone);

        Assert.IsTrue(result, "Should return true when the phone number is in the DB.");
    }

    [Test]
    public async Task UserWithPhoneNumberExistsAsync_ShouldReturnFalse_WhenPhoneDoesNotExist()
    {
        var result = await agentService.UserWithPhoneNumberExistsAsync("0000000000");

        Assert.IsFalse(result, "Should return false when the phone number is NOT in the DB.");
    }
}