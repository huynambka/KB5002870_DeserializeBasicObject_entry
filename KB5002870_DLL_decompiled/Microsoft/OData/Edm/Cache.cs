using System;
using System.Threading;

namespace Microsoft.OData.Edm;

internal class Cache<TContainer, TProperty>
{
	private object value = CacheHelper.Unknown;

	public TProperty GetValue(TContainer container, Func<TContainer, TProperty> compute, Func<TContainer, TProperty> onCycle)
	{
		object obj = ((object)onCycle) ?? ((object)this);
		object obj2 = value;
		if (obj2 == CacheHelper.Unknown)
		{
			lock (obj)
			{
				if (value == CacheHelper.Unknown)
				{
					value = CacheHelper.CycleSentinel;
					TProperty val;
					try
					{
						val = compute(container);
					}
					catch
					{
						value = CacheHelper.Unknown;
						throw;
					}
					if (value == CacheHelper.CycleSentinel)
					{
						value = (((object)typeof(TProperty) == typeof(bool)) ? CacheHelper.BoxedBool((bool)(object)val) : ((object)val));
					}
				}
				obj2 = value;
			}
		}
		else if (obj2 == CacheHelper.CycleSentinel)
		{
			lock (obj)
			{
				if (value == CacheHelper.CycleSentinel)
				{
					value = CacheHelper.SecondPassCycleSentinel;
					try
					{
						compute(container);
					}
					catch
					{
						value = CacheHelper.CycleSentinel;
						throw;
					}
					if (value == CacheHelper.SecondPassCycleSentinel)
					{
						value = onCycle(container);
					}
				}
				else if (value == CacheHelper.Unknown)
				{
					return GetValue(container, compute, onCycle);
				}
				obj2 = value;
			}
		}
		else if (obj2 == CacheHelper.SecondPassCycleSentinel)
		{
			lock (obj)
			{
				if (value == CacheHelper.SecondPassCycleSentinel)
				{
					value = onCycle(container);
				}
				else if (value == CacheHelper.Unknown)
				{
					return GetValue(container, compute, onCycle);
				}
				obj2 = value;
			}
		}
		return (TProperty)obj2;
	}

	public void Clear(Func<TContainer, TProperty> onCycle)
	{
		bool lockTaken = false;
		object obj2 = default(object);
		try
		{
			object obj = ((object)onCycle) ?? ((object)this);
			obj2 = obj;
			Monitor.Enter(obj, ref lockTaken);
			if (value != CacheHelper.CycleSentinel && value != CacheHelper.SecondPassCycleSentinel)
			{
				value = CacheHelper.Unknown;
			}
		}
		finally
		{
			if (lockTaken)
			{
				Monitor.Exit(obj2);
			}
		}
	}
}
