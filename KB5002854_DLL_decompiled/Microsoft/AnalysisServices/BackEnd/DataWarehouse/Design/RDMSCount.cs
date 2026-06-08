using System.Xml;

namespace Microsoft.AnalysisServices.BackEnd.DataWarehouse.Design;

public class RDMSCount
{
	private string alias;

	private RDMSColumn column;

	private bool distinct;

	public bool Distinct
	{
		get
		{
			return distinct;
		}
		set
		{
			distinct = value;
		}
	}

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

	public string Alias
	{
		get
		{
			return alias;
		}
		set
		{
			alias = value;
		}
	}

	public RDMSCount()
	{
	}

	public RDMSCount(RDMSColumn column, bool distinct)
	{
		this.column = column;
		this.distinct = distinct;
	}

	public XmlNode GetXmlNode(XmlDocument xmlDoc)
	{
		XmlNode xmlNode = xmlDoc.CreateElement("Count");
		if (distinct)
		{
			XmlNode newChild = xmlDoc.CreateElement("Distinct");
			xmlNode.AppendChild(newChild);
		}
		if (column != null)
		{
			xmlNode.AppendChild(column.GetXmlNode(xmlDoc));
		}
		return xmlNode;
	}
}
