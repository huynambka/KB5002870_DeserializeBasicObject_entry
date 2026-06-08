using System.Xml.Serialization;

namespace Microsoft.Office.Server.Search.Connector.BDC;

public class SerializedText : IText
{
	private string extension;

	private string contentType;

	private byte[] contents;

	[XmlAttribute("EX")]
	public string Extension
	{
		get
		{
			return extension;
		}
		set
		{
			extension = value;
		}
	}

	[XmlAttribute("CT")]
	public string ContentType
	{
		get
		{
			return contentType;
		}
		set
		{
			contentType = value;
		}
	}

	[XmlText]
	public byte[] Contents
	{
		get
		{
			return contents;
		}
		set
		{
			contents = value;
		}
	}

	public SerializedText()
	{
	}

	internal SerializedText(IText text)
	{
		Util.EnsureNotNull("text", text);
		extension = text.Extension;
		contentType = text.ContentType;
		contents = text.Contents;
	}
}
