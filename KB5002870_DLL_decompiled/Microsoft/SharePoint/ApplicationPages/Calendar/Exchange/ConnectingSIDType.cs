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
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class ConnectingSIDType
{
	private string principalNameField;

	private string sIDField;

	private string primarySmtpAddressField;

	[XmlElement(Order = 0)]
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

	[XmlElement(Order = 1)]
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

	[XmlElement(Order = 2)]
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
