using System.Collections;
using System.Xml;

namespace Microsoft.AnalysisServices.BackEnd.DataWarehouse.Design;

public class RDMSInsert
{
	private RDMSTable rdmsTable;

	private ArrayList columnUpdates = new ArrayList();

	public RDMSTable Table
	{
		get
		{
			return rdmsTable;
		}
		set
		{
			rdmsTable = value;
		}
	}

	public ArrayList ColumnUpdates
	{
		get
		{
			return columnUpdates;
		}
		set
		{
			columnUpdates = value;
		}
	}

	public XmlNode GetXmlNode(XmlDocument xmlDoc)
	{
		XmlNode xmlNode = xmlDoc.CreateElement("Insert");
		XmlNode xmlNode2 = xmlDoc.CreateElement("Target");
		xmlNode2.AppendChild(rdmsTable.GetXmlNode(xmlDoc));
		XmlNode xmlNode3 = xmlDoc.CreateElement("ColumnUpdates");
		foreach (RDMSColumnUpdate columnUpdate in columnUpdates)
		{
			xmlNode3.AppendChild(columnUpdate.GetXmlNode(xmlDoc));
		}
		xmlNode2.AppendChild(xmlNode3);
		xmlNode.AppendChild(xmlNode2);
		return xmlNode;
	}
}
