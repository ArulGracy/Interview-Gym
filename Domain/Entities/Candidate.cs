using ProIdentity.Domain.Entities;
using ProIdentity.Domain.Common;
using ProIdentity.Domain.ValueObjects;

namespace ProIdentity.Domain.Entities
{
    public class Candidate : BaseEntity
    {
        public string FullName { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }

        public string Username { get; set; }

        public string Bio { get; set; }

        public int TotalExperience { get; set; }

        public bool IsVerified { get; set; }

        public Address Address { get; set; }

        public ICollection<Education> Educations { get; set; } = new List<Education>();

        public ICollection<Experience> Experiences { get; set; } = new List<Experience>();

        public ICollection<Certification> Certifications { get; set; } = new List<Certification>();

        public ICollection<Skill> Skills { get; set; } = new List<Skill>();

        public ICollection<Document> Documents { get; set; } = new List<Document>();
    }
}
