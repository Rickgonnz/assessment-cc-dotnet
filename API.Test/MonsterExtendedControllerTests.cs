using System.Diagnostics;
using System.Text;
using API.Controllers;
using API.Test.Fixtures;
using FluentAssertions;
using Lib.Repository.Entities;
using Lib.Repository.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace API.Test;

public class MonsterExtendedControllerTests
{
    private readonly Mock<IBattleOfMonstersRepository> _repository;

    public MonsterExtendedControllerTests()
    {
        this._repository = new Mock<IBattleOfMonstersRepository>();
    }

    [Fact]
    public async Task Post_OnSuccess_ImportCsvToMonster()
    {
        // Csv data
        var csvData = @"name,attack,defense,hp,speed,imageUrl
                    insect rabbit,82,45,66,42,https://loremflickr.com/640/480
                    cat cetacean,41,94,78,59,https://loremflickr.com/640/480
                    bear dog,38,60,41,47,https://loremflickr.com/640/480";

        // Create Tmp
        var directory = Path.Combine(Directory.GetCurrentDirectory(), "Temp");
        if (!Directory.Exists(directory))
            Directory.CreateDirectory(directory);

        // Memory
        var bytes = Encoding.UTF8.GetBytes(csvData);
        var stream = new MemoryStream(bytes);
        var filename = "monsters.csv";

        var fileMock = new FormFile(stream, 0, bytes.Length, "file", filename)
        {
            Headers = new HeaderDictionary(),
            ContentType = "text/csv"
        };

        // mock repository
        this._repository.Setup(r => r.Monsters.AddAsync(It.IsAny<IEnumerable<Monster>>()))
                        .Returns(Task.CompletedTask);

        this._repository.Setup(r => r.Save())
                        .ReturnsAsync(1); // Sucesful save operation


        var sut = new MonsterController(this._repository.Object);


        var result = await sut.ImportCsv(fileMock);


        result.Should().BeOfType<OkResult>();

        var tempFiles = Directory.GetFiles(directory);
        foreach (var file in tempFiles)
        {
            File.Delete(file);
        }
    }

    [Fact]
    public async Task Post_BadRequest_ImportCsv_With_Nonexistent_Monster()
    {
        // @TODO missing implementation
        // Csv data with nonexistent monster
        var csvData = @"name,attack,defense,hp,speed,imageUrl
                        ,82,45,66,42,https://loremflickr.com/640/480";

        var bytes = Encoding.UTF8.GetBytes(csvData);
        var stream = new MemoryStream(bytes);
        var fileMock = new FormFile(stream, 0, bytes.Length, "file", "monsters.csv")
        {
            Headers = new HeaderDictionary(),
            ContentType = "text/csv"
        };

        // Repository mock
        var sut = new MonsterController(this._repository.Object); // Be sure to use the correct controller

        //Execute the method
        var result = await sut.ImportCsv(fileMock);

        //Verify the result
        var badRequest = result as BadRequestObjectResult;
        badRequest.Should().NotBeNull();
        badRequest?.Value.Should().Be("Wrong data mapping.");

    }

    [Fact]
    public async Task Post_BadRequest_ImportCsv_With_Nonexistent_Column()
    {
        // @TODO missing implementation
        //CSV Wrong column ('attak' instead 'attack')
        var csvData = @"name,attak,defense,hp,speed,imageUrl
                       insect rabbit,82,45,66,42,https://loremflickr.com/640/480";

        var bytes = Encoding.UTF8.GetBytes(csvData);
        var stream = new MemoryStream(bytes);
        var fileMock = new FormFile(stream, 0, bytes.Length, "file", "monsters.csv")
        {
            Headers = new HeaderDictionary(),
            ContentType = "text/csv"
        };

        var sut = new MonsterController(this._repository.Object);

        var result = await sut.ImportCsv(fileMock);

        var badRequest = result as BadRequestObjectResult;
        badRequest.Should().NotBeNull();
        badRequest?.Value.Should().Be("Wrong data mapping.");

        //Assert.True(false);
    }
}
