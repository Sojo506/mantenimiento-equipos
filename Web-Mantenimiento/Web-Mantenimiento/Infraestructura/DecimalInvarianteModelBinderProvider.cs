using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Web_Mantenimiento.Infraestructura;

public class DecimalInvarianteModelBinderProvider : IModelBinderProvider
{
    public IModelBinder? GetBinder(ModelBinderProviderContext context)
    {
        var tipo = Nullable.GetUnderlyingType(context.Metadata.ModelType) ?? context.Metadata.ModelType;
        return tipo == typeof(decimal) ? new DecimalInvarianteModelBinder() : null;
    }
}
