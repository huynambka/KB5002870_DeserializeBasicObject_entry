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
public class PhoneCallInformationType
{
	private PhoneCallStateType phoneCallStateField;

	private ConnectionFailureCauseType connectionFailureCauseField;

	private string sIPResponseTextField;

	private int sIPResponseCodeField;

	private bool sIPResponseCodeFieldSpecified;

	public PhoneCallStateType PhoneCallState
	{
		get
		{
			return phoneCallStateField;
		}
		set
		{
			phoneCallStateField = value;
		}
	}

	public ConnectionFailureCauseType ConnectionFailureCause
	{
		get
		{
			return connectionFailureCauseField;
		}
		set
		{
			connectionFailureCauseField = value;
		}
	}

	public string SIPResponseText
	{
		get
		{
			return sIPResponseTextField;
		}
		set
		{
			sIPResponseTextField = value;
		}
	}

	public int SIPResponseCode
	{
		get
		{
			return sIPResponseCodeField;
		}
		set
		{
			sIPResponseCodeField = value;
		}
	}

	[XmlIgnore]
	public bool SIPResponseCodeSpecified
	{
		get
		{
			return sIPResponseCodeFieldSpecified;
		}
		set
		{
			sIPResponseCodeFieldSpecified = value;
		}
	}
}
