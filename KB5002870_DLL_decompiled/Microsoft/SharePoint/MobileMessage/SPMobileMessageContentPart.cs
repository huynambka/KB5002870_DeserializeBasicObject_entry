using System;
using System.IO;
using System.Xml;

namespace Microsoft.SharePoint.MobileMessage;

public class SPMobileMessageContentPart
{
	private string m_Id;

	private string m_Location;

	private string m_MimeType;

	private string m_Content;

	private long m_Size;

	public string Id
	{
		get
		{
			return m_Id;
		}
		set
		{
			m_Id = value;
		}
	}

	public string Location
	{
		get
		{
			return m_Location;
		}
		set
		{
			m_Location = value;
		}
	}

	public string MimeType
	{
		get
		{
			return m_MimeType;
		}
		set
		{
			m_MimeType = value;
		}
	}

	public string Content
	{
		get
		{
			return m_Content;
		}
		set
		{
			m_Content = value;
		}
	}

	public long Size
	{
		get
		{
			return m_Size;
		}
		set
		{
			m_Size = value;
		}
	}

	public SPMobileMessageContentPart(string mimeType, string id, string location, string content)
		: this(mimeType, id, location)
	{
		if (content == null)
		{
			throw new ArgumentException("Null content string!");
		}
		m_Content = content;
		m_Size = (m_Id.Length + m_Location.Length + content.Length) * 2 + 100;
	}

	public SPMobileMessageContentPart(string mimeType, string id, string location, Stream contentStream)
		: this(mimeType, id, location)
	{
		if (contentStream == null)
		{
			throw new ArgumentException("Null content stream!");
		}
		m_Content = EncodeStreamContent(contentStream);
		m_Size = (m_Id.Length + m_Location.Length) * 2 + contentStream.Length + 100;
	}

	public SPMobileMessageContentPart(string mimeType, string id, string location)
	{
		if (string.IsNullOrEmpty(mimeType) || string.IsNullOrEmpty(id) || string.IsNullOrEmpty(location))
		{
			throw new ArgumentException("Invalid content part param!");
		}
		m_MimeType = mimeType;
		m_Id = id;
		m_Location = location;
	}

	public virtual void BuildXml(XmlWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentException("Null XmlWriter object!");
		}
		writer.WriteStartElement("content");
		writer.WriteAttributeString("contentType", m_MimeType);
		writer.WriteAttributeString("contentId", m_Id);
		writer.WriteAttributeString("contentLocation", m_Location);
		writer.WriteString(m_Content);
		writer.WriteEndElement();
	}

	private string EncodeStreamContent(Stream stream)
	{
		if (stream == null)
		{
			throw new ArgumentException("Null content stream!");
		}
		if (stream.Length > 0)
		{
			byte[] array = new byte[stream.Length];
			stream.Seek(0L, SeekOrigin.Begin);
			stream.Read(array, 0, array.Length);
			return Convert.ToBase64String(array);
		}
		return string.Empty;
	}
}
