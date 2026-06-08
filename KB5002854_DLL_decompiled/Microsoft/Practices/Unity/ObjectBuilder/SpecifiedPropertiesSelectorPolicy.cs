using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity.ObjectBuilder;

public class SpecifiedPropertiesSelectorPolicy : IPropertySelectorPolicy, IBuilderPolicy
{
	private readonly List<Pair<PropertyInfo, InjectionParameterValue>> propertiesAndValues = new List<Pair<PropertyInfo, InjectionParameterValue>>();

	public void AddPropertyAndValue(PropertyInfo property, InjectionParameterValue value)
	{
		propertiesAndValues.Add(Pair.Make(property, value));
	}

	public IEnumerable<SelectedProperty> SelectProperties(IBuilderContext context, IPolicyList resolverPolicyDestination)
	{
		Type typeToBuild = context.BuildKey.Type;
		ReflectionHelper currentTypeReflector = new ReflectionHelper(context.BuildKey.Type);
		foreach (Pair<PropertyInfo, InjectionParameterValue> pair in propertiesAndValues)
		{
			PropertyInfo currentProperty = pair.First;
			if (new ReflectionHelper(pair.First.DeclaringType).IsOpenGeneric)
			{
				currentProperty = currentTypeReflector.Type.GetProperty(currentProperty.Name);
			}
			string key = Guid.NewGuid().ToString();
			resolverPolicyDestination.Set(pair.Second.GetResolverPolicy(typeToBuild), key);
			yield return new SelectedProperty(currentProperty, key);
		}
	}
}
