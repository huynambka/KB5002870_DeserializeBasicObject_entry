using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.Interfaces;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("svcutil", "3.0.4506.2152")]
[Serializable]
[XmlInclude(typeof(CancelCalendarItemType))]
[XmlInclude(typeof(ForwardItemType))]
[XmlInclude(typeof(ReplyAllToItemType))]
[XmlInclude(typeof(ReplyToItemType))]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class SmartResponseType : SmartResponseBaseType
{
	private BodyType newBodyContentField;

	[XmlElement(Order = 0)]
	public BodyType NewBodyContent
	{
		get
		{
			return newBodyContentField;
		}
		set
		{
			newBodyContentField = value;
		}
	}
}
