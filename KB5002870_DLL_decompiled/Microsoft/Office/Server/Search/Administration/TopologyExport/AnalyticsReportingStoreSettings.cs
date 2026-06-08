using System.Xml;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration.TopologyExport;

public sealed class AnalyticsReportingStoreSettings : DatabaseStoreSettings
{
	public bool IsProvisioned { get; set; }

	internal void CopyFrom(AnalyticsReportingStore analyticsReportingStore)
	{
		base.Database.CopyFrom((SPDatabase)(object)analyticsReportingStore.Database);
		IsProvisioned = true;
	}

	internal override void FromXml(XmlNode xmlNode)
	{
		base.FromXml(xmlNode);
		XmlNode xmlNode2 = xmlNode["IsProvisioned"];
		if (xmlNode2 != null)
		{
			IsProvisioned = bool.Parse(xmlNode2.InnerText);
		}
		else
		{
			IsProvisioned = false;
		}
	}

	internal override void WriteXml(XmlWriter writer, TopologySettingsXmlOptions options)
	{
		base.WriteXml(writer, options);
		if ((options & TopologySettingsXmlOptions.WriteForTopolgyUI) > TopologySettingsXmlOptions.None)
		{
			writer.WriteElementString("IsProvisioned", IsProvisioned.ToString());
		}
	}
}
