using Lib.Repository.Entities;
using Lib.Repository.Repository;
using Lib.Repository.Services;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;


public class BattleExtendedController : BaseApiController
{
    private readonly IBattleOfMonstersRepository _repository;
    public BattleExtendedController(IBattleOfMonstersRepository repository)
    {
        _repository = repository;
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult> Add([FromBody] Battle battle)
    {
        if (battle.MonsterA == null || battle.MonsterB == null)
        {
            return BadRequest("Missing ID");
        }

        Monster monsterA = await _repository.Monsters.FindAsync(battle.MonsterA.Value);
        Monster monsterB = await _repository.Monsters.FindAsync(battle.MonsterB.Value);

        if (monsterA == null || monsterB == null)
        {
            return NotFound("One or both monsters not found.");
        }
        Monster winner = BattleExtendedService.BattleResult(monsterA, monsterB);


        Battle battleAdd = new Battle()
        {
            MonsterA = monsterA.Id,
            MonsterB = monsterB.Id,
            Winner = winner.Id,
            MonsterARelation = monsterA,
            MonsterBRelation = monsterB,
            WinnerRelation = winner
        };
        await _repository.Battles.AddAsync(battleAdd);
        await _repository.Save();
        return Ok(winner);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult> Remove(int id)
    {
        var existingBattle = await _repository.Battles.FindAsync(id);
        if (existingBattle == null)
        {
            return NotFound($"The battle with ID = {id} not found.");
        }
        await _repository.Battles.RemoveAsync(id);
        await _repository.Save();
        return Ok();
    }
}
