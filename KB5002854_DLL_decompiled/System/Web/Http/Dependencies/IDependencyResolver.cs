namespace System.Web.Http.Dependencies;

public interface IDependencyResolver : IDependencyScope, IDisposable
{
	IDependencyScope BeginScope();
}
