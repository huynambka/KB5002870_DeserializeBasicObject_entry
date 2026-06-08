using System.Xml.Linq;

namespace Microsoft.SharePoint.Publishing.Internal.Packaging;

internal class ListInstanceDataProcessor : ManifestElementProcessorBase
{
	internal ListInstanceDataProcessor(DesignPackageContext context, XElement element)
		: base(context, element)
	{
		base.ExpectedChildren = new string[1] { "Rows" };
	}

	internal new static ManifestElementProcessorBase Create(DesignPackageContext context, XElement element)
	{
		ManifestElementProcessorBase result = null;
		if (element.Parent != null && DesignPackageUtilities.HasLocalName(element.Parent, "ListInstance"))
		{
			result = new ListInstanceDataProcessor(context, element);
		}
		return result;
	}
}
