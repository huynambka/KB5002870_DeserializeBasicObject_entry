using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200009A RID: 154
	internal class PolicyRuleDefinitionLog : SPSimpleUsageEvent
	{
		// Token: 0x060004B7 RID: 1207 RVA: 0x0007F7BC File Offset: 0x0007D9BC
		public PolicyRuleDefinitionLog(Guid pFarmId, Guid pSiteSubscriptionId, Guid pPolicyDefinitionId, Guid pPolicyRuleDefinitionId, string pName, int pWorkLoad, int pMode, Guid pVersion, bool pEnabled, int pScenario, DateTime pCreatedDateTime, DateTime pChangedDateTime, string pComment, string pCreatedBy, string pLastModifiedBy, int pPriority, string pruleBlob, int pSource)
		{
			this.FarmId = pFarmId;
			this.SiteSubscriptionId = pSiteSubscriptionId;
			this.PolicyDefinitionId = pPolicyDefinitionId;
			this.PolicyRuleDefinitionId = pPolicyRuleDefinitionId;
			this.Name = pName;
			this.WorkLoad = pWorkLoad;
			this.Mode = pMode;
			this.Version = pVersion;
			this.Enabled = pEnabled;
			this.Scenario = pScenario;
			this.CreatedDateTime = pCreatedDateTime;
			this.ChangedDateTime = pChangedDateTime;
			this.Comment = pComment;
			this.CreatedBy = pCreatedBy;
			this.LastModifiedBy = pLastModifiedBy;
			this.Priority = pPriority;
			this.ruleBlob = pruleBlob;
			this.Source = pSource;
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x0007F85C File Offset: 0x0007DA5C
		internal PolicyRuleDefinitionLog()
		{
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060004B9 RID: 1209 RVA: 0x0007F864 File Offset: 0x0007DA64
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "FarmId", this.FarmId },
					{ "SiteSubscriptionId", this.SiteSubscriptionId },
					{ "PolicyDefinitionId", this.PolicyDefinitionId },
					{ "PolicyRuleDefinitionId", this.PolicyRuleDefinitionId },
					{ "Name", this.Name },
					{ "WorkLoad", this.WorkLoad },
					{ "Mode", this.Mode },
					{ "Version", this.Version },
					{ "Enabled", this.Enabled },
					{ "Scenario", this.Scenario },
					{ "CreatedDateTime", this.CreatedDateTime },
					{ "ChangedDateTime", this.ChangedDateTime },
					{ "Comment", this.Comment },
					{ "CreatedBy", this.CreatedBy },
					{ "LastModifiedBy", this.LastModifiedBy },
					{ "Priority", this.Priority },
					{ "ruleBlob", this.ruleBlob },
					{ "Source", this.Source }
				};
			}
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x0007F9EB File Offset: 0x0007DBEB
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("PolicyRuleDefinitionLog", this.PropertyDictionary);
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x0007FA00 File Offset: 0x0007DC00
		public static void WriteLog(Guid pFarmId, Guid pSiteSubscriptionId, Guid pPolicyDefinitionId, Guid pPolicyRuleDefinitionId, string pName, int pWorkLoad, int pMode, Guid pVersion, bool pEnabled, int pScenario, DateTime pCreatedDateTime, DateTime pChangedDateTime, string pComment, string pCreatedBy, string pLastModifiedBy, int pPriority, string pruleBlob, int pSource)
		{
			SPSimpleUsageEventLog.WriteLog("PolicyRuleDefinitionLog", new Dictionary<string, object>
			{
				{ "FarmId", pFarmId },
				{ "SiteSubscriptionId", pSiteSubscriptionId },
				{ "PolicyDefinitionId", pPolicyDefinitionId },
				{ "PolicyRuleDefinitionId", pPolicyRuleDefinitionId },
				{ "Name", pName },
				{ "WorkLoad", pWorkLoad },
				{ "Mode", pMode },
				{ "Version", pVersion },
				{ "Enabled", pEnabled },
				{ "Scenario", pScenario },
				{ "CreatedDateTime", pCreatedDateTime },
				{ "ChangedDateTime", pChangedDateTime },
				{ "Comment", pComment },
				{ "CreatedBy", pCreatedBy },
				{ "LastModifiedBy", pLastModifiedBy },
				{ "Priority", pPriority },
				{ "ruleBlob", pruleBlob },
				{ "Source", pSource }
			});
		}

		// Token: 0x04000410 RID: 1040
		internal Guid FarmId;

		// Token: 0x04000411 RID: 1041
		internal Guid SiteSubscriptionId;

		// Token: 0x04000412 RID: 1042
		internal Guid PolicyDefinitionId;

		// Token: 0x04000413 RID: 1043
		internal Guid PolicyRuleDefinitionId;

		// Token: 0x04000414 RID: 1044
		internal string Name;

		// Token: 0x04000415 RID: 1045
		internal int WorkLoad;

		// Token: 0x04000416 RID: 1046
		internal int Mode;

		// Token: 0x04000417 RID: 1047
		internal Guid Version;

		// Token: 0x04000418 RID: 1048
		internal bool Enabled;

		// Token: 0x04000419 RID: 1049
		internal int Scenario;

		// Token: 0x0400041A RID: 1050
		internal DateTime CreatedDateTime;

		// Token: 0x0400041B RID: 1051
		internal DateTime ChangedDateTime;

		// Token: 0x0400041C RID: 1052
		internal string Comment;

		// Token: 0x0400041D RID: 1053
		internal string CreatedBy;

		// Token: 0x0400041E RID: 1054
		internal string LastModifiedBy;

		// Token: 0x0400041F RID: 1055
		internal int Priority;

		// Token: 0x04000420 RID: 1056
		internal string ruleBlob;

		// Token: 0x04000421 RID: 1057
		internal int Source;
	}
}
