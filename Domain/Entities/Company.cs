using ProIdentity.Domain.Common;

namespace ProIdentity.Domain.Entities
{
    public class Company : BaseEntity
    {
        public string Name { get; set; }

        public string Email { get; set; }

        public string Website { get; set; }

        public string Description { get; set; }

        public bool IsVerified { get; set; }
    }
}
