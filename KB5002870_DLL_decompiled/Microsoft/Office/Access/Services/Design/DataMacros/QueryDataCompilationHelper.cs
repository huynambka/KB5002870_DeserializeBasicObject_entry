using System.Xml;

namespace Microsoft.Office.Access.Services.Design.DataMacros;

internal class QueryDataCompilationHelper
{
	private string m_listName;

	private string m_query;

	private string m_alias;

	private string m_whereCondition;

	private string m_parameters;

	public string ListName => m_listName;

	public string Query => m_query;

	public string Alias => m_alias;

	public string WhereCondition => m_whereCondition;

	public string Parameters => m_parameters;

	public void ParseDataSection(XmlReader axlReader)
	{
		axlReader.ReadStartElement();
		if (!(axlReader.Name == "Data"))
		{
			return;
		}
		m_alias = axlReader.GetAttribute("Alias");
		XmlReader xmlReader = null;
		try
		{
			xmlReader = axlReader.ReadSubtree();
			xmlReader.ReadStartElement();
			if (xmlReader.Name == "Query")
			{
				m_query = xmlReader.ReadOuterXml();
			}
			else if (xmlReader.Name == "Reference")
			{
				xmlReader.Read();
				if (xmlReader.NodeType == XmlNodeType.Text)
				{
					m_listName = xmlReader.Value;
					xmlReader.Read();
				}
				if (xmlReader.NodeType == XmlNodeType.EndElement && xmlReader.Name == "Reference")
				{
					xmlReader.ReadEndElement();
				}
			}
			if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.Name == "WhereCondition")
			{
				xmlReader.Read();
				if (xmlReader.NodeType == XmlNodeType.Text || xmlReader.NodeType == XmlNodeType.CDATA)
				{
					m_whereCondition = xmlReader.Value;
					xmlReader.Read();
				}
				if (xmlReader.NodeType == XmlNodeType.EndElement && xmlReader.Name == "WhereCondition")
				{
					xmlReader.ReadEndElement();
				}
			}
			if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.Name == "Parameters")
			{
				m_parameters = xmlReader.ReadOuterXml();
			}
		}
		finally
		{
			xmlReader?.Close();
		}
		if (!axlReader.IsEmptyElement)
		{
			axlReader.ReadEndElement();
		}
		else
		{
			axlReader.Read();
		}
	}
}
