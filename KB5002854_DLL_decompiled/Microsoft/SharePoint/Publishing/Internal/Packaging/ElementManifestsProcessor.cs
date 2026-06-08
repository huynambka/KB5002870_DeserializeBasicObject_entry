using System.Xml.Linq;

namespace Microsoft.SharePoint.Publishing.Internal.Packaging;

internal class ElementManifestsProcessor : ManifestElementProcessorBase
{
	internal ElementManifestsProcessor(DesignPackageContext context, XElement element)
		: base(context, element)
	{
		base.ExpectedChildren = new string[2] { "ElementManifest", "ElementFile" };
	}

	internal new static ManifestElementProcessorBase Create(DesignPackageContext context, XElement element)
	{
		return new ElementManifestsProcessor(context, element);
	}
}
