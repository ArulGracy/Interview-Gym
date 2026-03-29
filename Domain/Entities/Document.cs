using ProIdentity.Domain.Common;

namespace ProIdentity.Domain.Entities
{
    public class Document : BaseEntity
    {
        public string FileName { get; set; }

        public string FilePath { get; set; }

        public string DocumentType { get; set; }

        public bool IsVerified { get; set; }

        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

        public Guid CandidateId { get; set; }

        public Candidate Candidate { get; set; }
    }
}
