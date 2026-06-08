using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;

namespace Microsoft.SharePoint.Utilities.Syndication;

internal class RssWriter : IDisposable
{
	private XmlTextWriter m_writer;

	private bool disposed;

	public RssWriter(Stream stream, Encoding encoding)
	{
		m_writer = new XmlTextWriter(stream, encoding);
	}

	public void WriteFeed(RssFeed feed)
	{
		m_writer.Formatting = Formatting.Indented;
		WriteStartDocument(feed);
		foreach (RssChannel channel in feed.Channels)
		{
			WriteChannel(channel);
		}
		m_writer.WriteEndElement();
		m_writer.Flush();
	}

	private void WriteStartDocument(RssFeed feed)
	{
		m_writer.WriteProcessingInstruction("xml", "version=\"1.0\" encoding=\"UTF-8\"");
		m_writer.WriteComment(SPResource.GetString("RssGeneratorComment", DateTime.Now));
		string text = "type=\"text/xsl\" href=\"" + feed.StyleSheetUrl + "\" version=\"1.0\"";
		m_writer.WriteProcessingInstruction("xml-stylesheet", text);
		m_writer.WriteStartElement("rss");
		m_writer.WriteAttributeString("version", "2.0");
	}

	private void WriteChannel(RssChannel channel)
	{
		m_writer.WriteStartElement("channel");
		WriteRssElement("title", channel.Title);
		WriteRssElement("link", channel.Link);
		WriteRssElement("description", channel.Description);
		WriteRssElement("copyright", channel.Copyright);
		WriteRssElement("managingEditor", channel.ManagingEditor);
		WriteRssElement("webMaster", channel.WebMaster);
		WriteRssElement("lastBuildDate", channel.LastBuildDate);
		WriteRssElement("generator", channel.Generator);
		WriteRssElement("docs", channel.Docs);
		WriteRssElement("ttl", channel.TimeToLive);
		WriteRssElement("language", channel.Language);
		if (channel.TreatAsList)
		{
			m_writer.WriteStartElement("treatAs", "http://www.microsoft.com/schemas/rss/core/2005");
			m_writer.WriteString(SPResource.GetString("RssTreatAs"));
			m_writer.WriteEndElement();
		}
		if (channel.Image != null && !string.IsNullOrEmpty(channel.Image.Url))
		{
			m_writer.WriteStartElement("image");
			WriteRssElement("title", channel.Image.Title);
			WriteRssElement("url", channel.Image.Url);
			WriteRssElement("link", channel.Image.Link);
			m_writer.WriteEndElement();
		}
		foreach (RssItem item in channel.Items)
		{
			if (item != null)
			{
				WriteItem(item);
			}
		}
		m_writer.WriteEndElement();
	}

	private void WriteItem(RssItem item)
	{
		m_writer.WriteStartElement("item");
		WriteRssElement("title", item.Title);
		WriteRssElement("link", item.Link);
		m_writer.WriteStartElement("description");
		m_writer.WriteCData(item.Description);
		m_writer.WriteEndElement();
		WriteRssElement("author", item.Author);
		RssEnclosure enclosure = item.Enclosure;
		if (enclosure != null)
		{
			m_writer.WriteStartElement("enclosure");
			m_writer.WriteAttributeString("url", enclosure.Url.ToString());
			if (enclosure.Length != -1)
			{
				m_writer.WriteAttributeString("length", enclosure.Length.ToString(CultureInfo.InvariantCulture));
			}
			m_writer.WriteAttributeString("type", enclosure.Type);
			m_writer.WriteEndElement();
		}
		WriteRssElement("category", item.Category);
		WriteRssElement("pubDate", item.PubDate);
		m_writer.WriteStartElement("guid");
		m_writer.WriteAttributeString("isPermaLink", "true");
		m_writer.WriteString(item.Link.ToString());
		m_writer.WriteEndElement();
		m_writer.WriteEndElement();
	}

	private void WriteRssElement(string name, string element)
	{
		if (!string.IsNullOrEmpty(element))
		{
			m_writer.WriteElementString(name, element);
		}
	}

	private void WriteRssElement(string name, Uri element)
	{
		if (element != RssDefault.Uri)
		{
			m_writer.WriteElementString(name, element.ToString());
		}
	}

	private void WriteRssElement(string name, DateTime element)
	{
		if (element != RssDefault.DateTime)
		{
			m_writer.WriteElementString(name, element.ToString("r", CultureInfo.InvariantCulture));
		}
	}

	private void WriteRssElement(string name, int element)
	{
		if (element != -1)
		{
			m_writer.WriteElementString(name, element.ToString(CultureInfo.InvariantCulture));
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!disposed)
		{
			if (disposing && m_writer != null)
			{
				m_writer.Dispose();
			}
			m_writer = null;
			disposed = true;
		}
	}
}
