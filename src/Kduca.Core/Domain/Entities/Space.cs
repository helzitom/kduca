using System.Security.Cryptography;

namespace Kduca.Core.Domain.Entities;

/// <summary>Espacio de datos: privado, o compartido mediante un código.</summary>
public class Space
{
    /// <summary>Identificador único del espacio.</summary>
    public Guid Id { get; private set; } = Guid.NewGuid();

    /// <summary>Nombre del espacio.</summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>Indica si el espacio se puede unir con código.</summary>
    public bool IsShared { get; private set; }

    /// <summary>Código para unirse. Es nulo si el espacio es privado.</summary>
    public string? ShareCode { get; private set; }

    /// <summary>Crea un espacio. Si es compartido, genera su código.</summary>
    /// <param name="name">Nombre del espacio.</param>
    /// <param name="isShared">True si se comparte con código.</param>
    public Space(string name, bool isShared)
    {
        // El nombre es obligatorio
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("El nombre del espacio es obligatorio.", nameof(name));

        Name = name.Trim();

        // Solo los espacios compartidos reciben código
        if (isShared) EnableSharing();
    }

    /// <summary>Constructor sin parámetros requerido por EF Core.</summary>
    private Space() { }

    /// <summary>Activa el compartir y genera un código nuevo.</summary>
    public void EnableSharing()
    {
        IsShared = true;
        ShareCode = GenerateCode();
    }

    /// <summary>Genera un código con formato KD-XXXXXX.</summary>
    /// <returns>Código aleatorio en hexadecimal.</returns>
    private static string GenerateCode()
    {
        // 3 bytes criptográficamente seguros equivalen a 6 caracteres hexadecimales
        var bytes = RandomNumberGenerator.GetBytes(3);
        return $"KD-{Convert.ToHexString(bytes)}";
    }
}