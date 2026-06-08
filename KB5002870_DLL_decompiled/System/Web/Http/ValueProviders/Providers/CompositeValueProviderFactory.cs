using System.Collections.Generic;
using System.Linq;
using System.Web.Http.Controllers;

namespace System.Web.Http.ValueProviders.Providers;

public class CompositeValueProviderFactory : ValueProviderFactory
{
	private ValueProviderFactory[] _factories;

	public CompositeValueProviderFactory(IEnumerable<ValueProviderFactory> factories)
	{
		_factories = factories.ToArray();
	}

	public override IValueProvider GetValueProvider(HttpActionContext actionContext)
	{
		return GetValueProvider(actionContext, _factories);
	}

	internal static IValueProvider GetValueProvider(HttpActionContext actionContext, ValueProviderFactory[] factories)
	{
		if (factories.Length == 1)
		{
			IValueProvider valueProvider = factories[0].GetValueProvider(actionContext);
			if (valueProvider != null)
			{
				return valueProvider;
			}
		}
		List<IValueProvider> list = new List<IValueProvider>();
		foreach (ValueProviderFactory valueProviderFactory in factories)
		{
			IValueProvider valueProvider2 = valueProviderFactory.GetValueProvider(actionContext);
			if (valueProvider2 != null)
			{
				list.Add(valueProvider2);
			}
		}
		if (list.Count == 1)
		{
			return list[0];
		}
		return new CompositeValueProvider(list);
	}
}
