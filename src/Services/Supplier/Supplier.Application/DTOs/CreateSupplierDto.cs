using System.ComponentModel.DataAnnotations;

namespace Supplier.Application.DTOs;

public class CreateSupplierDto
{
    [Required(ErrorMessage = "O nome é obrigatório")]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "O documento é obrigatório")]
    [StringLength(20)]
    public string Document { get; set; } = string.Empty;

    [Required(ErrorMessage = "O e-mail é obrigatório")]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [StringLength(20)]
    public string Phone { get; set; } = string.Empty;
}
