using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.4016")]
[Serializable]
[XmlInclude(typeof(CancelCalendarItemType))]
[XmlInclude(typeof(ForwardItemType))]
[XmlInclude(typeof(ReplyAllToItemType))]
[XmlInclude(typeof(ReplyToItemType))]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class SmartResponseType : SmartResponseBaseType
{
	private BodyType newBodyContentField;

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
