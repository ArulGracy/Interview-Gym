namespace ProIdentity.Application.DTOs.Candidate
{
    public class CandidateResponseDto
    {
        public Guid Id { get; set; }

        public string FullName { get; set; }

        public string Email { get; set; }

        public string Username { get; set; }

        public bool IsVerified { get; set; }
    }
}
