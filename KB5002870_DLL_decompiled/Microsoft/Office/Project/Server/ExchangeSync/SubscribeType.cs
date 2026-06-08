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
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
public class SubscribeType : BaseRequestType
{
	private BaseSubscriptionRequestType itemField;

	[XmlElement("PullSubscriptionRequest", typeof(PullSubscriptionRequestType))]
	[XmlElement("PushSubscriptionRequest", typeof(PushSubscriptionRequestType))]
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
