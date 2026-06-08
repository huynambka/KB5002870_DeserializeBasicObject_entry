using System.Xml;

namespace Microsoft.AnalysisServices.BackEnd.DataWarehouse.Design;

public class RDMSColumnUpdate
{
	private RDMSColumn rdmsColumn;

	private RDMSOpaqueExpression rdmsOpaqueExpression;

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

	public RDMSColumn RDMSColumn
	{
		get
		{
			return rdmsColumn;
		}
		set
		{
			rdmsColumn = value;
		}
	}

	public XmlNode GetXmlNode(XmlDocument xmlDoc)
	{
		XmlNode xmlNode = xmlDoc.CreateElement("Assign");
		xmlNode.AppendChild(rdmsColumn.GetXmlNode(xmlDoc));
		if (rdmsOpaqueExpression != null)
		{
			xmlNode.AppendChild(rdmsOpaqueExpression.GetXmlNode(xmlDoc));
		}
		return xmlNode;
	}
}
