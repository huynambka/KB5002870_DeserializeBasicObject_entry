using System.IO;
using System.Xml.Linq;

namespace Microsoft.SharePoint.Publishing.Internal.Packaging;

internal class FeatureManifestProcessor : LeafElementPointingToAnotherXmlTreeProcessor
{
	internal FeatureManifestProcessor(DesignPackageContext context, XElement element)
		: base(context, element)
	{
		base.ChildManifestFilePath = CommonUtilities.ConcatFileSystemPaths(base.Context.SolutionFolder, DesignPackageUtilities.GetAttributeValue(base.Element, "Location"));
		base.Context.CurrentFeatureFilePath = base.ChildManifestFilePath;
	}

	internal override void DeleteSelf()
	{
		DesignPackageUtilities.DeleteDirectoryAndItsChildrenOnTheLocalFileSystem(Path.GetDirectoryName(base.ChildManifestFilePath));
		base.DeleteSelf();
	}

	internal new static ManifestElementProcessorBase Create(DesignPackageContext context, XElement element)
	{
		return new FeatureManifestProcessor(context, element);
	}
}
