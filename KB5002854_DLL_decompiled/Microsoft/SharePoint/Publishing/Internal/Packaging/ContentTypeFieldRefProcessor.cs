using System.Xml.Linq;

namespace Microsoft.SharePoint.Publishing.Internal.Packaging;

internal class ContentTypeFieldRefProcessor : ManifestElementRepresentingSPElementProcessor
{
	private ManifestElementProcessorBase parentContentTypeProcessor;

	internal ContentTypeFieldRefProcessor(DesignPackageContext context, XElement element)
		: base(context, element, checkEveryManifestElement: true)
	{
		string attributeValue = DesignPackageUtilities.GetAttributeValue(element, "ID");
		AddFieldIdBasedDependency(attributeValue);
		parentContentTypeProcessor = context.CurrentContentTypeProcessor;
		base.ShouldExpectAnyChild = false;
	}

	internal new static ManifestElementProcessorBase Create(DesignPackageContext context, XElement element)
	{
		ManifestElementProcessorBase result = null;
		if (element.Parent != null && element.Parent.Parent != null && DesignPackageUtilities.HasLocalName(element.Parent.Parent, "ContentType"))
		{
			result = new ContentTypeFieldRefProcessor(context, element);
		}
		return result;
	}

	internal override bool GetNodeValidityForExportWithoutCheckingSPElementValidity()
	{
		return parentContentTypeProcessor.ShouldNodeBeExported();
	}

	internal override bool ShouldNodeBeExported()
	{
		bool isspElementValid = GetNodeValidityForExportWithoutCheckingSPElementValidity();
		DetermineSPElementValidity(ref isspElementValid);
		return isspElementValid;
	}
}
