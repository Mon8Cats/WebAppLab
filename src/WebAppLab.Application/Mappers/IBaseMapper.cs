namespace WebAppLab.Application.Mappers;

public interface IBaseMapper<TSource, TDestination>
{
    TDestination Map(TSource source);

}

public interface IListMapper<TSource, TDestination> : IBaseMapper<TSource, TDestination>
{
    IEnumerable<TDestination> Map(IEnumerable<TSource> source);
}
