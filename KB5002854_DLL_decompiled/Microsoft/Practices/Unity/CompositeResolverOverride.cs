using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.Unity;

public class CompositeResolverOverride : ResolverOverride, IEnumerable<ResolverOverride>, IEnumerable
{
	private readonly List<ResolverOverride> overrides = new List<ResolverOverride>();

	public void Add(ResolverOverride newOverride)
	{
		overrides.Add(newOverride);
	}

	public void AddRange(IEnumerable<ResolverOverride> newOverrides)
	{
		overrides.AddRange(newOverrides);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public IEnumerator<ResolverOverride> GetEnumerator()
	{
		return overrides.GetEnumerator();
	}

	public override IDependencyResolverPolicy GetResolver(IBuilderContext context, Type dependencyType)
	{
		for (int num = overrides.Count() - 1; num >= 0; num--)
		{
			IDependencyResolverPolicy resolver = overrides[num].GetResolver(context, dependencyType);
			if (resolver != null)
			{
				return resolver;
			}
		}
		return null;
	}
}
