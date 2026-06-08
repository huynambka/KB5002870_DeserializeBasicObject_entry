using System.Collections;
using System.Xml;

namespace Microsoft.AnalysisServices.BackEnd.DataWarehouse.Design;

public class RDMSCreate
{
	private RDMSTable rdmsTable;

	private ArrayList colColumns = new ArrayList();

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

	public ArrayList Columns
	{
		get
		{
			return colColumns;
		}
		set
		{
			colColumns = value;
		}
	}

	public XmlNode GetXmlNode(XmlDocument xmlDoc)
	{
		XmlNode xmlNode = xmlDoc.CreateElement("Create");
		xmlNode.AppendChild(rdmsTable.GetXmlNode(xmlDoc));
		XmlNode xmlNode2 = xmlDoc.CreateElement("ColumnDefinitions");
		foreach (RDMSColumn column in Columns)
		{
			xmlNode2.AppendChild(column.GetXmlNode(xmlDoc));
		}
		xmlNode.AppendChild(xmlNode2);
		return xmlNode;
	}
}
