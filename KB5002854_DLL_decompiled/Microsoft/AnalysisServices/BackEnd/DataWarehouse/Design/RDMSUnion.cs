using System.Collections;
using System.Xml;

namespace Microsoft.AnalysisServices.BackEnd.DataWarehouse.Design;

public class RDMSUnion
{
	private bool useUnionAll;

	private ArrayList rdmsSelects;

	public ArrayList RDMSSelects
	{
		get
		{
			return rdmsSelects;
		}
		set
		{
			rdmsSelects = value;
		}
	}

	public RDMSUnion(bool useUnionAll)
	{
		this.useUnionAll = useUnionAll;
		rdmsSelects = new ArrayList();
	}

	public XmlNode GetXmlNode(XmlDocument xmlDoc)
	{
		XmlNode xmlNode = xmlDoc.CreateElement(useUnionAll ? "UnionAll" : "Union");
		foreach (RDMSSelect rdmsSelect in rdmsSelects)
		{
			xmlNode.AppendChild(rdmsSelect.GetXmlNode(xmlDoc));
		}
		return xmlNode;
	}
}
