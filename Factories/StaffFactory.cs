using ProjectLibrary.Models;

namespace ProjectLibrary.Factories
{
    public class StaffFactory : PersonFactory
    {
        public override Person CreatePerson() => new Staff();
    }
}
