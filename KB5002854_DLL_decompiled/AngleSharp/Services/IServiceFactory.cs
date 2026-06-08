namespace AngleSharp.Services;

public interface IServiceFactory
{
	TService Create<TService>(IBrowsingContext context);
}
