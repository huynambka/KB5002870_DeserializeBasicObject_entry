using System.Xml;

namespace Microsoft.AnalysisServices.BackEnd.DataWarehouse.Design;

public class RDMSTable
{
	private RDMSOpaqueExpression rdmsOpaqueExpression;

	private string schemaName;

	private string tableName;

	private string alias;

	public string SchemaName
	{
		get
		{
			return schemaName;
		}
		set
		{
			schemaName = value;
		}
	}

	public string TableName
	{
		get
		{
			return tableName;
		}
		set
		{
			tableName = value;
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

	public RDMSTable(string schemaName, string tableName)
	{
		this.schemaName = schemaName;
		this.tableName = tableName;
	}

	public RDMSTable(string schemaName, string tableName, string alias)
	{
		this.schemaName = schemaName;
		this.tableName = tableName;
		this.alias = alias;
	}

	public RDMSTable(RDMSOpaqueExpression rdmsOpaqueExpression, string alias)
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
			xmlNode = xmlDoc.CreateElement("Table");
			if (schemaName != null)
			{
				XmlNode xmlNode2 = xmlDoc.CreateElement("Schema");
				xmlNode2.InnerText = schemaName;
				xmlNode.AppendChild(xmlNode2);
			}
			if (tableName != null)
			{
				XmlNode xmlNode3 = xmlDoc.CreateElement("Name");
				xmlNode3.InnerText = tableName;
				xmlNode.AppendChild(xmlNode3);
			}
		}
		if (alias != null)
		{
			RDMSTable rDMSTable = new RDMSTable(null, alias, null);
			XmlNode xmlNode4 = rDMSTable.GetXmlNode(xmlDoc);
			XmlNode xmlNode5 = xmlDoc.CreateElement("As");
			xmlNode5.AppendChild(xmlNode);
			xmlNode5.AppendChild(xmlNode4);
			return xmlNode5;
		}
		return xmlNode;
	}
}
