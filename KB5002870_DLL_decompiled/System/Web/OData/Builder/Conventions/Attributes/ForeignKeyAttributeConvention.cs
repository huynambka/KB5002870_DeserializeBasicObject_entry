using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Reflection;
using System.Web.Http;

namespace System.Web.OData.Builder.Conventions.Attributes;

internal class ForeignKeyAttributeConvention : AttributeEdmPropertyConvention<PropertyConfiguration>
{
	public ForeignKeyAttributeConvention()
		: base((Func<Attribute, bool>)((Attribute attribute) => attribute.GetType() == typeof(ForeignKeyAttribute)), allowMultiple: false)
	{
	}

	public override void Apply(PropertyConfiguration edmProperty, StructuralTypeConfiguration structuralTypeConfiguration, Attribute attribute, ODataConventionModelBuilder model)
	{
		if (edmProperty == null)
		{
			throw Error.ArgumentNull("edmProperty");
		}
		if (structuralTypeConfiguration == null)
		{
			throw Error.ArgumentNull("structuralTypeConfiguration");
		}
		if (attribute == null)
		{
			throw Error.ArgumentNull("attribute");
		}
		if (structuralTypeConfiguration is EntityTypeConfiguration entityType)
		{
			ForeignKeyAttribute foreignKeyAttribute = (ForeignKeyAttribute)attribute;
			switch (edmProperty.Kind)
			{
			case PropertyKind.Navigation:
				ApplyNavigation((NavigationPropertyConfiguration)edmProperty, entityType, foreignKeyAttribute);
				break;
			case PropertyKind.Primitive:
				ApplyPrimitive((PrimitivePropertyConfiguration)edmProperty, entityType, foreignKeyAttribute);
				break;
			}
		}
	}

	private static void ApplyNavigation(NavigationPropertyConfiguration navProperty, EntityTypeConfiguration entityType, ForeignKeyAttribute foreignKeyAttribute)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I4
		if (navProperty.AddedExplicitly || (int)navProperty.Multiplicity == 3)
		{
			return;
		}
		EntityTypeConfiguration entityTypeConfiguration = entityType.ModelBuilder.StructuralTypes.OfType<EntityTypeConfiguration>().FirstOrDefault((EntityTypeConfiguration e) => e.ClrType == navProperty.RelatedClrType);
		if (entityTypeConfiguration == null)
		{
			return;
		}
		IEnumerable<string> enumerable = from p in foreignKeyAttribute.Name.Split(',')
			select p.Trim();
		foreach (string dependentPropertyName in enumerable)
		{
			if (string.IsNullOrWhiteSpace(dependentPropertyName))
			{
				continue;
			}
			PrimitivePropertyConfiguration primitivePropertyConfiguration = entityType.Properties.OfType<PrimitivePropertyConfiguration>().SingleOrDefault((PrimitivePropertyConfiguration p) => p.Name.Equals(dependentPropertyName, StringComparison.Ordinal));
			if (primitivePropertyConfiguration == null)
			{
				continue;
			}
			Type dependentType = Nullable.GetUnderlyingType(primitivePropertyConfiguration.PropertyInfo.PropertyType) ?? primitivePropertyConfiguration.PropertyInfo.PropertyType;
			PrimitivePropertyConfiguration primitivePropertyConfiguration2 = entityTypeConfiguration.Keys.FirstOrDefault((PrimitivePropertyConfiguration k) => k.PropertyInfo.PropertyType == dependentType && navProperty.PrincipalProperties.All((PropertyInfo p) => p != k.PropertyInfo));
			if (primitivePropertyConfiguration2 != null)
			{
				navProperty.HasConstraint(primitivePropertyConfiguration.PropertyInfo, primitivePropertyConfiguration2.PropertyInfo);
			}
		}
	}

	private static void ApplyPrimitive(PrimitivePropertyConfiguration dependent, EntityTypeConfiguration entityType, ForeignKeyAttribute foreignKeyAttribute)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I4
		string navName = foreignKeyAttribute.Name.Trim();
		NavigationPropertyConfiguration navProperty = entityType.NavigationProperties.FirstOrDefault((NavigationPropertyConfiguration n) => n.Name.Equals(navName, StringComparison.Ordinal));
		if (navProperty == null || (int)navProperty.Multiplicity == 3 || navProperty.AddedExplicitly)
		{
			return;
		}
		EntityTypeConfiguration entityTypeConfiguration = entityType.ModelBuilder.StructuralTypes.OfType<EntityTypeConfiguration>().FirstOrDefault((EntityTypeConfiguration e) => e.ClrType == navProperty.RelatedClrType);
		if (entityTypeConfiguration == null)
		{
			return;
		}
		Type dependentType = Nullable.GetUnderlyingType(dependent.PropertyInfo.PropertyType) ?? dependent.PropertyInfo.PropertyType;
		PrimitivePropertyConfiguration primitivePropertyConfiguration = entityTypeConfiguration.Keys.FirstOrDefault((PrimitivePropertyConfiguration k) => k.PropertyInfo.PropertyType == dependentType && navProperty.PrincipalProperties.All((PropertyInfo p) => p != k.PropertyInfo));
		if (primitivePropertyConfiguration != null)
		{
			navProperty.HasConstraint(dependent.PropertyInfo, primitivePropertyConfiguration.PropertyInfo);
		}
	}
}
