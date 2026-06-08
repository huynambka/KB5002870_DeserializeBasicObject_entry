using System.Runtime.Serialization;
using System.Xml;

namespace Microsoft.Office.Access.Server.UI;

[DataContract]
public class TabControlInfo : StaticControlInfo
{
	[DataMember(EmitDefaultValue = false)]
	public string[] TabIds { get; set; }

	internal TabControlInfo(XmlElement controlNode, ControlType type)
		: base(controlNode, type)
	{
	}

	internal override void ProcessNode(XmlElement controlNode, IFormXmlParser parser)
	{
		base.ProcessNode(controlNode, parser);
		XmlNodeList xmlNodeList = controlNode.SelectNodes("a:TabItem", parser.NamespaceManager);
		if (xmlNodeList.Count <= 0)
		{
			return;
		}
		TabIds = new string[xmlNodeList.Count];
		for (int i = 0; i < xmlNodeList.Count; i++)
		{
			XmlAttribute xmlAttribute = xmlNodeList[i].Attributes["Name", "http://schemas.microsoft.com/winfx/2009/04/xaml"];
			if (xmlAttribute != null)
			{
				TabIds[i] = xmlAttribute.Value;
			}
		}
	}
}
