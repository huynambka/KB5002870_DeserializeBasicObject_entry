using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.Unity;

public abstract class OverrideCollection<TOverride, TKey, TValue> : ResolverOverride, IEnumerable<TOverride>, IEnumerable where TOverride : ResolverOverride
{
	private readonly CompositeResolverOverride overrides = new CompositeResolverOverride();

	public void Add(TKey key, TValue value)
	{
		overrides.Add(MakeOverride(key, value));
	}

	public override IDependencyResolverPolicy GetResolver(IBuilderContext context, Type dependencyType)
	{
		return overrides.GetResolver(context, dependencyType);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public IEnumerator<TOverride> GetEnumerator()
	{
		foreach (ResolverOverride o in overrides)
		{
			yield return (TOverride)o;
		}
	}

	protected abstract TOverride MakeOverride(TKey key, TValue value);
}
