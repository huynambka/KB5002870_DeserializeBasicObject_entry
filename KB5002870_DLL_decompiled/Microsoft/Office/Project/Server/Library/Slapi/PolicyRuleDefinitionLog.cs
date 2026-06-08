using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class PolicyRuleDefinitionLog : SPSimpleUsageEvent
{
	internal Guid FarmId;

	internal Guid SiteSubscriptionId;

	internal Guid PolicyDefinitionId;

	internal Guid PolicyRuleDefinitionId;

	internal string Name;

	internal int WorkLoad;

	internal int Mode;

	internal Guid Version;

	internal bool Enabled;

	internal int Scenario;

	internal DateTime CreatedDateTime;

	internal DateTime ChangedDateTime;

	internal string Comment;

	internal string CreatedBy;

	internal string LastModifiedBy;

	internal int Priority;

	internal string ruleBlob;

	internal int Source;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("FarmId", FarmId);
			dictionary.Add("SiteSubscriptionId", SiteSubscriptionId);
			dictionary.Add("PolicyDefinitionId", PolicyDefinitionId);
			dictionary.Add("PolicyRuleDefinitionId", PolicyRuleDefinitionId);
			dictionary.Add("Name", Name);
			dictionary.Add("WorkLoad", WorkLoad);
			dictionary.Add("Mode", Mode);
			dictionary.Add("Version", Version);
			dictionary.Add("Enabled", Enabled);
			dictionary.Add("Scenario", Scenario);
			dictionary.Add("CreatedDateTime", CreatedDateTime);
			dictionary.Add("ChangedDateTime", ChangedDateTime);
			dictionary.Add("Comment", Comment);
			dictionary.Add("CreatedBy", CreatedBy);
			dictionary.Add("LastModifiedBy", LastModifiedBy);
			dictionary.Add("Priority", Priority);
			dictionary.Add("ruleBlob", ruleBlob);
			dictionary.Add("Source", Source);
			return dictionary;
		}
	}

	public PolicyRuleDefinitionLog(Guid pFarmId, Guid pSiteSubscriptionId, Guid pPolicyDefinitionId, Guid pPolicyRuleDefinitionId, string pName, int pWorkLoad, int pMode, Guid pVersion, bool pEnabled, int pScenario, DateTime pCreatedDateTime, DateTime pChangedDateTime, string pComment, string pCreatedBy, string pLastModifiedBy, int pPriority, string pruleBlob, int pSource)
	{
		FarmId = pFarmId;
		SiteSubscriptionId = pSiteSubscriptionId;
		PolicyDefinitionId = pPolicyDefinitionId;
		PolicyRuleDefinitionId = pPolicyRuleDefinitionId;
		Name = pName;
		WorkLoad = pWorkLoad;
		Mode = pMode;
		Version = pVersion;
		Enabled = pEnabled;
		Scenario = pScenario;
		CreatedDateTime = pCreatedDateTime;
		ChangedDateTime = pChangedDateTime;
		Comment = pComment;
		CreatedBy = pCreatedBy;
		LastModifiedBy = pLastModifiedBy;
		Priority = pPriority;
		ruleBlob = pruleBlob;
		Source = pSource;
	}

	internal PolicyRuleDefinitionLog()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("PolicyRuleDefinitionLog", PropertyDictionary);
	}

	public static void WriteLog(Guid pFarmId, Guid pSiteSubscriptionId, Guid pPolicyDefinitionId, Guid pPolicyRuleDefinitionId, string pName, int pWorkLoad, int pMode, Guid pVersion, bool pEnabled, int pScenario, DateTime pCreatedDateTime, DateTime pChangedDateTime, string pComment, string pCreatedBy, string pLastModifiedBy, int pPriority, string pruleBlob, int pSource)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("FarmId", pFarmId);
		dictionary.Add("SiteSubscriptionId", pSiteSubscriptionId);
		dictionary.Add("PolicyDefinitionId", pPolicyDefinitionId);
		dictionary.Add("PolicyRuleDefinitionId", pPolicyRuleDefinitionId);
		dictionary.Add("Name", pName);
		dictionary.Add("WorkLoad", pWorkLoad);
		dictionary.Add("Mode", pMode);
		dictionary.Add("Version", pVersion);
		dictionary.Add("Enabled", pEnabled);
		dictionary.Add("Scenario", pScenario);
		dictionary.Add("CreatedDateTime", pCreatedDateTime);
		dictionary.Add("ChangedDateTime", pChangedDateTime);
		dictionary.Add("Comment", pComment);
		dictionary.Add("CreatedBy", pCreatedBy);
		dictionary.Add("LastModifiedBy", pLastModifiedBy);
		dictionary.Add("Priority", pPriority);
		dictionary.Add("ruleBlob", pruleBlob);
		dictionary.Add("Source", pSource);
		SPSimpleUsageEventLog.WriteLog("PolicyRuleDefinitionLog", dictionary);
	}
}
