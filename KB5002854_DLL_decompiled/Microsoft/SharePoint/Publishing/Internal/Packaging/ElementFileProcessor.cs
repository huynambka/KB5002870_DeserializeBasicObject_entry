using System.Xml.Linq;

namespace Microsoft.SharePoint.Publishing.Internal.Packaging;

internal class ElementFileProcessor : ManifestElementRepresentingSPElementProcessor
{
	private string filePath;

	internal ElementFileProcessor(DesignPackageContext context, XElement element)
		: base(context, element, checkEveryManifestElement: false)
	{
		base.ShouldExpectAnyChild = false;
		filePath = CommonUtilities.ConcatFileSystemPaths(base.Context.CurrentFeatureFolder, DesignPackageUtilities.GetAttributeValue(base.Element, "Location"));
		AddFileSystemPathBasedDependency(filePath);
	}

	internal override bool ShouldNodeBeExported()
	{
		bool isspElementValid = false;
		DetermineSPElementValidity(ref isspElementValid);
		return isspElementValid;
	}

	internal override void DeleteSelf()
	{
		DesignPackageUtilities.DeleteFileOnTheLocalFileSystem(filePath);
		base.DeleteSelf();
	}

	internal new static ManifestElementProcessorBase Create(DesignPackageContext context, XElement element)
	{
		return new ElementFileProcessor(context, element);
	}
}
