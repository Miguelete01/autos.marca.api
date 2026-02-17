using System.ComponentModel.DataAnnotations;

namespace Autos.Api.Dtos.Output
{
    public class MarcaAutoOutputDTO
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
