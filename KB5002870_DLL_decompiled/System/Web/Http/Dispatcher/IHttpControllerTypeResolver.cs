using System.Collections.Generic;

namespace System.Web.Http.Dispatcher;

public interface IHttpControllerTypeResolver
{
	ICollection<Type> GetControllerTypes(IAssembliesResolver assembliesResolver);
}
