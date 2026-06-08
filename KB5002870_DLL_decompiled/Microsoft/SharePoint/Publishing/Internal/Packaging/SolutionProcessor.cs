using System.Xml.Linq;

namespace Microsoft.SharePoint.Publishing.Internal.Packaging;

internal class SolutionProcessor : RootElementProcessor
{
	internal SolutionProcessor(DesignPackageContext context, XElement element)
		: base(context, element)
	{
		base.FilePath = base.Context.SolutionFilePath;
		base.ExpectedChildren = new string[1] { "FeatureManifests" };
	}

	internal new static ManifestElementProcessorBase Create(DesignPackageContext context, XElement element)
	{
		return new SolutionProcessor(context, element);
	}
}
