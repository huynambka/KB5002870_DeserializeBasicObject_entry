using System;
using System.Globalization;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.Properties;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity;

public class OptionalDependencyResolverPolicy : IDependencyResolverPolicy, IBuilderPolicy
{
	private readonly Type type;

	private readonly string name;

	public Type DependencyType => type;

	public string Name => name;

	public OptionalDependencyResolverPolicy(Type type, string name)
	{
		Guard.ArgumentNotNull(type, "type");
		if (type.IsValueType)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.OptionalDependenciesMustBeReferenceTypes, type.Name));
		}
		this.type = type;
		this.name = name;
	}

	public OptionalDependencyResolverPolicy(Type type)
		: this(type, null)
	{
	}

	public object Resolve(IBuilderContext context)
	{
		Guard.ArgumentNotNull(context, "context");
		NamedTypeBuildKey newBuildKey = new NamedTypeBuildKey(type, name);
		try
		{
			return context.NewBuildUp(newBuildKey);
		}
		catch (Exception)
		{
			return null;
		}
	}
}
