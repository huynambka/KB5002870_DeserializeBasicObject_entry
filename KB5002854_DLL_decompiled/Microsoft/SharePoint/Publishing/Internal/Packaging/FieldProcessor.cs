using System.Xml.Linq;

namespace Microsoft.SharePoint.Publishing.Internal.Packaging;

internal class FieldProcessor : ManifestElementProcessorBase
{
	internal FieldProcessor(DesignPackageContext context, XElement element)
		: base(context, element)
	{
	}

	internal new static ManifestElementProcessorBase Create(DesignPackageContext context, XElement element)
	{
		ManifestElementProcessorBase manifestElementProcessorBase = FieldTypeFieldProcessor.Create(context, element);
		if (manifestElementProcessorBase == null)
		{
			manifestElementProcessorBase = FieldValueFieldProcessor.Create(context, element);
			if (manifestElementProcessorBase == null)
			{
				manifestElementProcessorBase = new FieldProcessor(context, element);
			}
		}
		return manifestElementProcessorBase;
	}

	internal override bool ShouldNodeBeExported()
	{
		if (base.Context.Site.IsSmallBusinessWebsite())
		{
			return false;
		}
		return base.ShouldNodeBeExported();
	}
}
