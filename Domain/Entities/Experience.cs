using ProIdentity.Domain.Common;

namespace ProIdentity.Domain.Entities
{
    public class Experience : BaseEntity
    {
        public string CompanyName { get; set; }

        public string Role { get; set; }

        public string Description { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public bool IsVerified { get; set; }

        public Guid CandidateId { get; set; }

        public Candidate Candidate { get; set; }
    }
}
