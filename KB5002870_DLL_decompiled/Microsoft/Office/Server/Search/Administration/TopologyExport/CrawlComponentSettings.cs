using System.Collections.Generic;
using System.Globalization;
using System.Xml;

namespace Microsoft.Office.Server.Search.Administration.TopologyExport;

public sealed class CrawlComponentSettings : ComponentSettings
{
	private CrawlComponentSummaryState summaryState;

	private int number;

	internal CrawlComponentSummaryState SummaryState => summaryState;

	internal int Number => number;

	internal void CopyFrom(CrawlComponent cc, bool bActiveTopology)
	{
		base.ServerName = cc.ServerName;
		base.IndexLocation = cc.IndexLocation;
		base.ComponentId = cc.Id;
		number = cc.Number;
		summaryState = cc.SummaryState;
		if (bActiveTopology)
		{
			base.State = TopologyComponentState.NoChanges;
		}
	}

	internal void FromXml(XmlNode xmlNode, List<CrawlStoreSettings> crawlStores)
	{
		base.FromXml(xmlNode);
		XmlNode xmlNode2 = xmlNode["Number"];
		if (xmlNode2 != null && !int.TryParse(xmlNode2.InnerText, out number))
		{
			number = 0;
		}
	}

	internal override void WriteXml(XmlWriter writer, TopologySettingsXmlOptions options)
	{
		base.WriteXml(writer, options);
		if ((options & TopologySettingsXmlOptions.WriteForTopolgyUI) > TopologySettingsXmlOptions.None)
		{
			writer.WriteElementString("Number", Number.ToString(CultureInfo.InvariantCulture));
		}
	}
}
