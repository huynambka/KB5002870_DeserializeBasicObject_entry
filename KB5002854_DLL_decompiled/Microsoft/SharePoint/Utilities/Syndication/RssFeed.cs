using System;
using System.Collections;
using System.IO;
using System.Text;

namespace Microsoft.SharePoint.Utilities.Syndication;

[Serializable]
internal class RssFeed
{
	private ArrayList m_Channels = new ArrayList();

	private string m_StyleSheetUrl;

	public string StyleSheetUrl
	{
		get
		{
			return m_StyleSheetUrl;
		}
		set
		{
			m_StyleSheetUrl = value;
		}
	}

	public ArrayList Channels => m_Channels;

	public void Write(Stream s)
	{
		using RssWriter rssWriter = new RssWriter(s, Encoding.UTF8);
		rssWriter.WriteFeed(this);
	}

	public void AddChannel(RssChannel channel)
	{
		Channels.Add(channel);
	}
}
