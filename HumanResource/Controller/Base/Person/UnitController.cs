using DAL.Repository;
using Entities.Basic.Personel;
using SystemManagment.Controller.Base;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;

namespace SMSAPI.Controller.Person
{
    public class UnitController : ApiControllerBase<Entities.Basic.Personel.Unit>
    {
        public UnitController(IRepository<Unit> repository) : base(repository)
        {
        }
    }
}
