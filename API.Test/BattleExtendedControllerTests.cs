using API.Controllers;
using API.Test.Fixtures;
using FluentAssertions;
using Lib.Repository.Entities;
using Lib.Repository.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Moq;

namespace API.Test;

public class BattleExtendedControllerTests
{
    private readonly Mock<IBattleOfMonstersRepository> _repository;

    public BattleExtendedControllerTests()
    {
        this._repository = new Mock<IBattleOfMonstersRepository>();
    }

    [Fact]
    public async Task Post_OnNoMonsterFound_When_StartBattle_With_NonexistentMonster()
    {
        // @TODO missing implementation
        Monster[] monstersMock = MonsterFixture.GetMonstersMock().ToArray();

        Battle b = new Battle()
        {
            MonsterA = 999,
            MonsterB = monstersMock[1].Id
        };

        this._repository.Setup(m => m.Monsters.FindAsync(b.MonsterA.Value))
            .ReturnsAsync(() => null);

        int? idMonsterB = monstersMock[1].Id;
        Monster monsterB = monstersMock[1];
        this._repository.Setup(m => m.Monsters.FindAsync(idMonsterB))
            .ReturnsAsync(monsterB);

        BattleExtendedController sut = new BattleExtendedController(this._repository.Object);

        ActionResult result = await sut.Add(b);
        result.Should().BeOfType<NotFoundObjectResult>();
        NotFoundObjectResult objectResult = (NotFoundObjectResult)result;
        Assert.Equal("One or both monsters not found.", objectResult.Value);

        //Assert.True(false);
    }

    [Fact]
    public async Task Post_OnSuccess_Returns_With_MonsterAWinning()
    {
        // @TODO missing implementation
        // Arrange
        Monster[] monstersMock = MonsterFixture.GetMonstersMock().ToArray();

        int? idMonsterA = monstersMock[4].Id;
        Monster monsterA = monstersMock[4];
        int? idMonsterB = monstersMock[5].Id;
        Monster monsterB = monstersMock[5];


        Battle b = new Battle
        {
            MonsterA = idMonsterA,
            MonsterB = idMonsterB,
            Winner = idMonsterA,
            MonsterARelation = monsterA,
            MonsterBRelation = monsterB,
            WinnerRelation = monsterA
        };


        this._repository.Setup(m => m.Monsters.FindAsync(idMonsterA))
            .ReturnsAsync(monsterA);
        this._repository.Setup(m => m.Monsters.FindAsync(idMonsterB))
            .ReturnsAsync(monsterB);

        // Mock para persistir la batalla y guardar los cambios
        this._repository.Setup(m => m.Battles.AddAsync(b));

        this._repository.Setup(m => m.Save())
            .ReturnsAsync(1);


        var sut = new BattleExtendedController(this._repository.Object);

        // Act
        ActionResult result = await sut.Add(b);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = result as OkObjectResult;

        okResult?.Value.Should().BeOfType<Monster>();
        Monster? returnedWinner = okResult?.Value as Monster;


        returnedWinner.Should().NotBeNull();
        returnedWinner!.Id.Should().Be(monsterA.Id);

    }


    [Fact]
    public async Task Post_OnSuccess_Returns_With_MonsterBWinning()
    {
        // @TODO missing implementation
        Monster[] monstersMock = MonsterFixture.GetMonstersMock().ToArray();

        int? idMonsterA = monstersMock[0].Id;
        Monster monsterA = monstersMock[0];
        int? idMonsterB = monstersMock[6].Id;
        Monster monsterB = monstersMock[6];


        Battle b = new Battle
        {
            MonsterA = idMonsterA,
            MonsterB = idMonsterB,
            Winner = idMonsterB,
            MonsterARelation = monsterA,
            MonsterBRelation = monsterB,
            WinnerRelation = monsterB
        };


        this._repository.Setup(m => m.Monsters.FindAsync(idMonsterA))
            .ReturnsAsync(monsterA);
        this._repository.Setup(m => m.Monsters.FindAsync(idMonsterB))
            .ReturnsAsync(monsterB);

        // Mock para persistir la batalla y guardar los cambios
        this._repository.Setup(m => m.Battles.AddAsync(b));

        this._repository.Setup(m => m.Save())
            .ReturnsAsync(1);


        var sut = new BattleExtendedController(this._repository.Object);

        // Act
        ActionResult result = await sut.Add(b);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = result as OkObjectResult;

        okResult?.Value.Should().BeOfType<Monster>();
        Monster? returnedWinner = okResult?.Value as Monster;


        returnedWinner.Should().NotBeNull();
        returnedWinner!.Id.Should().Be(monsterB.Id);
        //Assert.True(false);
    }

    [Fact]
    public async Task Post_OnSuccess_Returns_With_MonsterAWinning_When_TheirSpeedsSame_And_MonsterA_Has_Higher_Attack()
    {
        // @TODO missing implementation
        Monster[] monstersMock = MonsterFixture.GetMonstersMock().ToArray();

        int? idMonsterA = monstersMock[3].Id;
        Monster monsterA = monstersMock[3];
        int? idMonsterB = monstersMock[4].Id;
        Monster monsterB = monstersMock[4];


        Battle b = new Battle
        {
            MonsterA = idMonsterA,
            MonsterB = idMonsterB,
            Winner = idMonsterA,
            MonsterARelation = monsterA,
            MonsterBRelation = monsterB,
            WinnerRelation = monsterA
        };


        this._repository.Setup(m => m.Monsters.FindAsync(idMonsterA))
            .ReturnsAsync(monsterA);
        this._repository.Setup(m => m.Monsters.FindAsync(idMonsterB))
            .ReturnsAsync(monsterB);

        // Mock para persistir la batalla y guardar los cambios
        this._repository.Setup(m => m.Battles.AddAsync(b));

        this._repository.Setup(m => m.Save())
            .ReturnsAsync(1);


        var sut = new BattleExtendedController(this._repository.Object);

        // Act
        ActionResult result = await sut.Add(b);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = result as OkObjectResult;

        okResult?.Value.Should().BeOfType<Monster>();
        Monster? returnedWinner = okResult?.Value as Monster;


        returnedWinner.Should().NotBeNull();
        returnedWinner!.Id.Should().Be(monsterA.Id);
    }

