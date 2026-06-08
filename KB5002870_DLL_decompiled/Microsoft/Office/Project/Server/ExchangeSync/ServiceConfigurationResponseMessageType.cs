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
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
public class ServiceConfigurationResponseMessageType : ResponseMessageType
{
	private MailTipsServiceConfiguration mailTipsConfigurationField;

	private UnifiedMessageServiceConfiguration unifiedMessagingConfigurationField;

	private ProtectionRulesServiceConfiguration protectionRulesConfigurationField;

	public MailTipsServiceConfiguration MailTipsConfiguration
	{
		get
		{
			return mailTipsConfigurationField;
		}
		set
		{
			mailTipsConfigurationField = value;
		}
	}

	public UnifiedMessageServiceConfiguration UnifiedMessagingConfiguration
	{
		get
		{
			return unifiedMessagingConfigurationField;
		}
		set
		{
			unifiedMessagingConfigurationField = value;
		}
	}

	public ProtectionRulesServiceConfiguration ProtectionRulesConfiguration
	{
		get
		{
			return protectionRulesConfigurationField;
		}
		set
		{
			protectionRulesConfigurationField = value;
		}
	}
}
