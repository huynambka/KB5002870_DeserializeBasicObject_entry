using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000099 RID: 153
	internal class PolicyDefinitionLog : SPSimpleUsageEvent
	{
		// Token: 0x060004B2 RID: 1202 RVA: 0x0007F430 File Offset: 0x0007D630
		public PolicyDefinitionLog(Guid pFarmId, Guid pSiteSubscriptionId, Guid pPolicyDefinitionId, string pName, int pWorkLoad, int pMode, Guid pVersion, bool pEnabled, int pScenario, DateTime pCreatedDateTime, DateTime pChangedDateTime, string pComment, string pCreatedBy, string pLastModifiedBy, int pPriority, string pCanonicalId, Guid pDefaultPolicyRuleId, int pSource)
		{
			this.FarmId = pFarmId;
			this.SiteSubscriptionId = pSiteSubscriptionId;
			this.PolicyDefinitionId = pPolicyDefinitionId;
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
			this.CanonicalId = pCanonicalId;
			this.DefaultPolicyRuleId = pDefaultPolicyRuleId;
			this.Source = pSource;
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x0007F4D0 File Offset: 0x0007D6D0
		internal PolicyDefinitionLog()
		{
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060004B4 RID: 1204 RVA: 0x0007F4D8 File Offset: 0x0007D6D8
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "FarmId", this.FarmId },
					{ "SiteSubscriptionId", this.SiteSubscriptionId },
					{ "PolicyDefinitionId", this.PolicyDefinitionId },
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
					{ "CanonicalId", this.CanonicalId },
					{ "DefaultPolicyRuleId", this.DefaultPolicyRuleId },
					{ "Source", this.Source }
				};
			}
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x0007F65F File Offset: 0x0007D85F
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("PolicyDefinitionLog", this.PropertyDictionary);
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x0007F674 File Offset: 0x0007D874
		public static void WriteLog(Guid pFarmId, Guid pSiteSubscriptionId, Guid pPolicyDefinitionId, string pName, int pWorkLoad, int pMode, Guid pVersion, bool pEnabled, int pScenario, DateTime pCreatedDateTime, DateTime pChangedDateTime, string pComment, string pCreatedBy, string pLastModifiedBy, int pPriority, string pCanonicalId, Guid pDefaultPolicyRuleId, int pSource)
		{
			SPSimpleUsageEventLog.WriteLog("PolicyDefinitionLog", new Dictionary<string, object>
			{
				{ "FarmId", pFarmId },
				{ "SiteSubscriptionId", pSiteSubscriptionId },
				{ "PolicyDefinitionId", pPolicyDefinitionId },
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
				{ "CanonicalId", pCanonicalId },
				{ "DefaultPolicyRuleId", pDefaultPolicyRuleId },
				{ "Source", pSource }
			});
		}

		// Token: 0x040003FE RID: 1022
		internal Guid FarmId;

		// Token: 0x040003FF RID: 1023
		internal Guid SiteSubscriptionId;

		// Token: 0x04000400 RID: 1024
		internal Guid PolicyDefinitionId;

		// Token: 0x04000401 RID: 1025
		internal string Name;

		// Token: 0x04000402 RID: 1026
		internal int WorkLoad;

		// Token: 0x04000403 RID: 1027
		internal int Mode;

		// Token: 0x04000404 RID: 1028
		internal Guid Version;

		// Token: 0x04000405 RID: 1029
		internal bool Enabled;

		// Token: 0x04000406 RID: 1030
		internal int Scenario;

		// Token: 0x04000407 RID: 1031
		internal DateTime CreatedDateTime;

		// Token: 0x04000408 RID: 1032
		internal DateTime ChangedDateTime;

		// Token: 0x04000409 RID: 1033
		internal string Comment;

		// Token: 0x0400040A RID: 1034
		internal string CreatedBy;

		// Token: 0x0400040B RID: 1035
		internal string LastModifiedBy;

		// Token: 0x0400040C RID: 1036
		internal int Priority;

		// Token: 0x0400040D RID: 1037
		internal string CanonicalId;

		// Token: 0x0400040E RID: 1038
		internal Guid DefaultPolicyRuleId;

		// Token: 0x0400040F RID: 1039
		internal int Source;
	}
}
