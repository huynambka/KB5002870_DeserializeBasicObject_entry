using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("svcutil", "3.0.4506.648")]
[Serializable]
[XmlInclude(typeof(BaseObjectChangedEventType))]
[XmlInclude(typeof(ModifiedEventType))]
[XmlInclude(typeof(MovedCopiedEventType))]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class BaseNotificationEventType
{
	private string watermarkField;

	[XmlElement(Order = 0)]
	public string Watermark
	{
		get
		{
			return watermarkField;
		}
		set
		{
			watermarkField = value;
		}
	}
}
