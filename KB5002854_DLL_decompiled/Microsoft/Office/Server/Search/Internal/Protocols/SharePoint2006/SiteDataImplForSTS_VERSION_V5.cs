using System;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.Office.Server.Search.Internal.Protocols.SiteData;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SharePoint2006;

internal class SiteDataImplForSTS_VERSION_V5 : SiteDataImplForSTS_VERSION_V4
{
	private bool m_fAllowRichText;

	internal SiteDataImplForSTS_VERSION_V5(CProtocolHelper protocolHelper)
		: base(protocolHelper, SiteDataVersions.Office15)
	{
	}

	internal override void ModifyProperty(string propertyName, object propertyValue)
	{
		if (string.Compare(propertyName, "AllowRichText", StringComparison.OrdinalIgnoreCase) == 0)
		{
			m_fAllowRichText = (bool)propertyValue;
		}
	}

	internal override string GetWSSContent(string wssServerUrl, ObjectType objectType, string objectId, string folderUrl, string itemId, bool retrieveChildItems, bool securityOnly, ref string lastItemIdOnPage, uint iRequestLoad = 100u)
	{
		base.Url = wssServerUrl + "/_vti_bin/sitedata.asmx";
		base.Credentials = m_ProtocolHelper.GetCredentials(base.Url);
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
		int num = (int)objectType;
		xmlTextWriter.WriteStartElement("GetContent");
		xmlTextWriter.WriteElementString("ObjectType", num.ToString(CultureInfo.InvariantCulture));
		xmlTextWriter.WriteElementString("ObjectId", objectId);
		xmlTextWriter.WriteElementString("FolderUrl", folderUrl);
		xmlTextWriter.WriteElementString("ItemId", itemId);
		xmlTextWriter.WriteElementString("RetrieveChildItems", retrieveChildItems.ToString(CultureInfo.InvariantCulture));
		xmlTextWriter.WriteElementString("SecurityOnly", securityOnly.ToString(CultureInfo.InvariantCulture));
		xmlTextWriter.WriteElementString("LastItemIdOnPage", lastItemIdOnPage);
		xmlTextWriter.WriteElementString("AllowRichText", m_fAllowRichText.ToString(CultureInfo.InvariantCulture));
		xmlTextWriter.WriteElementString("RequestLoad", iRequestLoad.ToString(CultureInfo.InvariantCulture));
		xmlTextWriter.WriteElementString("RemoveInvalidXmlChars", "True");
		xmlTextWriter.WriteEndElement();
		lastItemIdOnPage = null;
		string xmlInput = stringWriter.ToString();
		using (new TimeTracker(this, 1, objectType))
		{
			return GetContentEx(base.Version, xmlInput);
		}
	}
}
