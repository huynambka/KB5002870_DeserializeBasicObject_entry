using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace Microsoft.Extensions.DependencyInjection.ServiceLookup;

internal class ClosedIEnumerableService : IService
{
	private class CallSite : IServiceCallSite
	{
		private readonly Type _itemType;

		private readonly IServiceCallSite[] _serviceCallSites;

		public CallSite(Type itemType, IServiceCallSite[] serviceCallSites)
		{
			_itemType = itemType;
			_serviceCallSites = serviceCallSites;
		}

		public object Invoke(ServiceProvider provider)
		{
			Array array = Array.CreateInstance(_itemType, new int[1] { _serviceCallSites.Length });
			for (int i = 0; i < _serviceCallSites.Length; i++)
			{
				array.SetValue(_serviceCallSites[i].Invoke(provider), new int[1] { i });
			}
			return array;
		}

		public Expression Build(Expression provider)
		{
			return Expression.NewArrayInit(_itemType, _serviceCallSites.Select((IServiceCallSite callSite) => Expression.Convert(callSite.Build(provider), _itemType)));
		}
	}

	private readonly Type _itemType;

	private readonly ServiceEntry _serviceEntry;

	public IService Next { get; set; }

	public ServiceLifetime Lifetime => ServiceLifetime.Transient;

	public ClosedIEnumerableService(Type itemType, ServiceEntry entry)
	{
		_itemType = itemType;
		_serviceEntry = entry;
	}

	public IServiceCallSite CreateCallSite(ServiceProvider provider, ISet<Type> callSiteChain)
	{
		List<IServiceCallSite> list = new List<IServiceCallSite>();
		for (IService service = _serviceEntry.First; service != null; service = service.Next)
		{
			list.Add(provider.GetResolveCallSite(service, callSiteChain));
		}
		return new CallSite(_itemType, list.ToArray());
	}
}
