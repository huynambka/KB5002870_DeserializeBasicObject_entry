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
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class PushSubscriptionRequestType : BaseSubscriptionRequestType
{
	private int statusFrequencyField;

	private string uRLField;

	public int StatusFrequency
	{
		get
		{
			return statusFrequencyField;
		}
		set
		{
			statusFrequencyField = value;
		}
	}

	public string URL
	{
		get
		{
			return uRLField;
		}
		set
		{
			uRLField = value;
		}
	}
}
