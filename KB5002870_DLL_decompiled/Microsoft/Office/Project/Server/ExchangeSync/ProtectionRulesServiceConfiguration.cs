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
public class ProtectionRulesServiceConfiguration : ServiceConfiguration
{
	private ProtectionRuleType[] rulesField;

	private SmtpDomain[] internalDomainsField;

	private int refreshIntervalField;

	[XmlArrayItem("Rule", IsNullable = false)]
	public ProtectionRuleType[] Rules
	{
		get
		{
			return rulesField;
		}
		set
		{
			rulesField = value;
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

	[XmlAttribute]
	public int RefreshInterval
	{
		get
		{
			return refreshIntervalField;
		}
		set
		{
			refreshIntervalField = value;
		}
	}
}
