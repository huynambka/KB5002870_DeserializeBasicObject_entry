using System;

namespace Microsoft.OData;

internal sealed class SimpleLazy<T>
{
	private readonly object mutex;

	private readonly Func<T> factory;

	private T value;

	private bool valueCreated;

	internal T Value
	{
		get
		{
			if (!valueCreated)
			{
				if (mutex != null)
				{
					lock (mutex)
					{
						if (!valueCreated)
						{
							CreateValue();
						}
					}
				}
				else
				{
					CreateValue();
				}
			}
			return value;
		}
	}

	internal SimpleLazy(Func<T> factory)
		: this(factory, isThreadSafe: false)
	{
	}

	internal SimpleLazy(Func<T> factory, bool isThreadSafe)
	{
		this.factory = factory;
		valueCreated = false;
		if (isThreadSafe)
		{
			mutex = new object();
		}
	}

	private void CreateValue()
	{
		value = factory();
		valueCreated = true;
	}
}
