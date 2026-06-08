using System.Runtime.Serialization;
using System.Xml;

namespace Microsoft.Office.Access.Server.UI;

[DataContract]
public class LabelControlInfo : StaticControlInfo
{
	[DataMember(EmitDefaultValue = false)]
	public string Association { get; set; }

	internal LabelControlInfo(XmlElement controlNode, ControlType type)
		: base(controlNode, type)
	{
	}

	internal override bool ProcessAttribute(string name, string value, IFormXmlParser parser)
	{
		bool result = false;
		string text;
		if ((text = name) != null && text == "Association")
		{
			Association = value;
		}
		else
		{
			result = base.ProcessAttribute(name, value, parser);
		}
		return result;
	}
}
