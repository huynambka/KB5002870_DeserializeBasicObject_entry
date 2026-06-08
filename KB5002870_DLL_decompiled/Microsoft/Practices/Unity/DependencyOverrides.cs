using System;

namespace Microsoft.Practices.Unity;

public class DependencyOverrides : OverrideCollection<DependencyOverride, Type, object>
{
	protected override DependencyOverride MakeOverride(Type key, object value)
	{
		return new DependencyOverride(key, value);
	}
}
