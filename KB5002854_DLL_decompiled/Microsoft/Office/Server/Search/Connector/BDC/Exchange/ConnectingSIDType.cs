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
public class ConnectingSIDType
{
	private string principalNameField;

	private string sIDField;

	private string primarySmtpAddressField;

	public string PrincipalName
	{
		get
		{
			return principalNameField;
		}
		set
		{
			principalNameField = value;
		}
	}

	public string SID
	{
		get
		{
			return sIDField;
		}
		set
		{
			sIDField = value;
		}
	}

	public string PrimarySmtpAddress
	{
		get
		{
			return primarySmtpAddressField;
		}
		set
		{
			primarySmtpAddressField = value;
		}
	}
}
