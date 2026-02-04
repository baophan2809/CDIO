using api.Dtos.ThucDon;

namespace api.DTOs
{
    public class LoTrinhAnDTO
    {
        public int IdLoTrinh { get; set; }
        public string TenLoTrinh { get; set; } = string.Empty;
        public List<ThucDonDto> ThucDons { get; set; } = new List<ThucDonDto>();
    }
}