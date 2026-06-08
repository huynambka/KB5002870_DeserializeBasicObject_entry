using System.IO;
using System.Xml;

namespace Microsoft.AnalysisServices.BackEnd.DataWarehouse.Design;

public class RDMSXmlWrapper
{
	private RDMSCreate rdmsCreate;

	private RDMSInsert rdmsInsert;

	private RDMSSelect rdmsSelect;

	private RDMSSample rdmsSample;

	private RDMSUnion rdmsUnion;

	public RDMSCreate RDMSCreate
	{
		get
		{
			return rdmsCreate;
		}
		set
		{
			rdmsCreate = value;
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

	public RDMSInsert RDMSInsert
	{
		get
		{
			return rdmsInsert;
		}
		set
		{
			rdmsInsert = value;
		}
	}

	public RDMSUnion RDMSUnion
	{
		get
		{
			return rdmsUnion;
		}
		set
		{
			rdmsUnion = value;
		}
	}

	public RDMSSample RDMSSample
	{
		get
		{
			return rdmsSample;
		}
		set
		{
			rdmsSample = value;
		}
	}

	public string Translate(RDMSCartridge cartridge)
	{
		XmlDocument xmlDocument = new XmlDocument();
		XmlNode xmlNode = xmlDocument.CreateElement("Statement");
		if (rdmsSample != null)
		{
			xmlNode.AppendChild(rdmsSample.GetXmlNode(xmlDocument));
		}
		else if (rdmsUnion != null)
		{
			xmlNode.AppendChild(rdmsUnion.GetXmlNode(xmlDocument));
		}
		else if (rdmsSelect != null)
		{
			xmlNode.AppendChild(rdmsSelect.GetXmlNode(xmlDocument));
		}
		else if (rdmsInsert != null)
		{
			xmlNode.AppendChild(rdmsInsert.GetXmlNode(xmlDocument));
		}
		else
		{
			xmlNode.AppendChild(rdmsCreate.GetXmlNode(xmlDocument));
		}
		string xmlQuery = cartridge.Translate(xmlNode.OuterXml);
		return GetSqlStatement(xmlQuery);
	}

	private string GetSqlStatement(string xmlQuery)
	{
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(xmlQuery)))
		{
			xmlTextReader.ProhibitDtd = true;
			xmlDocument.Load(xmlTextReader);
		}
		XmlNode xmlNode = xmlDocument.LastChild.SelectSingleNode("Text");
		return xmlNode.InnerText;
	}
}
