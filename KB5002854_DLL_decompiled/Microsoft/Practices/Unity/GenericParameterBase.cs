using System;
using System.Globalization;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.Properties;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity;

public abstract class GenericParameterBase : InjectionParameterValue
{
	private readonly string genericParameterName;

	private readonly bool isArray;

	private readonly string resolutionKey;

	public override string ParameterTypeName => genericParameterName;

	protected GenericParameterBase(string genericParameterName)
		: this(genericParameterName, null)
	{
	}

	protected GenericParameterBase(string genericParameterName, string resolutionKey)
	{
		Guard.ArgumentNotNull(genericParameterName, "genericParameterName");
		if (genericParameterName.EndsWith("[]", StringComparison.Ordinal) || genericParameterName.EndsWith("()", StringComparison.Ordinal))
		{
			this.genericParameterName = genericParameterName.Replace("[]", "").Replace("()", "");
			isArray = true;
		}
		else
		{
			this.genericParameterName = genericParameterName;
			isArray = false;
		}
		this.resolutionKey = resolutionKey;
	}

	public override bool MatchesType(Type t)
	{
		Guard.ArgumentNotNull(t, "t");
		if (!isArray)
		{
			if (t.IsGenericParameter)
			{
				return t.Name == genericParameterName;
			}
			return false;
		}
		if (t.IsArray && t.GetElementType().IsGenericParameter)
		{
			return t.GetElementType().Name == genericParameterName;
		}
		return false;
	}

	public override IDependencyResolverPolicy GetResolverPolicy(Type typeToBuild)
	{
		GuardTypeToBuildIsGeneric(typeToBuild);
		GuardTypeToBuildHasMatchingGenericParameter(typeToBuild);
		Type type = new ReflectionHelper(typeToBuild).GetNamedGenericParameter(genericParameterName);
		if (isArray)
		{
			type = type.MakeArrayType();
		}
		return DoGetResolverPolicy(type, resolutionKey);
	}

	protected abstract IDependencyResolverPolicy DoGetResolverPolicy(Type typeToResolve, string resolutionKey);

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
