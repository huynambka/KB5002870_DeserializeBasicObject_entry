using System.Xml.Linq;

namespace Microsoft.SharePoint.Publishing.Internal.Packaging;

internal class UnknownManifestElementProcessor : ManifestElementProcessorBase
{
	internal UnknownManifestElementProcessor(DesignPackageContext context, XElement element)
		: base(context, element)
	{
	}

	internal override bool ShouldNodeBeExported()
	{
		return false;
	}

	internal new static ManifestElementProcessorBase Create(DesignPackageContext context, XElement element)
	{
		return new UnknownManifestElementProcessor(context, element);
	}
}