    [Fact]
    public async Task Post_OnSuccess_Returns_With_MonsterBWinning_When_TheirSpeedsSame_And_MonsterB_Has_Higher_Attack()
    {
        // @TODO missing implementation

        Monster[] monstersMock = MonsterFixture.GetMonstersMock().ToArray();

        int? idMonsterA = monstersMock[4].Id;
        Monster monsterA = monstersMock[4];
        int? idMonsterB = monstersMock[6].Id;
        Monster monsterB = monstersMock[6];


        Battle b = new Battle
        {
            MonsterA = idMonsterA,
            MonsterB = idMonsterB,
            Winner = idMonsterB,
            MonsterARelation = monsterA,
            MonsterBRelation = monsterB,
            WinnerRelation = monsterB
        };


        this._repository.Setup(m => m.Monsters.FindAsync(idMonsterA))
            .ReturnsAsync(monsterA);
        this._repository.Setup(m => m.Monsters.FindAsync(idMonsterB))
            .ReturnsAsync(monsterB);

        // Mock para persistir la batalla y guardar los cambios
        this._repository.Setup(m => m.Battles.AddAsync(b));

        this._repository.Setup(m => m.Save())
            .ReturnsAsync(1);


        var sut = new BattleExtendedController(this._repository.Object);

        // Act
        ActionResult result = await sut.Add(b);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = result as OkObjectResult;

        okResult?.Value.Should().BeOfType<Monster>();
        Monster? returnedWinner = okResult?.Value as Monster;


        returnedWinner.Should().NotBeNull();
        returnedWinner!.Id.Should().Be(monsterB.Id);
        //Assert.True(false);
    }

    [Fact]
    public async Task Post_OnSuccess_Returns_With_MonsterAWinning_When_TheirDefensesSame_And_MonsterA_Has_Higher_Speed()
    {
        // @TODO missing implementation
        Monster[] monstersMock = MonsterFixture.GetMonstersMock().ToArray();

        int? idMonsterA = monstersMock[1].Id;
        Monster monsterA = monstersMock[1];
        int? idMonsterB = monstersMock[2].Id;
        Monster monsterB = monstersMock[2];


        Battle b = new Battle
        {
            MonsterA = idMonsterA,
            MonsterB = idMonsterB,
            Winner = idMonsterA,
            MonsterARelation = monsterA,
            MonsterBRelation = monsterB,
            WinnerRelation = monsterA
        };


        this._repository.Setup(m => m.Monsters.FindAsync(idMonsterA))
            .ReturnsAsync(monsterA);
        this._repository.Setup(m => m.Monsters.FindAsync(idMonsterB))
            .ReturnsAsync(monsterB);

        // Mock para persistir la batalla y guardar los cambios
        this._repository.Setup(m => m.Battles.AddAsync(b));

        this._repository.Setup(m => m.Save())
            .ReturnsAsync(1);


        var sut = new BattleExtendedController(this._repository.Object);

        // Act
        ActionResult result = await sut.Add(b);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = result as OkObjectResult;

        okResult?.Value.Should().BeOfType<Monster>();
        Monster? returnedWinner = okResult?.Value as Monster;


        returnedWinner.Should().NotBeNull();
        returnedWinner!.Id.Should().Be(monsterA.Id);
        //Assert.True(false);
    }

    [Fact]
    public async Task Delete_OnSuccess_RemoveBattle()
    {
        // @TODO missing implementation
        const int id = 1;
        Battle[] battles = BattlesFixture.GetBattlesMock().ToArray();
        this._repository
            .Setup(x => x.Battles.FindAsync(id))
            .ReturnsAsync(battles[0]);

        this._repository
            .Setup(x => x.Battles.RemoveAsync(id));

        BattleExtendedController sut = new BattleExtendedController(this._repository.Object);
        ActionResult result = await sut.Remove(id);
        result.Should().BeOfType<OkResult>();
        OkResult objectResults = (OkResult)result;
        objectResults.StatusCode.Should().Be(200);
        //Assert.True(false);
    }

    [Fact]
    public async Task Delete_OnNoBattleFound_Returns404()
    {
        // @TODO missing implementation
        const int id = 123;

        this._repository
            .Setup(x => x.Battles.FindAsync(id))
            .ReturnsAsync(() => null);

        this._repository
            .Setup(x => x.Battles.RemoveAsync(id));

        BattleExtendedController sut = new BattleExtendedController(this._repository.Object);

        ActionResult result = await sut.Remove(id);
        result.Should().BeOfType<NotFoundObjectResult>();
        NotFoundObjectResult objectResults = (NotFoundObjectResult)result;
        Assert.Equal($"The battle with ID = {id} not found.", objectResults.Value);


        //Assert.True(false);
    }
}
