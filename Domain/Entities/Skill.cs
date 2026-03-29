using ProIdentity.Domain.Common;

namespace ProIdentity.Domain.Entities
{
    public class Skill : BaseEntity
    {
        public string SkillName { get; set; }

        public int Level { get; set; } // 1–5 scale

        public Guid CandidateId { get; set; }

        public Candidate Candidate { get; set; }
    }
}
