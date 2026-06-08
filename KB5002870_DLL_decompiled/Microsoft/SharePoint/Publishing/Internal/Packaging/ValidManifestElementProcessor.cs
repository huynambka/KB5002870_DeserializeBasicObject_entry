using System.Xml.Linq;

namespace Microsoft.SharePoint.Publishing.Internal.Packaging;

internal class ValidManifestElementProcessor : ManifestElementProcessorBase
{
	internal ValidManifestElementProcessor(DesignPackageContext context, XElement element)
		: base(context, element)
	{
	}

	protected override bool HasAnyValidRequiredChildren()
	{
		return true;
	}

	internal new static ManifestElementProcessorBase Create(DesignPackageContext context, XElement element)
	{
		return new ValidManifestElementProcessor(context, element);
	}
}
