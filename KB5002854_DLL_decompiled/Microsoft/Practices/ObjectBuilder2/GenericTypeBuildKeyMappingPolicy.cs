using System;
using System.Globalization;
using Microsoft.Practices.Unity.Properties;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.ObjectBuilder2;

public class GenericTypeBuildKeyMappingPolicy : IBuildKeyMappingPolicy, IBuilderPolicy
{
	private readonly NamedTypeBuildKey destinationKey;

	private Type DestinationType => destinationKey.Type;

	public GenericTypeBuildKeyMappingPolicy(NamedTypeBuildKey destinationKey)
	{
		Guard.ArgumentNotNull(destinationKey, "destinationKey");
		if (!destinationKey.Type.IsGenericTypeDefinition)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.MustHaveOpenGenericType, destinationKey.Type.Name));
		}
		this.destinationKey = destinationKey;
	}

	public NamedTypeBuildKey Map(NamedTypeBuildKey buildKey, IBuilderContext context)
	{
		Guard.ArgumentNotNull(buildKey, "buildKey");
		Type type = buildKey.Type;
		GuardSameNumberOfGenericArguments(type);
		Type[] genericArguments = type.GetGenericArguments();
		Type type2 = destinationKey.Type.MakeGenericType(genericArguments);
		return new NamedTypeBuildKey(type2, destinationKey.Name);
	}

	private void GuardSameNumberOfGenericArguments(Type sourceType)
	{
		if (sourceType.GetGenericArguments().Length != DestinationType.GetGenericArguments().Length)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.MustHaveSameNumberOfGenericArguments, sourceType.Name, DestinationType.Name), "sourceType");
		}
	}
}
