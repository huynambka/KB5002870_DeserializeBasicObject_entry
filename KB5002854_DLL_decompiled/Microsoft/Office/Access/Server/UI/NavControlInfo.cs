using System;
using System.Runtime.Serialization;
using System.Xml;

namespace Microsoft.Office.Access.Server.UI;

[DataContract]
public class NavControlInfo : StaticControlInfo
{
	[DataMember(EmitDefaultValue = false)]
	public string NavParent { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string Target { get; set; }

	[DataMember(EmitDefaultValue = true)]
	public ControlSpan Span { get; set; }

	internal NavControlInfo(XmlElement controlNode, ControlType type)
		: base(controlNode, type)
	{
		Span = ControlSpan.Horizontal;
	}

	internal override bool ProcessAttribute(string name, string value, IFormXmlParser parser)
	{
		bool result = base.ProcessAttribute(name, value, parser);
		switch (name)
		{
		case "Span":
			Span = (ControlSpan)Enum.Parse(typeof(ControlSpan), value, ignoreCase: true);
			result = false;
			break;
		case "NavigationParent":
			NavParent = value;
			break;
		case "NavigationTargetSubform":
			Target = value;
			break;
		}
		return result;
	}
}
