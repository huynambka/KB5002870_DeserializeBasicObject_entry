using System;
using System.Xml.Linq;

namespace Microsoft.SharePoint.Publishing.Internal.Packaging;

internal class FieldValueFieldProcessor : FieldProcessor
{
	internal FieldValueFieldProcessor(DesignPackageContext context, XElement element)
		: base(context, element)
	{
		base.ShouldExpectAnyChild = false;
	}

	protected override bool HasAnyValidRequiredChildren()
	{
		return true;
	}

	internal override bool ShouldNodeBeExported()
	{
		return !DesignPackageUtilities.HasAttributeValue(base.Element, "Name", OOTBFields.FieldsNotToExport);
	}

	internal new static ManifestElementProcessorBase Create(DesignPackageContext context, XElement element)
	{
		ManifestElementProcessorBase result = null;
		if (element.Parent != null && DesignPackageUtilities.HasLocalName(element.Parent, "Row"))
		{
			result = new FieldValueFieldProcessor(context, element);
		}
		return result;
	}

	protected override void UpdateNodeForExport()
	{
		if (base.Context.Site.IsSmallBusinessWebsite() && DesignPackageUtilities.IsElementPartOfDesignGalleryList(base.Element))
		{
			XAttribute xAttribute = base.Element.Attribute("Name");
			if (xAttribute != null && (xAttribute.Value.Equals("MasterPageUrl", StringComparison.OrdinalIgnoreCase) || xAttribute.Value.Equals("ThemeUrl", StringComparison.OrdinalIgnoreCase) || xAttribute.Value.Equals("ImageUrl", StringComparison.OrdinalIgnoreCase)) && DesignPackageUtilities.ShouldComposedLookItemUrlBeUpdated(base.Element.Value, base.Context))
			{
				string value = DesignPackageUtilities.UpdateNodeForSmallBusinessWebsiteExport(base.Element.Value, base.Context.PackageInfo, base.Context);
				base.Element.SetValue(value);
			}
		}
	}
}
