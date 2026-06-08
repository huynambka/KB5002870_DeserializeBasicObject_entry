using System.Xml.Linq;

namespace Microsoft.SharePoint.Publishing.Internal.Packaging;

internal class FeatureProcessor : RootElementProcessor
{
	internal FeatureProcessor(DesignPackageContext context, XElement element)
		: base(context, element)
	{
		base.FilePath = base.Context.CurrentFeatureFilePath;
		base.ExpectedChildren = new string[1] { "ElementManifests" };
	}

	internal new static ManifestElementProcessorBase Create(DesignPackageContext context, XElement element)
	{
		return new FeatureProcessor(context, element);
	}

	protected override void UpdateNodeForExport()
	{
		DesignPackageUtilities.SetAttributeValue(base.Element, "Scope", "Site");
	}
}
