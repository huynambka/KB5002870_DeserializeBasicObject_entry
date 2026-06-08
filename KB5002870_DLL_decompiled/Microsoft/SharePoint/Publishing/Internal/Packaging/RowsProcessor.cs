using System.Xml.Linq;

namespace Microsoft.SharePoint.Publishing.Internal.Packaging;

internal class RowsProcessor : ManifestElementProcessorBase
{
	internal RowsProcessor(DesignPackageContext context, XElement element)
		: base(context, element)
	{
		base.ExpectedChildren = new string[1] { "Row" };
	}

	internal new static ManifestElementProcessorBase Create(DesignPackageContext context, XElement element)
	{
		return new RowsProcessor(context, element);
	}
}
