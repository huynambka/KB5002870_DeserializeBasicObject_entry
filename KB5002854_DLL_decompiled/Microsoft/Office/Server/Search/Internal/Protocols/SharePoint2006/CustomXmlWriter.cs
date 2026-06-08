using System.IO;
using System.Text;
using System.Xml;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SharePoint2006;

internal class CustomXmlWriter : XmlTextWriter
{
	public CustomXmlWriter(TextWriter writer)
		: base(writer)
	{
	}

	public override void WriteString(string text)
	{
		Encoding encoding = Encoding.GetEncoding(Encoding.UTF8.CodePage, new EncoderReplacementFallback(" "), new DecoderReplacementFallback(" "));
		byte[] bytes = encoding.GetBytes(text);
		string text2 = encoding.GetString(bytes);
		base.WriteString(text2);
	}
}
