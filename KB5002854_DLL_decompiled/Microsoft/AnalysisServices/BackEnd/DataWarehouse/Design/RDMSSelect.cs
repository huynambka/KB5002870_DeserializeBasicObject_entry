using System.Collections;
using System.Xml;

namespace Microsoft.AnalysisServices.BackEnd.DataWarehouse.Design;

public class RDMSSelect
{
	private ArrayList colColumns = new ArrayList();

	private ArrayList colCounts = new ArrayList();

	private ArrayList colMaxs = new ArrayList();

	private RDMSFrom rdmsFrom;

	private RDMSWhere rdmsWhere;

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

	public ArrayList Counts
	{
		get
		{
			return colCounts;
		}
		set
		{
			colCounts = value;
		}
	}

	public ArrayList Maxs
	{
		get
		{
			return colMaxs;
		}
		set
		{
			colMaxs = value;
		}
	}

	public RDMSFrom RDMSFrom
	{
		get
		{
			return rdmsFrom;
		}
		set
		{
			rdmsFrom = value;
		}
	}

	public RDMSWhere RDMSWhere
	{
		get
		{
			return rdmsWhere;
		}
		set
		{
			rdmsWhere = value;
		}
	}

	public RDMSSelect()
	{
		rdmsFrom = new RDMSFrom();
	}

	public XmlNode GetXmlNode(XmlDocument xmlDoc)
	{
		XmlNode xmlNode = xmlDoc.CreateElement("Select");
		if (distinct)
		{
			XmlNode newChild = xmlDoc.CreateElement("Distinct");
			xmlNode.AppendChild(newChild);
		}
		XmlNode xmlNode2 = xmlDoc.CreateElement("ColumnExpressions");
		foreach (RDMSColumn column in Columns)
		{
			xmlNode2.AppendChild(column.GetXmlNode(xmlDoc));
		}
		foreach (RDMSCount count in Counts)
		{
			xmlNode2.AppendChild(count.GetXmlNode(xmlDoc));
		}
		foreach (RDMSMax max in Maxs)
		{
			xmlNode2.AppendChild(max.GetXmlNode(xmlDoc));
		}
		xmlNode.AppendChild(xmlNode2);
		if (rdmsFrom != null)
		{
			xmlNode.AppendChild(rdmsFrom.GetXmlNode(xmlDoc));
		}
		if (rdmsWhere != null)
		{
			XmlNode xmlNode3 = xmlDoc.CreateElement("Where");
			xmlNode3.AppendChild(rdmsWhere.GetXmlNode(xmlDoc));
			xmlNode.AppendChild(xmlNode3);
		}
		return xmlNode;
	}
}
