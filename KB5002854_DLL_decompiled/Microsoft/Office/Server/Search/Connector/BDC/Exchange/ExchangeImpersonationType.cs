using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Web.Services.Protocols;
using System.Xml.Serialization;

namespace Microsoft.Office.Server.Search.Connector.BDC.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
[Serializable]
[XmlRoot("ExchangeImpersonation", Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class ExchangeImpersonationType : SoapHeader
{
	private ConnectingSIDType connectingSIDField;

	public ConnectingSIDType ConnectingSID
	{
		get
		{
			return connectingSIDField;
		}
		set
		{
			connectingSIDField = value;
		}
	}
}
