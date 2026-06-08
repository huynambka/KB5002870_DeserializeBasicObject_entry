using System.Xml;

namespace Microsoft.Office.InfoPath.Server.Xml;

internal sealed class InfoPathXmlImplementation : XmlImplementation
{
	public InfoPathXmlImplementation()
	{
	}

	internal InfoPathXmlImplementation(XmlNameTable nt)
		: base(nt)
	{
	}

	public override XmlDocument CreateDocument()
	{
		return new InfoPathXmlDocument(this);
	}
}
