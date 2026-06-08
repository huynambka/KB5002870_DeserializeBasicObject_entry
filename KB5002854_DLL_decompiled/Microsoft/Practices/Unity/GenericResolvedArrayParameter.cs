using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.Properties;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity;

public class GenericResolvedArrayParameter : InjectionParameterValue
{
	private readonly string genericParameterName;

	private readonly List<InjectionParameterValue> elementValues = new List<InjectionParameterValue>();

	public override string ParameterTypeName => genericParameterName + "[]";

	public GenericResolvedArrayParameter(string genericParameterName, params object[] elementValues)
	{
		Guard.ArgumentNotNull(genericParameterName, "genericParameterName");
		this.genericParameterName = genericParameterName;
		this.elementValues.AddRange(InjectionParameterValue.ToParameters(elementValues));
	}

	public override bool MatchesType(Type t)
	{
		Guard.ArgumentNotNull(t, "t");
		if (!t.IsArray || t.GetArrayRank() != 1)
		{
			return false;
		}
		Type elementType = t.GetElementType();
		if (elementType.IsGenericParameter)
		{
			return elementType.Name == genericParameterName;
		}
		return false;
	}

	public override IDependencyResolverPolicy GetResolverPolicy(Type typeToBuild)
	{
		GuardTypeToBuildIsGeneric(typeToBuild);
		GuardTypeToBuildHasMatchingGenericParameter(typeToBuild);
		Type namedGenericParameter = new ReflectionHelper(typeToBuild).GetNamedGenericParameter(genericParameterName);
		List<IDependencyResolverPolicy> list = new List<IDependencyResolverPolicy>();
		foreach (InjectionParameterValue elementValue in elementValues)
		{
			list.Add(elementValue.GetResolverPolicy(typeToBuild));
		}
		return new ResolvedArrayWithElementsResolverPolicy(namedGenericParameter, list.ToArray());
	}

	private void GuardTypeToBuildIsGeneric(Type typeToBuild)
	{
		if (!typeToBuild.IsGenericType)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.NotAGenericType, typeToBuild.Name, genericParameterName));
		}
	}

	private void GuardTypeToBuildHasMatchingGenericParameter(Type typeToBuild)
	{
		Type[] genericArguments = typeToBuild.GetGenericTypeDefinition().GetGenericArguments();
		foreach (Type type in genericArguments)
		{
			if (type.Name == genericParameterName)
			{
				return;
			}
		}
		throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.NoMatchingGenericArgument, typeToBuild.Name, genericParameterName));
	}
}
