namespace Enversoft_MiniProject.Models.DTOs;

public class CreateSupplierDto
{
    public int Code { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Telephone { get; set; } = string.Empty;
}
