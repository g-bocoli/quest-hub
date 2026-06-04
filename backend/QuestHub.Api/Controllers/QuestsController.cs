using Microsoft.AspNetCore.Mvc;
using QuestHub.Api.Models;

namespace QuestHub.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QuestsController : ControllerBase
{
    private static readonly List<Quest> Quests =
    [
        new Quest
        {
            Id = 1,
            Title = "Set up Quest Hub repository",
            Description = "Create the initial monorepo structure and README.",
            IsDone = true
        },
        new Quest
        {
            Id = 2,
            Title = "Create first API controller",
            Description = "Implement the QuestsController with in-memory data.",
            IsDone = false
        }
    ];

    [HttpGet]
    public ActionResult<IEnumerable<Quest>> GetAll()
    {
        return Ok(Quests);
    }

    [HttpGet("{id:int}")]
    public ActionResult<Quest> GetById(int id)
    {
        var quest = Quests.FirstOrDefault(q => q.Id == id);

        if (quest is null)
        {
            return NotFound();
        }

        return Ok(quest);
    }

    [HttpPost]
    public ActionResult<Quest> Create(Quest quest)
    {
        if (string.IsNullOrWhiteSpace(quest.Title))
        {
            return BadRequest("Title is required.");
        }

        var newQuest = new Quest
        {
            Id = Quests.Count == 0 ? 1 : Quests.Max(q => q.Id) + 1,
            Title = quest.Title,
            Description = quest.Description,
            IsDone = false,
            CreatedAt = DateTime.UtcNow
        };

        Quests.Add(newQuest);

        return CreatedAtAction(nameof(GetById), new { id = newQuest.Id }, newQuest);
    }

    [HttpPut("{id:int}/complete")]
    public ActionResult Complete(int id)
    {
        var quest = Quests.FirstOrDefault(q => q.Id == id);

        if (quest is null)
        {
            return NotFound();
        }

        quest.IsDone = true;

        return NoContent();
    }
}