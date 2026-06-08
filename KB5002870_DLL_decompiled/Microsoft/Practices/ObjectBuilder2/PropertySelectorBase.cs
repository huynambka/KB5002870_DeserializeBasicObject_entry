using System;
using System.Collections.Generic;
using System.Reflection;

namespace Microsoft.Practices.ObjectBuilder2;

public abstract class PropertySelectorBase<TResolutionAttribute> : IPropertySelectorPolicy, IBuilderPolicy where TResolutionAttribute : Attribute
{
	public virtual IEnumerable<SelectedProperty> SelectProperties(IBuilderContext context, IPolicyList resolverPolicyDestination)
	{
		Type t = context.BuildKey.Type;
		try
		{
			PropertyInfo[] properties = t.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.SetProperty);
			foreach (PropertyInfo prop in properties)
			{
				if (prop.GetIndexParameters().Length == 0 && prop.CanWrite && prop.IsDefined(typeof(TResolutionAttribute), inherit: false))
				{
					yield return CreateSelectedProperty(context, resolverPolicyDestination, prop);
				}
			}
		}
		finally
		{
		}
	}

	private SelectedProperty CreateSelectedProperty(IBuilderContext context, IPolicyList resolverPolicyDestination, PropertyInfo property)
	{
		string text = Guid.NewGuid().ToString();
		SelectedProperty result = new SelectedProperty(property, text);
		resolverPolicyDestination.Set(CreateResolver(property), text);
		DependencyResolverTrackerPolicy.TrackKey(context.PersistentPolicies, context.BuildKey, text);
		return result;
	}

	protected abstract IDependencyResolverPolicy CreateResolver(PropertyInfo property);
}
