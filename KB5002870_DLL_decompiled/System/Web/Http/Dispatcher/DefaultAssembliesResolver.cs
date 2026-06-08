using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace System.Web.Http.Dispatcher;

public class DefaultAssembliesResolver : IAssembliesResolver
{
	public virtual ICollection<Assembly> GetAssemblies()
	{
		return AppDomain.CurrentDomain.GetAssemblies().ToList();
	}
}
