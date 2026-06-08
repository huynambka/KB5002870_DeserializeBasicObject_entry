using System;
using System.Collections.Generic;
using Microsoft.Ceres.Diagnostics;

namespace Microsoft.Ceres.NlpBase.WordBreaker;

internal class ReclaimingComInstanceOnDemandPool<TInterface, TContext> : ComInstanceOnDemandPool<TInterface> where TInterface : class where TContext : class
{
	private readonly List<KeyValuePair<TInterface, WeakReference>> dutyRoster = new List<KeyValuePair<TInterface, WeakReference>>();

	internal int TotalReclaimedInstances { get; private set; }

	internal new int NumberOfExistingInstances => base.NumberOfAvailableInstances + dutyRoster.Count;

	internal ReclaimingComInstanceOnDemandPool(IComResource<TInterface> config)
		: base(config)
	{
	}

	internal TInterface Get(TContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		TInterface val = Get();
		lock (dutyRoster)
		{
			dutyRoster.Add(new KeyValuePair<TInterface, WeakReference>(val, new WeakReference(context)));
			return val;
		}
	}

	internal void Return(TInterface instance, TContext context)
	{
		lock (dutyRoster)
		{
			int num = dutyRoster.FindIndex((KeyValuePair<TInterface, WeakReference> x) => x.Key == instance);
			if (-1 != num)
			{
				dutyRoster.RemoveAt(num);
			}
			else
			{
				ULS.SendTraceTag(2220115u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)10, ComInstanceOnDemandPool<TInterface>.ComponentName + ": Could not find returned instance in duty roster as expected!");
			}
			Return(instance);
		}
	}

	private int ReclaimStrayInstances()
	{
		List<int> list = new List<int>();
		for (int i = 0; i < dutyRoster.Count; i++)
		{
			WeakReference value = dutyRoster[i].Value;
			if (!value.IsAlive)
			{
				Return(dutyRoster[i].Key);
				list.Add(i);
				TotalReclaimedInstances++;
			}
		}
		for (int num = list.Count - 1; num >= 0; num--)
		{
			dutyRoster.RemoveAt(num);
		}
		return list.Count;
	}

	protected override void LoadAndInitializeInstances(int howMany)
	{
		int num = ReclaimStrayInstances();
		if (num < 1)
		{
			base.LoadAndInitializeInstances(howMany);
		}
	}
}
