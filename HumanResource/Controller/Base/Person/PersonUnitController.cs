using DAL.Repository;
using Entities.Basic.Personel;
using SystemManagment.Controller.Base;

namespace SystemManagment.Controller
{
    public class PersonUnitController : ApiControllerBase<Entities.Basic.Personel.PersonUnit>
    {
        public PersonUnitController(IRepository<PersonUnit> repository) : base(repository)
        {
        }
    }
}

