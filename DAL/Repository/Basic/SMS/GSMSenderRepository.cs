
using Entities.Basic.SMS;
using System.Linq;

namespace DAL.Repository.Basic.SMS

{
    public class GSMSenderRepository : Repository<Entities.Basic.SMS.GSMSender>
    {
        
        public GSMSenderRepository(AppDbContext dbContext) : base(dbContext)
        {
        }
        public GSMSender GetByName(string gsmSenderTitle)
        {
            return Table.Where(w => w.Title == gsmSenderTitle).FirstOrDefault<GSMSender>();
        }
    }
}
