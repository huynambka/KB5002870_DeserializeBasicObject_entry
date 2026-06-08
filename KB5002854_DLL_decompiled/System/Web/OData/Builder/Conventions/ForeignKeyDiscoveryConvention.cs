using System.Collections.Generic;
using System.Linq;
using System.Web.Http;

namespace System.Web.OData.Builder.Conventions;

internal class ForeignKeyDiscoveryConvention : IEdmPropertyConvention<NavigationPropertyConfiguration>, IEdmPropertyConvention, IConvention
{
	public void Apply(PropertyConfiguration edmProperty, StructuralTypeConfiguration structuralTypeConfiguration, ODataConventionModelBuilder model)
	{
		if (edmProperty == null)
		{
			throw Error.ArgumentNull("edmProperty");
		}
		if (edmProperty is NavigationPropertyConfiguration edmProperty2)
		{
			Apply(edmProperty2, structuralTypeConfiguration, model);
		}
	}

	public void Apply(NavigationPropertyConfiguration edmProperty, StructuralTypeConfiguration structuralTypeConfiguration, ODataConventionModelBuilder model)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Invalid comparison between Unknown and I4
		if (edmProperty == null)
		{
			throw Error.ArgumentNull("edmProperty");
		}
		if (structuralTypeConfiguration == null)
		{
			throw Error.ArgumentNull("structuralTypeConfiguration");
		}
		if (model == null)
		{
			throw Error.ArgumentNull("model");
		}
		EntityTypeConfiguration entityTypeConfiguration = model.StructuralTypes.OfType<EntityTypeConfiguration>().FirstOrDefault((EntityTypeConfiguration e) => e.ClrType == edmProperty.RelatedClrType);
		if (entityTypeConfiguration == null || edmProperty.DependentProperties.Any() || (int)edmProperty.Multiplicity == 3 || !(structuralTypeConfiguration is EntityTypeConfiguration dependentEntityType))
		{
			return;
		}
		IDictionary<PrimitivePropertyConfiguration, PrimitivePropertyConfiguration> foreignKeys = GetForeignKeys(entityTypeConfiguration, dependentEntityType);
		if (!foreignKeys.Any() || foreignKeys.Count() != entityTypeConfiguration.Keys.Count())
		{
			return;
		}
		foreach (KeyValuePair<PrimitivePropertyConfiguration, PrimitivePropertyConfiguration> item in foreignKeys)
		{
			edmProperty.HasConstraint(item.Key.PropertyInfo, item.Value.PropertyInfo);
		}
	}

	private static IDictionary<PrimitivePropertyConfiguration, PrimitivePropertyConfiguration> GetForeignKeys(EntityTypeConfiguration principalEntityType, EntityTypeConfiguration dependentEntityType)
	{
		IDictionary<PrimitivePropertyConfiguration, PrimitivePropertyConfiguration> dictionary = new Dictionary<PrimitivePropertyConfiguration, PrimitivePropertyConfiguration>();
		foreach (PrimitivePropertyConfiguration key in principalEntityType.Keys)
		{
			foreach (PrimitivePropertyConfiguration item in dependentEntityType.Properties.OfType<PrimitivePropertyConfiguration>())
			{
				Type type = Nullable.GetUnderlyingType(item.PropertyInfo.PropertyType) ?? item.PropertyInfo.PropertyType;
				if (type == key.PropertyInfo.PropertyType)
				{
					if (string.Equals(item.Name, principalEntityType.Name + key.Name, StringComparison.Ordinal))
					{
						dictionary.Add(item, key);
					}
					else if (string.Equals(item.Name, key.Name, StringComparison.Ordinal) && string.Equals(key.Name, principalEntityType.Name + "Id", StringComparison.OrdinalIgnoreCase))
					{
						dictionary.Add(item, key);
					}
				}
			}
		}
		return dictionary;
	}
}
