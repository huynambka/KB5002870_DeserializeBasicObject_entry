using System;
using System.Collections.Generic;

namespace Microsoft.Practices.Unity;

public class PerThreadLifetimeManager : LifetimeManager
{
	[ThreadStatic]
	private static Dictionary<Guid, object> values;

	private readonly Guid key;

	public PerThreadLifetimeManager()
	{
		key = Guid.NewGuid();
	}

	public override object GetValue()
	{
		EnsureValues();
		values.TryGetValue(key, out var value);
		return value;
	}

	public override void SetValue(object newValue)
	{
		EnsureValues();
		values[key] = newValue;
	}

	public override void RemoveValue()
	{
	}

	private static void EnsureValues()
	{
		if (values == null)
		{
			values = new Dictionary<Guid, object>();
		}
	}
}
