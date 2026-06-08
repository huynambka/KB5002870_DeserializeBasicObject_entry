using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;

namespace Microsoft.SharePoint.Utilities.Syndication
{
	// Token: 0x02001FF4 RID: 8180
	internal class RssWriter : IDisposable
	{
		// Token: 0x060142D8 RID: 82648 RVA: 0x007CFB2C File Offset: 0x007CDD2C
		public RssWriter(Stream stream, Encoding encoding)
		{
			this.m_writer = new XmlTextWriter(stream, encoding);
		}

		// Token: 0x060142D9 RID: 82649 RVA: 0x007CFB44 File Offset: 0x007CDD44
		public void WriteFeed(RssFeed feed)
		{
			this.m_writer.Formatting = Formatting.Indented;
			this.WriteStartDocument(feed);
			foreach (object obj in feed.Channels)
			{
				RssChannel rssChannel = (RssChannel)obj;
				this.WriteChannel(rssChannel);
			}
			this.m_writer.WriteEndElement();
			this.m_writer.Flush();
		}

		// Token: 0x060142DA RID: 82650 RVA: 0x007CFBC8 File Offset: 0x007CDDC8
		private void WriteStartDocument(RssFeed feed)
		{
			this.m_writer.WriteProcessingInstruction("xml", "version=\"1.0\" encoding=\"UTF-8\"");
			this.m_writer.WriteComment(SPResource.GetString("RssGeneratorComment", new object[] { DateTime.Now }));
			string text = "type=\"text/xsl\" href=\"" + feed.StyleSheetUrl + "\" version=\"1.0\"";
			this.m_writer.WriteProcessingInstruction("xml-stylesheet", text);
			this.m_writer.WriteStartElement("rss");
			this.m_writer.WriteAttributeString("version", "2.0");
		}

		// Token: 0x060142DB RID: 82651 RVA: 0x007CFC60 File Offset: 0x007CDE60
		private void WriteChannel(RssChannel channel)
		{
			this.m_writer.WriteStartElement("channel");
			this.WriteRssElement("title", channel.Title);
			this.WriteRssElement("link", channel.Link);
			this.WriteRssElement("description", channel.Description);
			this.WriteRssElement("copyright", channel.Copyright);
			this.WriteRssElement("managingEditor", channel.ManagingEditor);
			this.WriteRssElement("webMaster", channel.WebMaster);
			this.WriteRssElement("lastBuildDate", channel.LastBuildDate);
			this.WriteRssElement("generator", channel.Generator);
			this.WriteRssElement("docs", channel.Docs);
			this.WriteRssElement("ttl", channel.TimeToLive);
			this.WriteRssElement("language", channel.Language);
			if (channel.TreatAsList)
			{
				this.m_writer.WriteStartElement("treatAs", "http://www.microsoft.com/schemas/rss/core/2005");
				this.m_writer.WriteString(SPResource.GetString("RssTreatAs", new object[0]));
				this.m_writer.WriteEndElement();
			}
			if (channel.Image != null && !string.IsNullOrEmpty(channel.Image.Url))
			{
				this.m_writer.WriteStartElement("image");
				this.WriteRssElement("title", channel.Image.Title);
				this.WriteRssElement("url", channel.Image.Url);
				this.WriteRssElement("link", channel.Image.Link);
				this.m_writer.WriteEndElement();
			}
			foreach (object obj in channel.Items)
			{
				RssItem rssItem = (RssItem)obj;
				if (rssItem != null)
				{
					this.WriteItem(rssItem);
				}
			}
			this.m_writer.WriteEndElement();
		}

		// Token: 0x060142DC RID: 82652 RVA: 0x007CFE4C File Offset: 0x007CE04C
		private void WriteItem(RssItem item)
		{
			this.m_writer.WriteStartElement("item");
			this.WriteRssElement("title", item.Title);
			this.WriteRssElement("link", item.Link);
			this.m_writer.WriteStartElement("description");
			this.m_writer.WriteCData(item.Description);
			this.m_writer.WriteEndElement();
			this.WriteRssElement("author", item.Author);
			RssEnclosure enclosure = item.Enclosure;
			if (enclosure != null)
			{
				this.m_writer.WriteStartElement("enclosure");
				this.m_writer.WriteAttributeString("url", enclosure.Url.ToString());
				if (enclosure.Length != -1)
				{
					this.m_writer.WriteAttributeString("length", enclosure.Length.ToString(CultureInfo.InvariantCulture));
				}
				this.m_writer.WriteAttributeString("type", enclosure.Type);
				this.m_writer.WriteEndElement();
			}
			this.WriteRssElement("category", item.Category);
			this.WriteRssElement("pubDate", item.PubDate);
			this.m_writer.WriteStartElement("guid");
			this.m_writer.WriteAttributeString("isPermaLink", "true");
			this.m_writer.WriteString(item.Link.ToString());
			this.m_writer.WriteEndElement();
			this.m_writer.WriteEndElement();
		}

		// Token: 0x060142DD RID: 82653 RVA: 0x007CFFBD File Offset: 0x007CE1BD
		private void WriteRssElement(string name, string element)
		{
			if (!string.IsNullOrEmpty(element))
			{
				this.m_writer.WriteElementString(name, element);
			}
		}

		// Token: 0x060142DE RID: 82654 RVA: 0x007CFFD4 File Offset: 0x007CE1D4
		private void WriteRssElement(string name, Uri element)
		{
			if (element != RssDefault.Uri)
			{
				this.m_writer.WriteElementString(name, element.ToString());
			}
		}

		// Token: 0x060142DF RID: 82655 RVA: 0x007CFFF5 File Offset: 0x007CE1F5
		private void WriteRssElement(string name, DateTime element)
		{
			if (element != RssDefault.DateTime)
			{
				this.m_writer.WriteElementString(name, element.ToString("r", CultureInfo.InvariantCulture));
			}
		}

		// Token: 0x060142E0 RID: 82656 RVA: 0x007D0021 File Offset: 0x007CE221
		private void WriteRssElement(string name, int element)
		{
			if (element != -1)
			{
				this.m_writer.WriteElementString(name, element.ToString(CultureInfo.InvariantCulture));
			}
		}

		// Token: 0x060142E1 RID: 82657 RVA: 0x007D003F File Offset: 0x007CE23F
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060142E2 RID: 82658 RVA: 0x007D004E File Offset: 0x007CE24E
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposed)
			{
				if (disposing && this.m_writer != null)
				{
					this.m_writer.Dispose();
				}
				this.m_writer = null;
				this.disposed = true;
			}
		}

		// Token: 0x0400D384 RID: 54148
		private XmlTextWriter m_writer;

		// Token: 0x0400D385 RID: 54149
		private bool disposed;
	}
}
