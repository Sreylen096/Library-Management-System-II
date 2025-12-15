using ProjectLibrary.Models;

namespace ProjectLibrary.Factories
{
    public class MemberFactory : PersonFactory
    {
        public override Person CreatePerson() => new Member();
    }
}
