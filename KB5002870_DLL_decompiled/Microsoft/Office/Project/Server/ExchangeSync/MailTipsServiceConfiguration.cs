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
public class MailTipsServiceConfiguration : ServiceConfiguration
{
	private bool mailTipsEnabledField;

	private int maxRecipientsPerGetMailTipsRequestField;

	private int maxMessageSizeField;

	private int largeAudienceThresholdField;

	private bool showExternalRecipientCountField;

	private SmtpDomain[] internalDomainsField;

	public bool MailTipsEnabled
	{
		get
		{
			return mailTipsEnabledField;
		}
		set
		{
			mailTipsEnabledField = value;
		}
	}

	public int MaxRecipientsPerGetMailTipsRequest
	{
		get
		{
			return maxRecipientsPerGetMailTipsRequestField;
		}
		set
		{
			maxRecipientsPerGetMailTipsRequestField = value;
		}
	}

	public int MaxMessageSize
	{
		get
		{
			return maxMessageSizeField;
		}
		set
		{
			maxMessageSizeField = value;
		}
	}

	public int LargeAudienceThreshold
	{
		get
		{
			return largeAudienceThresholdField;
		}
		set
		{
			largeAudienceThresholdField = value;
		}
	}

	public bool ShowExternalRecipientCount
	{
		get
		{
			return showExternalRecipientCountField;
		}
		set
		{
			showExternalRecipientCountField = value;
		}
	}

	[XmlArrayItem("Domain", IsNullable = false)]
	public SmtpDomain[] InternalDomains
	{
		get
		{
			return internalDomainsField;
		}
		set
		{
			internalDomainsField = value;
		}
	}
}
