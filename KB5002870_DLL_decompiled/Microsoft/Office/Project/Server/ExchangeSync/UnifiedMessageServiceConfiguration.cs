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
public class UnifiedMessageServiceConfiguration : ServiceConfiguration
{
	private bool umEnabledField;

	private string playOnPhoneDialStringField;

	private bool playOnPhoneEnabledField;

	public bool UmEnabled
	{
		get
		{
			return umEnabledField;
		}
		set
		{
			umEnabledField = value;
		}
	}

	public string PlayOnPhoneDialString
	{
		get
		{
			return playOnPhoneDialStringField;
		}
		set
		{
			playOnPhoneDialStringField = value;
		}
	}

	public bool PlayOnPhoneEnabled
	{
		get
		{
			return playOnPhoneEnabledField;
		}
		set
		{
			playOnPhoneEnabledField = value;
		}
	}
}
