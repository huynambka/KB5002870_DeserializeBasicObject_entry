using System.Runtime.Serialization;
using System.Xml;

namespace Microsoft.Office.Access.Server.UI;

[DataContract]
public class NavTabInfo : StaticControlInfo
{
	[DataMember(EmitDefaultValue = false)]
	public string Where { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string ParentTab { get; set; }

	internal NavTabInfo(XmlElement controlNode, ControlType type)
		: base(controlNode, type)
	{
	}

	internal override bool ProcessAttribute(string name, string value, IFormXmlParser parser)
	{
		bool result = true;
		switch (name)
		{
		case "NavigationTargetName":
			parser.ProcessSourceObject(value, this);
			break;
		case "NavigationWhereClause":
			Where = parser.ProcessWhereCondition(value);
			break;
		case "NavigationParentButton":
			ParentTab = value;
			break;
		default:
			result = base.ProcessAttribute(name, value, parser);
			break;
		}
		return result;
	}
}
