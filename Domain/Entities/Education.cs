using ProIdentity.Domain.Common;

namespace ProIdentity.Domain.Entities
{
    public class Education : BaseEntity
    {
        public string Institution { get; set; }

        public string Degree { get; set; }

        public string FieldOfStudy { get; set; }

        public DateTime StartYear { get; set; }

        public DateTime EndYear { get; set; }

        public bool IsVerified { get; set; }

        public Guid CandidateId { get; set; }

        public Candidate Candidate { get; set; }
    }
}
