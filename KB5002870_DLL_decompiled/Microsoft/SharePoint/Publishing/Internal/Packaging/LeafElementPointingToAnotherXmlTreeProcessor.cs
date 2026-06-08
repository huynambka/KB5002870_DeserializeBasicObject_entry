using System.Collections.Generic;
using System.Xml.Linq;

namespace Microsoft.SharePoint.Publishing.Internal.Packaging;

internal class LeafElementPointingToAnotherXmlTreeProcessor : ManifestElementProcessorBase
{
	protected string ChildManifestFilePath { get; set; }

	internal LeafElementPointingToAnotherXmlTreeProcessor(DesignPackageContext context, XElement element)
		: base(context, element)
	{
		ChildManifestFilePath = null;
	}

	internal override IEnumerable<XElement> GetChildElements()
	{
		if (!string.IsNullOrEmpty(ChildManifestFilePath))
		{
			yield return DesignPackageUtilities.LoadAsXElement(ChildManifestFilePath);
		}
	}
}
