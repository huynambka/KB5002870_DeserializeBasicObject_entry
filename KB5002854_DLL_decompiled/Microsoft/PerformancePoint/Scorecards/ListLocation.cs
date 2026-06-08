using System;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

public class ListLocation : IXmlSerializable, IEquatable<ListLocation>
{
	private const string elementSiteUrl = "siteUrlValue";

	private const string elementListUrl = "listUrlValue";

	public string SiteUrl { get; private set; }

	public string ListUrl { get; private set; }

	public ListLocation()
	{
	}

	public ListLocation(string serverRelativeSiteUrl, string serverRelativeListUrl)
	{
		SiteUrl = Helper.FixUpUrl(serverRelativeSiteUrl);
		ListUrl = Helper.FixUpUrl(serverRelativeListUrl);
	}

	public override string ToString()
	{
		return ListUrl;
	}

	public static bool IsNullOrEmpty(ListLocation location)
	{
		if (location == null || (string.IsNullOrEmpty(location.SiteUrl) && string.IsNullOrEmpty(location.ListUrl)))
		{
			return true;
		}
		return false;
	}

	public XmlSchema GetSchema()
	{
		return null;
	}

	public void ReadXml(XmlReader reader)
	{
		if (reader == null)
		{
			throw new ArgumentNullException("reader");
		}
		SiteUrl = reader.GetAttribute("siteUrlValue");
		ListUrl = reader.GetAttribute("listUrlValue");
	}

	public void WriteXml(XmlWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		writer.WriteAttributeString("siteUrlValue", SiteUrl);
		writer.WriteAttributeString("listUrlValue", ListUrl);
	}

	public override int GetHashCode()
	{
		return SiteUrl.GetHashCode() ^ ListUrl.GetHashCode();
	}

	public bool Equals(ListLocation other)
	{
		if (other != null && ListUrl.Equals(other.ListUrl, StringComparison.OrdinalIgnoreCase))
		{
			return SiteUrl.Equals(other.SiteUrl, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as ListLocation);
	}
}
