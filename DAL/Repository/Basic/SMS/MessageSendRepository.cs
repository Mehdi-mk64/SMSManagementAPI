using Common;
using Common.Utilities;
using Entities.Basic.SMS;
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DAL.Repository.Basic.SMS

{
    public class MessageSendRepository : Repository<MessageSend>
    {
        private MessageLogRepository _messageLogRepository;
        public MessageSendRepository(AppDbContext dbContext) : base(dbContext)
        {
            _messageLogRepository = new MessageLogRepository(dbContext);
        }



        public override Task AddAsync(MessageSend entity, CancellationToken cancellationToken, bool saveNow = true)
        {
            entity.InsertDateTime = DateTime.Now;
            if (entity.SendImportanceID == (byte)SendImportanceType.Important && entity.GSMSenderID == null)
            {
                throw new ArgumentException("Argument is empty : GSMSenderID");
            }
            var resaultMsg = base.AddAsync(entity, cancellationToken, saveNow);
            resaultMsg.Wait();
            MessageLog messageLog = new MessageLog
            {
                MessageSendID = entity.ID,
                ActionDateTime = entity.InsertDateTime,
                SendStatusID = (entity.SendImportanceID == (byte)SendImportanceType.ForceGSM ? (byte)Common.SendStatusType.SendGSM : (byte)Common.SendStatusType.NEWSMS),
                StatusCodeReturn = "InsertNew",
                SendActive = true,
                Description = "پیامک جدید"
            };

            var resaultlog = _messageLogRepository.AddAsync(messageLog, cancellationToken);
            return resaultMsg;
        }

        public override void Add(MessageSend entity, bool saveNow = true)
        {
            entity.InsertDateTime = DateTime.Now;
            base.Add(entity, saveNow);
            MessageLog messageLog = new MessageLog
            {
                MessageSendID = entity.ID,
                ActionDateTime = entity.InsertDateTime,
                SendStatusID = (entity.SendImportanceID == (byte)SendImportanceType.ForceGSM ? (byte)Common.SendStatusType.SendGSM : (byte)Common.SendStatusType.NEWSMS),
                StatusCodeReturn = "InsertNew",
                SendActive = true,
                Description = "پیامک جدید"
            };

            _messageLogRepository.Add(messageLog);
        }



    }
}
