using DAL.Repository;
using Entities.Basic.Personel;
using SystemManagment.Controller.Base;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;

namespace SMSAPI.Controller.Person
{
    public class PersonGroupController : ApiControllerBase<Entities.Basic.Personel.PersonGroup>
    {
        public PersonGroupController(IRepository<PersonGroup> repository) : base(repository)
        {
        }
    }
}
