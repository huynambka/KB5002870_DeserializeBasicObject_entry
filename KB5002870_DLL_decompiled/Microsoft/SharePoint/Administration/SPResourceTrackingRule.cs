using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPResourceTrackingRule
{
	private SPResourceTrackingRuleKey m_ruleKey;

	private SPResourceTrackingRuleValue m_ruleValue;

	private SPResourceTrackingSettings m_scopeSettings;

	public SPResourceKind Kind => m_ruleKey.Kind;

	public string AppliesTo => m_ruleKey.AppliesTo;

	public int ThrottlingLimit => m_ruleValue.ThrottlingLimit;

	public Dictionary<string, SPResourceThrottlingThresholds> CustomThrottlingLimits => m_ruleValue.CustomThrottlingLimits;

	public int LoggingLimit => m_ruleValue.LoggingLimit;

	internal SPResourceTrackingRule(SPResourceTrackingRuleKey ruleKey, SPResourceTrackingRuleValue ruleValue, SPResourceTrackingSettings scopeSettings)
	{
		m_ruleKey = ruleKey;
		m_ruleValue = ruleValue;
		m_scopeSettings = scopeSettings;
	}

	public void Remove()
	{
		m_scopeSettings.Rules.Remove(m_ruleKey);
	}
}
