using System.ComponentModel.DataAnnotations;

namespace Autos.Api.Dtos.Input
{
    public class MarcasAutoInputDTO
    {
        [Required(ErrorMessage = "Form.Error.Required")]
        public string Name { get; set; } =string.Empty;
        [Required(ErrorMessage = "Form.Error.Required")]
        public string Description { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
