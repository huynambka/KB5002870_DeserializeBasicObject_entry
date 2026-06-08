using System.Xml.Linq;

namespace Microsoft.SharePoint.Publishing.Internal.Packaging;

internal class ElementsProcessor : RootElementProcessor
{
	internal ElementsProcessor(DesignPackageContext context, XElement element)
		: base(context, element)
	{
		base.FilePath = base.Context.CurrentElementManifestFilePath;
		base.ExpectedChildren = new string[5] { "Module", "ListInstance", "PropertyBag", "ContentType", "Field" };
	}

	internal new static ManifestElementProcessorBase Create(DesignPackageContext context, XElement element)
	{
		return new ElementsProcessor(context, element);
	}
}
