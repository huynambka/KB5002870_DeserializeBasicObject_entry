using System.Collections.Generic;

namespace System.Web.Http.Controllers;

public class ControllerServices : ServicesContainer
{
	private Dictionary<Type, object> _overrideSingle;

	private Dictionary<Type, List<object>> _overrideMulti;

	private readonly ServicesContainer _parent;

	public ControllerServices(ServicesContainer parent)
	{
		if (parent == null)
		{
			throw Error.ArgumentNull("parent");
		}
		_parent = parent;
	}

	public override bool IsSingleService(Type serviceType)
	{
		return _parent.IsSingleService(serviceType);
	}

	public override object GetService(Type serviceType)
	{
		if (_overrideSingle != null && _overrideSingle.TryGetValue(serviceType, out var value))
		{
			return value;
		}
		return _parent.GetService(serviceType);
	}

	public override IEnumerable<object> GetServices(Type serviceType)
	{
		if (_overrideMulti != null && _overrideMulti.TryGetValue(serviceType, out var value))
		{
			return value;
		}
		return _parent.GetServices(serviceType);
	}

	protected override void ReplaceSingle(Type serviceType, object service)
	{
		if (_overrideSingle == null)
		{
			_overrideSingle = new Dictionary<Type, object>();
		}
		_overrideSingle[serviceType] = service;
	}

	protected override void ClearSingle(Type serviceType)
	{
		if (_overrideSingle != null)
		{
			_overrideSingle.Remove(serviceType);
		}
	}

	protected override List<object> GetServiceInstances(Type serviceType)
	{
		if (_overrideMulti == null)
		{
			_overrideMulti = new Dictionary<Type, List<object>>();
		}
		if (!_overrideMulti.TryGetValue(serviceType, out var value))
		{
			value = new List<object>(_parent.GetServices(serviceType));
			_overrideMulti[serviceType] = value;
		}
		return value;
	}
}
