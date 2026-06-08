using System.Xml.Linq;

namespace Microsoft.SharePoint.Publishing.Internal.Packaging;

internal class PropertyProcessor : ManifestElementProcessorBase
{
	internal PropertyProcessor(DesignPackageContext context, XElement element)
		: base(context, element)
	{
		base.ShouldExpectAnyChild = false;
	}

	internal override bool ShouldNodeBeExported()
	{
		return !DesignPackageUtilities.HasAttributeValue(base.Element, "Name", OOTBFields.FieldsNotToExport);
	}

	internal new static ManifestElementProcessorBase Create(DesignPackageContext context, XElement element)
	{
		return new PropertyProcessor(context, element);
	}
}
