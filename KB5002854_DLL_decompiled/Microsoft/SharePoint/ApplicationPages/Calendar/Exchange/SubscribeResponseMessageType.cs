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
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
public class SubscribeResponseMessageType : ResponseMessageType
{
	private string subscriptionIdField;

	private string watermarkField;

	[XmlElement(Order = 0)]
	public string SubscriptionId
	{
		get
		{
			return subscriptionIdField;
		}
		set
		{
			subscriptionIdField = value;
		}
	}

	[XmlElement(Order = 1)]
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
