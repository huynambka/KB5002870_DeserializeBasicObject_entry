using System;

namespace Cobalt;

public sealed class MetricCollector : IDisposable
{
	private readonly IDisposable _ensureCallContextForCurrentThread;

	public PropertyBag PropertyBag { get; private set; }

	public MetricCollector()
		: this(new PropertyBag())
	{
	}

	public MetricCollector(PropertyBag propertyBag)
	{
		PropertyBag = propertyBag;
		_ensureCallContextForCurrentThread = CallContext.Ensure();
		PropertyBagMultiplexer propertyBagMultiplexer = CallContext.Current.GetObject<PropertyBagMultiplexer>();
		if (propertyBagMultiplexer == null)
		{
			propertyBagMultiplexer = new PropertyBagMultiplexer();
			CallContext.Current.SetObject(propertyBagMultiplexer);
		}
		propertyBagMultiplexer.Add(PropertyBag);
	}

	public static void NumericIncrement(string id)
	{
		if (CallContext.Current != null)
		{
			CallContext.Current.GetObject<PropertyBagMultiplexer>()?.NumericAdd(id, new UInt64PropertyValue(1uL));
		}
	}

	public static void NumericAdd(string id, ulong value)
	{
		if (CallContext.Current != null)
		{
			CallContext.Current.GetObject<PropertyBagMultiplexer>()?.NumericAdd(id, new UInt64PropertyValue(value));
		}
	}

	public static void NumericAdd(string id, long value)
	{
		if (CallContext.Current != null)
		{
			CallContext.Current.GetObject<PropertyBagMultiplexer>()?.NumericAdd(id, new Int64PropertyValue(value));
		}
	}

	public static void NumericAdd(string id, NumericPropertyValue value)
	{
		if (CallContext.Current != null)
		{
			CallContext.Current.GetObject<PropertyBagMultiplexer>()?.NumericAdd(id, value);
		}
	}

	public static void NumericAdd(PropertyBag propertyBag)
	{
		if (CallContext.Current != null)
		{
			CallContext.Current.GetObject<PropertyBagMultiplexer>()?.NumericAdd(propertyBag);
		}
	}

	public void Dispose()
	{
		if (_ensureCallContextForCurrentThread != null)
		{
			CallContext.Current.GetObject<PropertyBagMultiplexer>()?.Remove(PropertyBag);
			_ensureCallContextForCurrentThread.Dispose();
		}
	}
}
