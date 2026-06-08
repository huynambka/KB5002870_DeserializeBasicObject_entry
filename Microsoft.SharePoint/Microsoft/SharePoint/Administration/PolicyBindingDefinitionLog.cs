using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200009B RID: 155
	internal class PolicyBindingDefinitionLog : SPSimpleUsageEvent
	{
		// Token: 0x060004BC RID: 1212 RVA: 0x0007FB48 File Offset: 0x0007DD48
		public PolicyBindingDefinitionLog(Guid pFarmId, Guid pSiteSubscriptionId, Guid pPolicyBindingDefinitionId, Guid pPolicyDefinitionId, Guid pPolicyRuleDefinitionId, Guid pPolicyAssociationId, string pName, int pWorkLoad, int pMode, Guid pVersion, int pSource, DateTime pCreatedDateTime, DateTime pChangedDateTime, bool pIsExempt, string pScope, string pAlternativeScope, int pPolicyApplyStatus, int pBindingType)
		{
			this.FarmId = pFarmId;
			this.SiteSubscriptionId = pSiteSubscriptionId;
			this.PolicyBindingDefinitionId = pPolicyBindingDefinitionId;
			this.PolicyDefinitionId = pPolicyDefinitionId;
			this.PolicyRuleDefinitionId = pPolicyRuleDefinitionId;
			this.PolicyAssociationId = pPolicyAssociationId;
			this.Name = pName;
			this.WorkLoad = pWorkLoad;
			this.Mode = pMode;
			this.Version = pVersion;
			this.Source = pSource;
			this.CreatedDateTime = pCreatedDateTime;
			this.ChangedDateTime = pChangedDateTime;
			this.IsExempt = pIsExempt;
			this.Scope = pScope;
			this.AlternativeScope = pAlternativeScope;
			this.PolicyApplyStatus = pPolicyApplyStatus;
			this.BindingType = pBindingType;
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x0007FBE8 File Offset: 0x0007DDE8
		internal PolicyBindingDefinitionLog()
		{
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060004BE RID: 1214 RVA: 0x0007FBF0 File Offset: 0x0007DDF0
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "FarmId", this.FarmId },
					{ "SiteSubscriptionId", this.SiteSubscriptionId },
					{ "PolicyBindingDefinitionId", this.PolicyBindingDefinitionId },
					{ "PolicyDefinitionId", this.PolicyDefinitionId },
					{ "PolicyRuleDefinitionId", this.PolicyRuleDefinitionId },
					{ "PolicyAssociationId", this.PolicyAssociationId },
					{ "Name", this.Name },
					{ "WorkLoad", this.WorkLoad },
					{ "Mode", this.Mode },
					{ "Version", this.Version },
					{ "Source", this.Source },
					{ "CreatedDateTime", this.CreatedDateTime },
					{ "ChangedDateTime", this.ChangedDateTime },
					{ "IsExempt", this.IsExempt },
					{ "Scope", this.Scope },
					{ "AlternativeScope", this.AlternativeScope },
					{ "PolicyApplyStatus", this.PolicyApplyStatus },
					{ "BindingType", this.BindingType }
				};
			}
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x0007FD81 File Offset: 0x0007DF81
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("PolicyBindingDefinitionLog", this.PropertyDictionary);
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x0007FD94 File Offset: 0x0007DF94
		public static void WriteLog(Guid pFarmId, Guid pSiteSubscriptionId, Guid pPolicyBindingDefinitionId, Guid pPolicyDefinitionId, Guid pPolicyRuleDefinitionId, Guid pPolicyAssociationId, string pName, int pWorkLoad, int pMode, Guid pVersion, int pSource, DateTime pCreatedDateTime, DateTime pChangedDateTime, bool pIsExempt, string pScope, string pAlternativeScope, int pPolicyApplyStatus, int pBindingType)
		{
			SPSimpleUsageEventLog.WriteLog("PolicyBindingDefinitionLog", new Dictionary<string, object>
			{
				{ "FarmId", pFarmId },
				{ "SiteSubscriptionId", pSiteSubscriptionId },
				{ "PolicyBindingDefinitionId", pPolicyBindingDefinitionId },
				{ "PolicyDefinitionId", pPolicyDefinitionId },
				{ "PolicyRuleDefinitionId", pPolicyRuleDefinitionId },
				{ "PolicyAssociationId", pPolicyAssociationId },
				{ "Name", pName },
				{ "WorkLoad", pWorkLoad },
				{ "Mode", pMode },
				{ "Version", pVersion },
				{ "Source", pSource },
				{ "CreatedDateTime", pCreatedDateTime },
				{ "ChangedDateTime", pChangedDateTime },
				{ "IsExempt", pIsExempt },
				{ "Scope", pScope },
				{ "AlternativeScope", pAlternativeScope },
				{ "PolicyApplyStatus", pPolicyApplyStatus },
				{ "BindingType", pBindingType }
			});
		}

		// Token: 0x04000422 RID: 1058
		internal Guid FarmId;

		// Token: 0x04000423 RID: 1059
		internal Guid SiteSubscriptionId;

		// Token: 0x04000424 RID: 1060
		internal Guid PolicyBindingDefinitionId;

		// Token: 0x04000425 RID: 1061
		internal Guid PolicyDefinitionId;

		// Token: 0x04000426 RID: 1062
		internal Guid PolicyRuleDefinitionId;

		// Token: 0x04000427 RID: 1063
		internal Guid PolicyAssociationId;

		// Token: 0x04000428 RID: 1064
		internal string Name;

		// Token: 0x04000429 RID: 1065
		internal int WorkLoad;

		// Token: 0x0400042A RID: 1066
		internal int Mode;

		// Token: 0x0400042B RID: 1067
		internal Guid Version;

		// Token: 0x0400042C RID: 1068
		internal int Source;

		// Token: 0x0400042D RID: 1069
		internal DateTime CreatedDateTime;

		// Token: 0x0400042E RID: 1070
		internal DateTime ChangedDateTime;

		// Token: 0x0400042F RID: 1071
		internal bool IsExempt;

		// Token: 0x04000430 RID: 1072
		internal string Scope;

		// Token: 0x04000431 RID: 1073
		internal string AlternativeScope;

		// Token: 0x04000432 RID: 1074
		internal int PolicyApplyStatus;

		// Token: 0x04000433 RID: 1075
		internal int BindingType;
	}
}
