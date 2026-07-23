using DAL.Repository;
using Entities.Basic.Personel;
using Entities.Basic.SMS;
using SystemManagment.Controller.Base;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;

namespace SMSAPI.Controller.SMS
{
    public class MessageSendController : ApiControllerBase<Entities.Basic.SMS.MessageSend>
    {
        public MessageSendController(IRepository<MessageSend> repository) : base(repository)
        {
        }
        public override Task<IActionResult> Create(MessageSend instance, CancellationToken cancellationToken)
        {
            return base.Create(instance, cancellationToken);
        }
    }
}
