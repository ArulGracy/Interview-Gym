using ProIdentity.Domain.Common;

namespace ProIdentity.Domain.Entities
{
    public class Certification : BaseEntity
    {
        public string Title { get; set; }

        public string IssuingOrganization { get; set; }

        public DateTime IssueDate { get; set; }

        public DateTime? ExpiryDate { get; set; }

        public bool IsVerified { get; set; }

        public Guid CandidateId { get; set; }

        public Candidate Candidate { get; set; }
    }
}
