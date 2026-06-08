using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class PolicyBindingDefinitionLog : SPSimpleUsageEvent
{
	internal Guid FarmId;

	internal Guid SiteSubscriptionId;

	internal Guid PolicyBindingDefinitionId;

	internal Guid PolicyDefinitionId;

	internal Guid PolicyRuleDefinitionId;

	internal Guid PolicyAssociationId;

	internal string Name;

	internal int WorkLoad;

	internal int Mode;

	internal Guid Version;

	internal int Source;

	internal DateTime CreatedDateTime;

	internal DateTime ChangedDateTime;

	internal bool IsExempt;

	internal string Scope;

	internal string AlternativeScope;

	internal int PolicyApplyStatus;

	internal int BindingType;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("FarmId", FarmId);
			dictionary.Add("SiteSubscriptionId", SiteSubscriptionId);
			dictionary.Add("PolicyBindingDefinitionId", PolicyBindingDefinitionId);
			dictionary.Add("PolicyDefinitionId", PolicyDefinitionId);
			dictionary.Add("PolicyRuleDefinitionId", PolicyRuleDefinitionId);
			dictionary.Add("PolicyAssociationId", PolicyAssociationId);
			dictionary.Add("Name", Name);
			dictionary.Add("WorkLoad", WorkLoad);
			dictionary.Add("Mode", Mode);
			dictionary.Add("Version", Version);
			dictionary.Add("Source", Source);
			dictionary.Add("CreatedDateTime", CreatedDateTime);
			dictionary.Add("ChangedDateTime", ChangedDateTime);
			dictionary.Add("IsExempt", IsExempt);
			dictionary.Add("Scope", Scope);
			dictionary.Add("AlternativeScope", AlternativeScope);
			dictionary.Add("PolicyApplyStatus", PolicyApplyStatus);
			dictionary.Add("BindingType", BindingType);
			return dictionary;
		}
	}

	public PolicyBindingDefinitionLog(Guid pFarmId, Guid pSiteSubscriptionId, Guid pPolicyBindingDefinitionId, Guid pPolicyDefinitionId, Guid pPolicyRuleDefinitionId, Guid pPolicyAssociationId, string pName, int pWorkLoad, int pMode, Guid pVersion, int pSource, DateTime pCreatedDateTime, DateTime pChangedDateTime, bool pIsExempt, string pScope, string pAlternativeScope, int pPolicyApplyStatus, int pBindingType)
	{
		FarmId = pFarmId;
		SiteSubscriptionId = pSiteSubscriptionId;
		PolicyBindingDefinitionId = pPolicyBindingDefinitionId;
		PolicyDefinitionId = pPolicyDefinitionId;
		PolicyRuleDefinitionId = pPolicyRuleDefinitionId;
		PolicyAssociationId = pPolicyAssociationId;
		Name = pName;
		WorkLoad = pWorkLoad;
		Mode = pMode;
		Version = pVersion;
		Source = pSource;
		CreatedDateTime = pCreatedDateTime;
		ChangedDateTime = pChangedDateTime;
		IsExempt = pIsExempt;
		Scope = pScope;
		AlternativeScope = pAlternativeScope;
		PolicyApplyStatus = pPolicyApplyStatus;
		BindingType = pBindingType;
	}

	internal PolicyBindingDefinitionLog()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("PolicyBindingDefinitionLog", PropertyDictionary);
	}

	public static void WriteLog(Guid pFarmId, Guid pSiteSubscriptionId, Guid pPolicyBindingDefinitionId, Guid pPolicyDefinitionId, Guid pPolicyRuleDefinitionId, Guid pPolicyAssociationId, string pName, int pWorkLoad, int pMode, Guid pVersion, int pSource, DateTime pCreatedDateTime, DateTime pChangedDateTime, bool pIsExempt, string pScope, string pAlternativeScope, int pPolicyApplyStatus, int pBindingType)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("FarmId", pFarmId);
		dictionary.Add("SiteSubscriptionId", pSiteSubscriptionId);
		dictionary.Add("PolicyBindingDefinitionId", pPolicyBindingDefinitionId);
		dictionary.Add("PolicyDefinitionId", pPolicyDefinitionId);
		dictionary.Add("PolicyRuleDefinitionId", pPolicyRuleDefinitionId);
		dictionary.Add("PolicyAssociationId", pPolicyAssociationId);
		dictionary.Add("Name", pName);
		dictionary.Add("WorkLoad", pWorkLoad);
		dictionary.Add("Mode", pMode);
		dictionary.Add("Version", pVersion);
		dictionary.Add("Source", pSource);
		dictionary.Add("CreatedDateTime", pCreatedDateTime);
		dictionary.Add("ChangedDateTime", pChangedDateTime);
		dictionary.Add("IsExempt", pIsExempt);
		dictionary.Add("Scope", pScope);
		dictionary.Add("AlternativeScope", pAlternativeScope);
		dictionary.Add("PolicyApplyStatus", pPolicyApplyStatus);
		dictionary.Add("BindingType", pBindingType);
		SPSimpleUsageEventLog.WriteLog("PolicyBindingDefinitionLog", dictionary);
	}
}
