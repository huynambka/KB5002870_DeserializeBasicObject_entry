using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace System.Web.OData.Builder.Conventions.Attributes;

internal class TimestampAttributeEdmPropertyConvention : AttributeEdmPropertyConvention<PropertyConfiguration>
{
	public TimestampAttributeEdmPropertyConvention()
		: base((Func<Attribute, bool>)((Attribute attribute) => attribute.GetType() == typeof(TimestampAttribute)), allowMultiple: false)
	{
	}

	public override void Apply(PropertyConfiguration edmProperty, StructuralTypeConfiguration structuralTypeConfiguration, Attribute attribute, ODataConventionModelBuilder model)
	{
		if (structuralTypeConfiguration is EntityTypeConfiguration config)
		{
			PrimitivePropertyConfiguration[] propertiesWithTimestamp = GetPropertiesWithTimestamp(config);
			if (propertiesWithTimestamp.Length == 1)
			{
				propertiesWithTimestamp[0].IsConcurrencyToken();
			}
		}
	}

	private static PrimitivePropertyConfiguration[] GetPropertiesWithTimestamp(EntityTypeConfiguration config)
	{
		IEnumerable<PropertyConfiguration> source = config.ThisAndBaseTypes().SelectMany((StructuralTypeConfiguration p) => p.Properties);
		return (from pc in source.OfType<PrimitivePropertyConfiguration>()
			where pc.PropertyInfo.GetCustomAttributes(typeof(TimestampAttribute), inherit: true).Length > 0
			select pc).ToArray();
	}
}
