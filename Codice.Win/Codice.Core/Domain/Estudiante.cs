namespace Codice.Core.Domain;

public class Estudiante
{
    public int Id { get; set; }
    public string Rut { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public bool ValidarEmail()
        => !string.IsNullOrWhiteSpace(Email) && Email.Contains("@") && Email.Contains(".");
}
