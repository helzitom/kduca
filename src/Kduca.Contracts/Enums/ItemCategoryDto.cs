namespace Kduca.Contracts.Enums;

/// <summary>Categoría de elemento tal como la ve el cliente. Los valores numéricos son estables.</summary>
public enum ItemCategoryDto
{
    /// <summary>Producto de consumo o alimento.</summary>
    Producto = 0,

    /// <summary>Documento con fecha de vencimiento.</summary>
    Documento = 1,

    /// <summary>Recibo o garantía.</summary>
    Recibo = 2,

    /// <summary>Cualquier otro elemento.</summary>
    Otro = 3
}