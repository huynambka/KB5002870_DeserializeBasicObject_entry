using System.Xml.Linq;

namespace Microsoft.SharePoint.Publishing.Internal.Packaging;

internal class FeatureManifestsProcessor : ManifestElementProcessorBase
{
	internal FeatureManifestsProcessor(DesignPackageContext context, XElement element)
		: base(context, element)
	{
		base.ExpectedChildren = new string[1] { "FeatureManifest" };
	}

	internal new static ManifestElementProcessorBase Create(DesignPackageContext context, XElement element)
	{
		return new FeatureManifestsProcessor(context, element);
	}
}
