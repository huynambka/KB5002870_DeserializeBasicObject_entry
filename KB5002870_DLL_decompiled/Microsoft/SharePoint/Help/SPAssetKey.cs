using System;
using System.Globalization;

namespace Microsoft.SharePoint.Help;

internal class SPAssetKey
{
	private char[] m_separator = new char[1] { ';' };

	private string m_helpAssetUrl;

	private Guid m_siteId;

	internal string HelpAssetUrl
	{
		get
		{
			return m_helpAssetUrl;
		}
		set
		{
			m_helpAssetUrl = value;
		}
	}

	public static string ColumnName => "HelpAssetKey";

	public Guid SiteId
	{
		get
		{
			return m_siteId;
		}
		set
		{
			m_siteId = value;
		}
	}

	private SPAssetKey()
	{
	}

	public SPAssetKey(string itemSiteRelativeUrl, Guid siteGuid)
	{
		if (string.IsNullOrEmpty(itemSiteRelativeUrl))
		{
			throw new ArgumentNullException("keyString");
		}
		m_helpAssetUrl = itemSiteRelativeUrl;
		m_siteId = siteGuid;
	}

	public SPAssetKey(string serializedKey)
	{
		string[] array = serializedKey.Split(m_separator, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length < 2)
		{
			throw new ArgumentException(SPResource.GetString("HelpInvalidAssetKeyFormat"));
		}
		m_helpAssetUrl = array[0];
		m_siteId = new Guid(array[1]);
	}

	public override bool Equals(object obj)
	{
		SPAssetKey sPAssetKey = (SPAssetKey)obj;
		if (string.Compare(HelpAssetUrl, sPAssetKey.HelpAssetUrl, StringComparison.OrdinalIgnoreCase) == 0)
		{
			return SiteId.Equals(sPAssetKey.SiteId);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}{1}", new object[3]
		{
			HelpAssetUrl,
			m_separator[0],
			SiteId.ToString("D")
		});
	}
}
