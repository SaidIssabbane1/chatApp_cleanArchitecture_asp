using chatApp.Application.Common.Security;
using chatApp.Application.Messages.Commands.SendMessage;
using chatApp.Application.Messages.Queries;
using Microsoft.AspNetCore.Mvc;

namespace chatApp.Web.Controllers;

[Authorize]
public class MessagesController : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetMessages()
    {
        var messages = await Mediator.Send(new GetMessagesQuery());
        return Ok(messages);
    }

    [HttpPost]
    public async Task<IActionResult> Send([FromBody] SendMessageCommand command)
    {
        var messageId = await Mediator.Send(command);
        return Ok(messageId);
    }
}
