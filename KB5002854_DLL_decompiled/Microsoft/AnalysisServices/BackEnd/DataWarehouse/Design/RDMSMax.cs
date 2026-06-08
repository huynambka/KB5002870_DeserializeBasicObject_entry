using System.Xml;

namespace Microsoft.AnalysisServices.BackEnd.DataWarehouse.Design;

public class RDMSMax
{
	private RDMSColumn column;

	public RDMSColumn Column
	{
		get
		{
			return column;
		}
		set
		{
			column = value;
		}
	}

	public RDMSMax()
	{
	}

	public RDMSMax(RDMSColumn column)
	{
		this.column = column;
	}

	public XmlNode GetXmlNode(XmlDocument xmlDoc)
	{
		XmlNode xmlNode = xmlDoc.CreateElement("Max");
		if (column != null)
		{
			xmlNode.AppendChild(column.GetXmlNode(xmlDoc));
		}
		return xmlNode;
	}
}
