using System.Collections.Generic;

namespace System.Web.Http.Dependencies;

public interface IDependencyScope : IDisposable
{
	object GetService(Type serviceType);

	IEnumerable<object> GetServices(Type serviceType);
}
