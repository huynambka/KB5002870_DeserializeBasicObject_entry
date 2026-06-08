using System.Xml.Linq;

namespace Microsoft.SharePoint.Publishing.Internal.Packaging;

internal class PropertyBagProcessor : ManifestElementRepresentingSPElementProcessor
{
	private string propertyBagUrl;

	internal PropertyBagProcessor(DesignPackageContext context, XElement element)
		: base(context, element, checkEveryManifestElement: false)
	{
		propertyBagUrl = DesignPackageUtilities.GetAttributeValue(element, "Url");
		base.Context.CurrentPropertyBagUrl = propertyBagUrl;
		AddUrlBasedDependency(propertyBagUrl);
	}

	internal new static ManifestElementProcessorBase Create(DesignPackageContext context, XElement element)
	{
		return new PropertyBagProcessor(context, element);
	}

	internal override bool ShouldNodeBeExported()
	{
		bool isspElementValid = false;
		DetermineSPElementValidity(ref isspElementValid);
		return isspElementValid;
	}

	protected override void UpdateNodeForExport()
	{
		if (base.Context.Site.IsSmallBusinessWebsite())
		{
			string attributeValue = DesignPackageUtilities.GetAttributeValue(base.Element, "Url");
			if (!DesignPackageUtilities.IsAssetPartOfInstalledDesigns(attributeValue))
			{
				string value = DesignPackageUtilities.UpdateNodeForSmallBusinessWebsiteExport(attributeValue, base.Context.PackageInfo, base.Context);
				DesignPackageUtilities.SetAttributeValue(base.Element, "Url", value);
			}
		}
	}
}
