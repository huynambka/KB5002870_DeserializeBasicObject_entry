using System.Collections.Generic;
using System.Linq;
using System.Web.Http.Controllers;

namespace System.Web.Http.Filters;

public class ActionDescriptorFilterProvider : IFilterProvider
{
	public IEnumerable<FilterInfo> GetFilters(HttpConfiguration configuration, HttpActionDescriptor actionDescriptor)
	{
		if (configuration == null)
		{
			throw Error.ArgumentNull("configuration");
		}
		if (actionDescriptor == null)
		{
			throw Error.ArgumentNull("actionDescriptor");
		}
		IEnumerable<FilterInfo> first = from instance in actionDescriptor.ControllerDescriptor.GetFilters()
			select new FilterInfo(instance, FilterScope.Controller);
		IEnumerable<FilterInfo> second = from instance in actionDescriptor.GetFilters()
			select new FilterInfo(instance, FilterScope.Action);
		return first.Concat(second);
	}
}
