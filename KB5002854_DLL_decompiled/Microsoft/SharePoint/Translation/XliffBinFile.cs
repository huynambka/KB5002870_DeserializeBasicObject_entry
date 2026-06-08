using System.Xml;

namespace Microsoft.SharePoint.Translation;

internal abstract class XliffBinFile : XliffElement
{
	internal abstract void Serialize(XmlWriter writer, XliffBinUnitSubElement parent);
}
