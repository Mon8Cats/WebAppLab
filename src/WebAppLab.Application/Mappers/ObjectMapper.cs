namespace WebAppLab.Application.Mappers;


public class ObjectMapper : IObjectMapper
{
    public TTarget Map<TSource, TTarget>(TSource source) where TTarget : new()
    {
        var target = new TTarget();
        var sourceProps = typeof(TSource).GetProperties();
        var targetProps = typeof(TTarget).GetProperties();

        foreach (var sourceProp in sourceProps)
        {
            //var targetProp = targetProps.FirstOrDefault(p => p.Name == sourceProp.Name);
            var targetProp = targetProps.FirstOrDefault(p => p.Name == sourceProp.Name && p.Name.Length == sourceProp.Name.Length);
            if (targetProp == null || !targetProp.CanWrite) continue;

            var sourceValue = sourceProp.GetValue(source);
            var sourceType = sourceProp.PropertyType;
            var targetType = targetProp.PropertyType;

            try
            {
                // Exact type match or nullable compatibility
                if (targetType == sourceType ||
                    Nullable.GetUnderlyingType(targetType) == sourceType ||
                    Nullable.GetUnderlyingType(sourceType) == targetType)
                {
                    targetProp.SetValue(target, sourceValue);
                }
                // Assignable types (e.g., base class or interface)
                else if (sourceValue != null && targetType.IsAssignableFrom(sourceType))
                {
                    targetProp.SetValue(target, sourceValue);
                }
                // Attempt type conversion
                else if (sourceValue != null)
                {
                    var convertedValue = Convert.ChangeType(sourceValue, Nullable.GetUnderlyingType(targetType) ?? targetType);
                    targetProp.SetValue(target, convertedValue);
                }
            }
            catch (Exception ex)
            {
                // Optional: log or handle conversion errors
                Console.WriteLine($"Mapping failed for property '{sourceProp.Name}' → '{targetProp.Name}': {ex.Message}");
            }
        }

        return target;
    }

    public List<TTarget> MapList<TSource, TTarget>(List<TSource> sourceList) where TTarget : new()
    {
        return sourceList.Select(Map<TSource, TTarget>).ToList();
    }
}
