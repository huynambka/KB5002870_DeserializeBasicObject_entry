using System.Collections;
using System.Xml;

namespace Microsoft.AnalysisServices.BackEnd.DataWarehouse.Design;

public class RDMSFrom
{
	private ArrayList colTables = new ArrayList();

	public ArrayList Tables
	{
		get
		{
			return colTables;
		}
		set
		{
			colTables = value;
		}
	}

	public RDMSFrom()
	{
		colTables = new ArrayList();
	}

	public XmlNode GetXmlNode(XmlDocument xmlDoc)
	{
		XmlNode xmlNode = xmlDoc.CreateElement("Sources");
		foreach (RDMSTable colTable in colTables)
		{
			xmlNode.AppendChild(colTable.GetXmlNode(xmlDoc));
		}
		return xmlNode;
	}
}
