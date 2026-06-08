using System;

namespace Microsoft.Ceres.NlpBase.Dictionaries;

internal sealed class CacheReference : WeakReference
{
	private object strongReference;

	public override object Target
	{
		get
		{
			return strongReference;
		}
		set
		{
			base.Target = value;
			strongReference = value;
		}
	}

	public CacheReference(object target)
		: base(target)
	{
		strongReference = target;
	}

	public CacheReference(object target, bool trackResurrection)
		: base(target, trackResurrection)
	{
		strongReference = target;
	}
}
