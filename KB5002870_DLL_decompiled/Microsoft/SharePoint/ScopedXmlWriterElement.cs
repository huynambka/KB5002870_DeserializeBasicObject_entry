using System;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint;

internal class ScopedXmlWriterElement : ScopedObjectUsage<XmlWriter>
{
	public ScopedXmlWriterElement(XmlWriter writer, string prefix, string localName, string ns)
		: base(writer, (UsageCloser)Closer)
	{
		writer.WriteStartElement(prefix, localName, ns);
	}

	private static void Closer(XmlWriter writer, ScopedObjectUsage<XmlWriter> wrapper)
	{
		try
		{
			writer.WriteEndElement();
		}
		catch (InvalidOperationException ex)
		{
			ULS.SendExceptionTag(17649876u, ULSCat.msoulscat_WSS_SolutionExporter, ex, "Error close out XMLWriter");
		}
	}
}
