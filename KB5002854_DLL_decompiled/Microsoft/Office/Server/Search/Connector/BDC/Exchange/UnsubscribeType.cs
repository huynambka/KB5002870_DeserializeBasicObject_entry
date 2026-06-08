using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Server.Search.Connector.BDC.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
public class UnsubscribeType : BaseRequestType
{
	private string subscriptionIdField;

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
}
