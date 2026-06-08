using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.Office.Server.Search.Internal.Protocols.SiteData;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SharePoint2006;

internal class SiteDataImplForSTS_VERSION_V4 : SiteDataImpl
{
	protected SiteDataImplForSTS_VERSION_V4(CProtocolHelper protocolHelper, SiteDataVersions version)
		: base(protocolHelper, version)
	{
	}

	internal SiteDataImplForSTS_VERSION_V4(CProtocolHelper protocolHelper)
		: this(protocolHelper, SiteDataVersions.Office14)
	{
	}

	internal override string GetWSSChanges(string wssServerUrl, ObjectType objectType, string contentDatabaseId, ref string lastChangeId, ref string currentChangeId, int iPercentageOfChanges, out bool moreChanges, int iMaxItemSizeInKB = 1024)
	{
		base.Url = wssServerUrl + "/_vti_bin/sitedata.asmx";
		base.Credentials = m_ProtocolHelper.GetCredentials(base.Url);
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
		int num = (int)objectType;
		xmlTextWriter.WriteStartElement("GetChanges");
		xmlTextWriter.WriteElementString("ObjectType", num.ToString(CultureInfo.InvariantCulture));
		xmlTextWriter.WriteElementString("ContentDatabaseId", contentDatabaseId);
		xmlTextWriter.WriteElementString("StartChangeId", lastChangeId);
		xmlTextWriter.WriteElementString("EndChangeId", currentChangeId);
		xmlTextWriter.WriteElementString("RequestLoad", iPercentageOfChanges.ToString(CultureInfo.InvariantCulture));
		xmlTextWriter.WriteElementString("GetMetadata", "False");
		xmlTextWriter.WriteElementString("IgnoreSecurityIfInherit", "True");
		xmlTextWriter.WriteElementString("RemoveInvalidXmlChars", "True");
		xmlTextWriter.WriteElementString("MaxItemSizeInKB", iMaxItemSizeInKB.ToString(CultureInfo.InvariantCulture));
		xmlTextWriter.WriteEndElement();
		moreChanges = false;
		lastChangeId = string.Empty;
		currentChangeId = string.Empty;
		string xmlInput = stringWriter.ToString();
		using (new TimeTracker(this, 2, objectType))
		{
			return GetChangesEx(base.Version, xmlInput);
		}
	}
}
