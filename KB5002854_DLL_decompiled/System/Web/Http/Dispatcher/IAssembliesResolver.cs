using System.Collections.Generic;
using System.Reflection;

namespace System.Web.Http.Dispatcher;

public interface IAssembliesResolver
{
	ICollection<Assembly> GetAssemblies();
}
