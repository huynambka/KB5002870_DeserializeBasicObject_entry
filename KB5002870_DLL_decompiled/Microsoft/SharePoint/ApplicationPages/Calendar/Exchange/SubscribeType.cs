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
public class SubscribeType : BaseRequestType
{
	private BaseSubscriptionRequestType itemField;

	[XmlElement("PullSubscriptionRequest", typeof(PullSubscriptionRequestType), Order = 0)]
	[XmlElement("PushSubscriptionRequest", typeof(PushSubscriptionRequestType), Order = 0)]
	public BaseSubscriptionRequestType Item
	{
		get
		{
			return itemField;
		}
		set
		{
			itemField = value;
		}
	}
}
