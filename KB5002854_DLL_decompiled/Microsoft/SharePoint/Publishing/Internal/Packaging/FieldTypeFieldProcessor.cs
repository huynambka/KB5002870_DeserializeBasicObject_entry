using System.Xml.Linq;

namespace Microsoft.SharePoint.Publishing.Internal.Packaging;

internal class FieldTypeFieldProcessor : ManifestElementRepresentingSPElementProcessor
{
	internal FieldTypeFieldProcessor(DesignPackageContext context, XElement element)
		: base(context, element, checkEveryManifestElement: true)
	{
		string attributeValue = DesignPackageUtilities.GetAttributeValue(element, "ID");
		AddFieldIdBasedDependency(attributeValue);
	}

	protected override bool HasAnyValidRequiredChildren()
	{
		return true;
	}

	internal override bool GetNodeValidityForExportWithoutCheckingSPElementValidity()
	{
		return !DesignPackageUtilities.HasAttributeValue(base.Element, "Type", base.Context.FieldTypesNotToExport);
	}

	internal override bool ShouldNodeBeExported()
	{
		bool isspElementValid = GetNodeValidityForExportWithoutCheckingSPElementValidity();
		DetermineSPElementValidity(ref isspElementValid);
		return isspElementValid;
	}

	internal new static ManifestElementProcessorBase Create(DesignPackageContext context, XElement element)
	{
		ManifestElementProcessorBase result = null;
		if (DesignPackageUtilities.HasLocalName(element.Parent, "Elements"))
		{
			result = new FieldTypeFieldProcessor(context, element);
		}
		return result;
	}
}
