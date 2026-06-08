using System;
using System.Xml;

namespace Microsoft.AnalysisServices.BackEnd.DataWarehouse.Design;

public class RDMSSample
{
	private RDMSSelect rdmsSelect;

	private long maxRowCount;

	public long MaxRowCount
	{
		get
		{
			return maxRowCount;
		}
		set
		{
			maxRowCount = value;
		}
	}

	public RDMSSelect RDMSSelect
	{
		get
		{
			return rdmsSelect;
		}
		set
		{
			rdmsSelect = value;
		}
	}

	public RDMSSample()
	{
		rdmsSelect = new RDMSSelect();
	}

	public XmlNode GetXmlNode(XmlDocument xmlDoc)
	{
		XmlNode xmlNode = xmlDoc.CreateElement("Sample");
		xmlNode.AppendChild(rdmsSelect.GetXmlNode(xmlDoc));
		XmlNode xmlNode2 = xmlDoc.CreateElement("MaxRowCount");
		xmlNode2.InnerText = Convert.ToString(MaxRowCount);
		xmlNode.AppendChild(xmlNode2);
		return xmlNode;
	}
}
