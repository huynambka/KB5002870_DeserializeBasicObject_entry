using System.Xml;

namespace Microsoft.AnalysisServices.BackEnd.DataWarehouse.Design;

public class RDMSOpaqueExpression
{
	private string opaqueExpression;

	public string OpaqueExpression
	{
		get
		{
			return opaqueExpression;
		}
		set
		{
			opaqueExpression = value;
		}
	}

	public RDMSOpaqueExpression(string opaqueExpression)
	{
		this.opaqueExpression = opaqueExpression;
	}

	public XmlNode GetXmlNode(XmlDocument xmlDoc)
	{
		if (opaqueExpression != null)
		{
			XmlNode xmlNode = xmlDoc.CreateElement("OpaqueExpression");
			xmlNode.InnerText = opaqueExpression;
			return xmlNode;
		}
		return null;
	}
}
