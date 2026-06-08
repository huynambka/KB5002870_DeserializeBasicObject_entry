using System.Xml;

namespace Microsoft.AnalysisServices.BackEnd.DataWarehouse.Design;

public class RDMSColumn
{
	private RDMSTable rdmsTable;

	private RDMSOpaqueExpression rdmsOpaqueExpression;

	private string columnName;

	private bool asterisk;

	private string alias;

	private RDMSType rdmsType;

	private string usage;

	private RDMSType castToType;

	public string ColumnName
	{
		get
		{
			return columnName;
		}
		set
		{
			columnName = value;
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

	public bool Asterisk
	{
		get
		{
			return asterisk;
		}
		set
		{
			asterisk = value;
		}
	}

	public RDMSTable RDMSTable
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

	public RDMSOpaqueExpression RDMSOpaqueExpression
	{
		get
		{
			return rdmsOpaqueExpression;
		}
		set
		{
			rdmsOpaqueExpression = value;
		}
	}

	public RDMSType RDMSType
	{
		get
		{
			return rdmsType;
		}
		set
		{
			rdmsType = value;
		}
	}

	public string Usage
	{
		get
		{
			return usage;
		}
		set
		{
			usage = value;
		}
	}

	public RDMSType CastToType
	{
		get
		{
			return castToType;
		}
		set
		{
			castToType = value;
		}
	}

	public RDMSColumn()
	{
	}

	public RDMSColumn(RDMSTable rdmsTable, string columnName)
	{
		this.columnName = columnName;
		this.rdmsTable = rdmsTable;
	}

	public RDMSColumn(RDMSTable rdmsTable, bool asterisk)
	{
		this.asterisk = asterisk;
		this.rdmsTable = rdmsTable;
	}

	public RDMSColumn(RDMSOpaqueExpression rdmsOpaqueExpression, string alias)
	{
		this.rdmsOpaqueExpression = rdmsOpaqueExpression;
		this.alias = alias;
	}

	public XmlNode GetXmlNode(XmlDocument xmlDoc)
	{
		XmlNode xmlNode;
		if (RDMSOpaqueExpression != null)
		{
			xmlNode = RDMSOpaqueExpression.GetXmlNode(xmlDoc);
		}
		else
		{
			xmlNode = xmlDoc.CreateElement("SQLColumn");
			if (rdmsTable != null)
			{
				xmlNode.AppendChild(rdmsTable.GetXmlNode(xmlDoc));
			}
			XmlNode xmlNode2 = xmlDoc.CreateElement("Column");
			if (asterisk)
			{
				XmlNode newChild = xmlDoc.CreateElement("Asterisk");
				xmlNode2.AppendChild(newChild);
			}
			else
			{
				XmlNode xmlNode3 = xmlDoc.CreateElement("Name");
				xmlNode3.InnerText = ColumnName;
				xmlNode2.AppendChild(xmlNode3);
			}
			xmlNode.AppendChild(xmlNode2);
			if (rdmsType != null)
			{
				xmlNode.AppendChild(rdmsType.GetXmlNode(xmlDoc));
			}
			if (usage != null)
			{
				XmlNode xmlNode4 = xmlDoc.CreateElement("Usage");
				xmlNode4.InnerText = usage;
				xmlNode.AppendChild(xmlNode4);
			}
		}
		if (castToType != null)
		{
			XmlNode xmlNode5 = xmlDoc.CreateElement("Cast");
			xmlNode5.AppendChild(xmlNode);
			xmlNode5.AppendChild(castToType.GetXmlNode(xmlDoc));
			xmlNode = xmlNode5;
			if (alias == null)
			{
				alias = ColumnName;
			}
		}
		if (alias != null)
		{
			RDMSColumn rDMSColumn = new RDMSColumn((RDMSTable)null, alias);
			XmlNode xmlNode6 = rDMSColumn.GetXmlNode(xmlDoc);
			XmlNode xmlNode7 = xmlDoc.CreateElement("As");
			xmlNode7.AppendChild(xmlNode);
			xmlNode7.AppendChild(xmlNode6);
			return xmlNode7;
		}
		return xmlNode;
	}
}
