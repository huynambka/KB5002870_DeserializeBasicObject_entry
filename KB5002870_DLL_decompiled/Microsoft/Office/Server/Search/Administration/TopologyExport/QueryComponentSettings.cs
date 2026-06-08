using System.Globalization;
using System.Xml;

namespace Microsoft.Office.Server.Search.Administration.TopologyExport;

public sealed class QueryComponentSettings : ComponentSettings
{
	private bool failoverOnly;

	private QueryComponentSummaryState summaryState;

	private int number = -1;

	public bool FailoverOnly
	{
		get
		{
			return failoverOnly;
		}
		set
		{
			failoverOnly = value;
		}
	}

	internal QueryComponentSummaryState SummaryState
	{
		get
		{
			return summaryState;
		}
		set
		{
			summaryState = value;
		}
	}

	internal int Number
	{
		get
		{
			return number;
		}
		set
		{
			number = value;
		}
	}

	internal override void FromXml(XmlNode xmlNode)
	{
		base.FromXml(xmlNode);
		XmlNode xmlNode2 = xmlNode["FailoverOnly"];
		if (xmlNode2 != null)
		{
			FailoverOnly = bool.Parse(xmlNode2.InnerText);
		}
		else
		{
			FailoverOnly = false;
		}
		XmlNode xmlNode3 = xmlNode["Number"];
		if (xmlNode3 != null && !int.TryParse(xmlNode3.InnerText, NumberStyles.Integer, CultureInfo.InvariantCulture, out number))
		{
			number = 0;
		}
	}

	internal override void WriteXml(XmlWriter writer, TopologySettingsXmlOptions options)
	{
		base.WriteXml(writer, options);
		writer.WriteElementString("FailoverOnly", FailoverOnly.ToString());
		if ((options & TopologySettingsXmlOptions.WriteForTopolgyUI) > TopologySettingsXmlOptions.None)
		{
			writer.WriteElementString("Number", Number.ToString(CultureInfo.InvariantCulture));
		}
	}
}
