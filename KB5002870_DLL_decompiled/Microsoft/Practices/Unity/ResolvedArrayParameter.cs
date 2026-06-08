using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.Properties;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity;

public class ResolvedArrayParameter : TypedInjectionValue
{
	private readonly Type elementType;

	private readonly List<InjectionParameterValue> elementValues = new List<InjectionParameterValue>();

	public ResolvedArrayParameter(Type elementType, params object[] elementValues)
		: this(GetArrayType(elementType), elementType, elementValues)
	{
	}

	protected ResolvedArrayParameter(Type arrayParameterType, Type elementType, params object[] elementValues)
		: base(arrayParameterType)
	{
		Guard.ArgumentNotNull(elementType, "elementType");
		Guard.ArgumentNotNull(elementValues, "elementValues");
		this.elementType = elementType;
		this.elementValues.AddRange(InjectionParameterValue.ToParameters(elementValues));
		foreach (InjectionParameterValue elementValue in this.elementValues)
		{
			if (!elementValue.MatchesType(elementType))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.TypesAreNotAssignable, elementType, elementValue.ParameterTypeName));
			}
		}
	}

	public override IDependencyResolverPolicy GetResolverPolicy(Type typeToBuild)
	{
		Guard.ArgumentNotNull(typeToBuild, "typeToBuild");
		List<IDependencyResolverPolicy> list = new List<IDependencyResolverPolicy>();
		foreach (InjectionParameterValue elementValue in elementValues)
		{
			list.Add(elementValue.GetResolverPolicy(elementType));
		}
		return new ResolvedArrayWithElementsResolverPolicy(elementType, list.ToArray());
	}

	private static Type GetArrayType(Type elementType)
	{
		Guard.ArgumentNotNull(elementType, "elementType");
		return elementType.MakeArrayType();
	}
}
public class ResolvedArrayParameter<TElement> : ResolvedArrayParameter
{
	public ResolvedArrayParameter(params object[] elementValues)
		: base(typeof(TElement[]), typeof(TElement), elementValues)
	{
	}
}
