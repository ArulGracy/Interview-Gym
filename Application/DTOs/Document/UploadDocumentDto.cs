namespace ProIdentity.Application.DTOs.Document
{
    public class UploadDocumentDto
    {
        public string FileName { get; set; }

        public string FilePath { get; set; }

        public string DocumentType { get; set; }

        public Guid CandidateId { get; set; }
    }
}
