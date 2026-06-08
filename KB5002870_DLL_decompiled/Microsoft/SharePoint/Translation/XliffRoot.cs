using System.IO;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.SharePoint.Translation;

internal static class XliffRoot
{
	internal const string NoteXmlName = "note";

	internal const string VersionXmlName = "version";

	internal const string XliffXmlName = "xliff";

	internal const string VersionXml = "1.2";

	internal const string XmlnsXml = "urn:oasis:names:tc:xliff:document:1.2";

	private static long length = -1L;

	internal static long Length
	{
		get
		{
			if (length == -1)
			{
				using MemoryStream memoryStream = new MemoryStream();
				using XliffWriter xliffWriter = new XliffWriter(memoryStream);
				xliffWriter.WriteStartElement("xliff", "urn:oasis:names:tc:xliff:document:1.2");
				xliffWriter.WriteAttributeString("version", "1.2");
				xliffWriter.WriteEndElement();
				xliffWriter.Flush();
				length = memoryStream.Length;
			}
			return length;
		}
	}

	internal static void WriteStartElement(XliffWriter writer)
	{
		CommonUtilities.ConfirmNotNull((object)writer, "writer");
		ULS.SendTraceTag(1639446u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Verbose, "XliffRoot.WriteStartElement: Writing start element.");
		writer.WriteStartElement("xliff", "urn:oasis:names:tc:xliff:document:1.2");
		writer.WriteAttributeString("version", "1.2");
	}

	internal static void WriteEndElement(XliffWriter writer)
	{
		CommonUtilities.ConfirmNotNull((object)writer, "writer");
		ULS.SendTraceTag(1639447u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Verbose, "XliffRoot.WriteEndElement: Writing end element.");
		writer.WriteEndElement();
	}
}
