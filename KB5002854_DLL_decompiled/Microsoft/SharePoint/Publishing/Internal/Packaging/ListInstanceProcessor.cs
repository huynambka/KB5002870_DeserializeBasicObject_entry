using System.Linq;
using System.Xml.Linq;

namespace Microsoft.SharePoint.Publishing.Internal.Packaging;

internal class ListInstanceProcessor : ManifestElementRepresentingSPElementProcessor
{
	private string listInstanceUrl;

	internal ListInstanceProcessor(DesignPackageContext context, XElement element)
		: base(context, element, checkEveryManifestElement: false)
	{
		listInstanceUrl = DesignPackageUtilities.GetAttributeValue(element, "Url");
		base.Context.CurrentListInstanceUrl = listInstanceUrl;
		AddUrlBasedDependency(listInstanceUrl);
		base.ExpectedChildren = new string[1] { "Data" };
		base.Context.CurrentListInstanceProcessor = this;
	}

	protected override void UpdateNodeForExport()
	{
		DesignPackageUtilities.RemoveAttributeIfExists(base.Element, "CustomSchema");
	}

	internal override bool ShouldNodeBeExported()
	{
		bool isspElementValid = base.Context.ListsToExport.Where((string libraryUrl) => DesignPackageUtilities.IsUrlInVirtualDirectory(listInstanceUrl, libraryUrl)).Any();
		DetermineSPElementValidity(ref isspElementValid);
		return isspElementValid;
	}

	internal new static ManifestElementProcessorBase Create(DesignPackageContext context, XElement element)
	{
		return new ListInstanceProcessor(context, element);
	}
}
