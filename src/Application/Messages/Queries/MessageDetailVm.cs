using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using chatApp.Domain.Entities;
using EScholar.Application.Common.Mappings;

namespace chatApp.Application.Messages.Queries;
internal class MessageDetailVm : IMapFrom<Message>
{
    public int MessageId { get; set; }
    public string? User { get; set; }
    public string? Text { get; set; }
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
}
