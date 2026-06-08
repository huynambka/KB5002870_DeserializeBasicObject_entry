using System.Collections.Generic;

namespace Microsoft.Practices.ObjectBuilder2;

public class DependencyResolverTrackerPolicy : IDependencyResolverTrackerPolicy, IBuilderPolicy
{
	private List<object> keys = new List<object>();

	public void AddResolverKey(object key)
	{
		lock (keys)
		{
			keys.Add(key);
		}
	}

	public void RemoveResolvers(IPolicyList policies)
	{
		List<object> list = new List<object>();
		lock (keys)
		{
			list.AddRange(keys);
			keys.Clear();
		}
		foreach (object item in list)
		{
			policies.Clear<IDependencyResolverPolicy>(item);
		}
	}

	public static IDependencyResolverTrackerPolicy GetTracker(IPolicyList policies, object buildKey)
	{
		IDependencyResolverTrackerPolicy dependencyResolverTrackerPolicy = policies.Get<IDependencyResolverTrackerPolicy>(buildKey);
		if (dependencyResolverTrackerPolicy == null)
		{
			dependencyResolverTrackerPolicy = new DependencyResolverTrackerPolicy();
			policies.Set(dependencyResolverTrackerPolicy, buildKey);
		}
		return dependencyResolverTrackerPolicy;
	}

	public static void TrackKey(IPolicyList policies, object buildKey, object resolverKey)
	{
		IDependencyResolverTrackerPolicy tracker = GetTracker(policies, buildKey);
		tracker.AddResolverKey(resolverKey);
	}

	public static void RemoveResolvers(IPolicyList policies, object buildKey)
	{
		IDependencyResolverTrackerPolicy tracker = GetTracker(policies, buildKey);
		tracker.RemoveResolvers(policies);
	}
}
