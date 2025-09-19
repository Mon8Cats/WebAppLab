namespace WebAppLab.Application.Mappers;

public interface IObjectMapper
{
    TTarget Map<TSource, TTarget>(TSource source) where TTarget : new();
    List<TTarget> MapList<TSource, TTarget>(List<TSource> sourceList) where TTarget : new();
}
