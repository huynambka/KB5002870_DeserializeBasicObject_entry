using System.Xml.Linq;

namespace Microsoft.SharePoint.Publishing.Internal.Packaging;

internal class FieldRefsProcessor : ManifestElementProcessorBase
{
	internal FieldRefsProcessor(DesignPackageContext context, XElement element)
		: base(context, element)
	{
		base.ExpectedChildren = new string[1] { "FieldRef" };
	}

	internal new static ManifestElementProcessorBase Create(DesignPackageContext context, XElement element)
	{
		return new FieldRefsProcessor(context, element);
	}
}
