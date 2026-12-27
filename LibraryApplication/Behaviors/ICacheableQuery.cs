namespace LibraryApplication.Behaviors;

public interface ICacheableQuery
{
    string CacheKey { get; }          
    TimeSpan? CacheDuration { get; }  
}