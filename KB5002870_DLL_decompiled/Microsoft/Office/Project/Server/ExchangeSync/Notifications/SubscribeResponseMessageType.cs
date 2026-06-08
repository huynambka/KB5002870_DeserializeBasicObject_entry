using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync.Notifications;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
public class SubscribeResponseMessageType : ResponseMessageType
{
	private string subscriptionIdField;

	private string watermarkField;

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
