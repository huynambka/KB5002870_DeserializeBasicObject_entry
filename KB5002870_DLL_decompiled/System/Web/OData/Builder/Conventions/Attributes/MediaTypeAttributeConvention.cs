using System.Web.Http;

namespace System.Web.OData.Builder.Conventions.Attributes;

internal class MediaTypeAttributeConvention : AttributeEdmTypeConvention<EntityTypeConfiguration>
{
	public MediaTypeAttributeConvention()
		: base((Func<Attribute, bool>)((Attribute attr) => attr.GetType() == typeof(MediaTypeAttribute)), allowMultiple: false)
	{
	}

	public override void Apply(EntityTypeConfiguration edmTypeConfiguration, ODataConventionModelBuilder model, Attribute attribute)
	{
		if (edmTypeConfiguration == null)
		{
			throw Error.ArgumentNull("edmTypeConfiguration");
		}
		edmTypeConfiguration.MediaType();
	}
}
