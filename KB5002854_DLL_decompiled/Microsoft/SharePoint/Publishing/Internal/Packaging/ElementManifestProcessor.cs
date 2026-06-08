using System.Xml.Linq;

namespace Microsoft.SharePoint.Publishing.Internal.Packaging;

internal class ElementManifestProcessor : LeafElementPointingToAnotherXmlTreeProcessor
{
	internal ElementManifestProcessor(DesignPackageContext context, XElement element)
		: base(context, element)
	{
		base.ChildManifestFilePath = CommonUtilities.ConcatFileSystemPaths(base.Context.CurrentFeatureFolder, DesignPackageUtilities.GetAttributeValue(base.Element, "Location"));
		base.Context.CurrentElementManifestFilePath = base.ChildManifestFilePath;
	}

	internal override void DeleteSelf()
	{
		DesignPackageUtilities.DeleteFileOnTheLocalFileSystem(base.ChildManifestFilePath);
		base.DeleteSelf();
	}

	internal new static ManifestElementProcessorBase Create(DesignPackageContext context, XElement element)
	{
		return new ElementManifestProcessor(context, element);
	}
}
