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
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class InvalidRecipientType
{
	private string smtpAddressField;

	private InvalidRecipientResponseCodeType responseCodeField;

	private string messageTextField;

	public string SmtpAddress
	{
		get
		{
			return smtpAddressField;
		}
		set
		{
			smtpAddressField = value;
		}
	}

	public InvalidRecipientResponseCodeType ResponseCode
	{
		get
		{
			return responseCodeField;
		}
		set
		{
			responseCodeField = value;
		}
	}

	public string MessageText
	{
		get
		{
			return messageTextField;
		}
		set
		{
			messageTextField = value;
		}
	}
}
