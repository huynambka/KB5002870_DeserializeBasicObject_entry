using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web.Http;

namespace System.Web.OData.Builder.Conventions.Attributes;

internal class ComplexTypeAttributeConvention : AttributeEdmTypeConvention<EntityTypeConfiguration>
{
	public ComplexTypeAttributeConvention()
		: base((Func<Attribute, bool>)((Attribute attr) => attr.GetType() == typeof(ComplexTypeAttribute)), allowMultiple: false)
	{
	}

	public override void Apply(EntityTypeConfiguration edmTypeConfiguration, ODataConventionModelBuilder model, Attribute attribute)
	{
		if (edmTypeConfiguration == null)
		{
			throw Error.ArgumentNull("edmTypeConfiguration");
		}
		if (!edmTypeConfiguration.AddedExplicitly)
		{
			PrimitivePropertyConfiguration[] array = edmTypeConfiguration.Keys.ToArray();
			PrimitivePropertyConfiguration[] array2 = array;
			foreach (PrimitivePropertyConfiguration keyProperty in array2)
			{
				edmTypeConfiguration.RemoveKey(keyProperty);
			}
			EnumPropertyConfiguration[] array3 = edmTypeConfiguration.EnumKeys.ToArray();
			EnumPropertyConfiguration[] array4 = array3;
			foreach (EnumPropertyConfiguration enumKeyProperty in array4)
			{
				edmTypeConfiguration.RemoveKey(enumKeyProperty);
			}
		}
	}
}
