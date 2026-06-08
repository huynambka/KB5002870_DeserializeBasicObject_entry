using System.Xml;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint;

internal class ScopedXmlWriter : ScopedObject<XmlWriter>
{
	private string streamIdentifier;

	public ScopedXmlWriter(XmlWriter writer, string streamIdentifier)
		: base(writer, (WrappedObjectCloser)Closer)
	{
		this.streamIdentifier = streamIdentifier;
	}

	private static void Closer(XmlWriter writer, ScopedObject<XmlWriter> wrapper)
	{
		if (writer != null)
		{
			if (wrapper is ScopedXmlWriter scopedXmlWriter)
			{
				ULS.SendTraceTag(894179u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Closing XmlWriter '{0}'.", scopedXmlWriter.streamIdentifier);
			}
			writer.Flush();
			writer.Close();
		}
	}
}
