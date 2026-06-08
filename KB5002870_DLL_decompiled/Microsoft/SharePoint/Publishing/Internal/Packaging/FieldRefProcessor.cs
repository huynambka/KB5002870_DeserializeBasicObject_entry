using System.Xml.Linq;

namespace Microsoft.SharePoint.Publishing.Internal.Packaging;

internal class FieldRefProcessor : ManifestElementProcessorBase
{
	internal FieldRefProcessor(DesignPackageContext context, XElement element)
		: base(context, element)
	{
		base.ShouldExpectAnyChild = false;
	}

	internal new static ManifestElementProcessorBase Create(DesignPackageContext context, XElement element)
	{
		ManifestElementProcessorBase manifestElementProcessorBase = ContentTypeFieldRefProcessor.Create(context, element);
		if (manifestElementProcessorBase == null)
		{
			manifestElementProcessorBase = new FieldRefProcessor(context, element);
		}
		return manifestElementProcessorBase;
	}
}
