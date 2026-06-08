using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.ObjectBuilder;
using Microsoft.Practices.Unity.Properties;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity;

public class InjectionConstructor : InjectionMember
{
	private readonly List<InjectionParameterValue> parameterValues;

	public InjectionConstructor(params object[] parameterValues)
	{
		this.parameterValues = InjectionParameterValue.ToParameters(parameterValues).ToList();
	}

	public override void AddPolicies(Type serviceType, Type implementationType, string name, IPolicyList policies)
	{
		ConstructorInfo ctor = FindConstructor(implementationType);
		policies.Set((IConstructorSelectorPolicy)new SpecifiedConstructorSelectorPolicy(ctor, parameterValues.ToArray()), (object)new NamedTypeBuildKey(implementationType, name));
	}

	private ConstructorInfo FindConstructor(Type typeToCreate)
	{
		ParameterMatcher parameterMatcher = new ParameterMatcher(parameterValues);
		ConstructorInfo[] constructors = typeToCreate.GetConstructors();
		foreach (ConstructorInfo constructorInfo in constructors)
		{
			if (parameterMatcher.Matches(constructorInfo.GetParameters()))
			{
				return constructorInfo;
			}
		}
		string text = string.Join(", ", parameterValues.Select((InjectionParameterValue p) => p.ParameterTypeName).ToArray());
		throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.NoSuchConstructor, typeToCreate.FullName, text));
	}
}
