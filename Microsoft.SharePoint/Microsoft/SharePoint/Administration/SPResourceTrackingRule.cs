using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A10 RID: 2576
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPResourceTrackingRule
	{
		// Token: 0x06006C0B RID: 27659 RVA: 0x0032E114 File Offset: 0x0032C314
		internal SPResourceTrackingRule(SPResourceTrackingRuleKey ruleKey, SPResourceTrackingRuleValue ruleValue, SPResourceTrackingSettings scopeSettings)
		{
			this.m_ruleKey = ruleKey;
			this.m_ruleValue = ruleValue;
			this.m_scopeSettings = scopeSettings;
		}

		// Token: 0x17001E9F RID: 7839
		// (get) Token: 0x06006C0C RID: 27660 RVA: 0x0032E131 File Offset: 0x0032C331
		public SPResourceKind Kind
		{
			get
			{
				return this.m_ruleKey.Kind;
			}
		}

		// Token: 0x17001EA0 RID: 7840
		// (get) Token: 0x06006C0D RID: 27661 RVA: 0x0032E13E File Offset: 0x0032C33E
		public string AppliesTo
		{
			get
			{
				return this.m_ruleKey.AppliesTo;
			}
		}

		// Token: 0x17001EA1 RID: 7841
		// (get) Token: 0x06006C0E RID: 27662 RVA: 0x0032E14B File Offset: 0x0032C34B
		public int ThrottlingLimit
		{
			get
			{
				return this.m_ruleValue.ThrottlingLimit;
			}
		}

		// Token: 0x17001EA2 RID: 7842
		// (get) Token: 0x06006C0F RID: 27663 RVA: 0x0032E158 File Offset: 0x0032C358
		public Dictionary<string, SPResourceThrottlingThresholds> CustomThrottlingLimits
		{
			get
			{
				return this.m_ruleValue.CustomThrottlingLimits;
			}
		}

		// Token: 0x17001EA3 RID: 7843
		// (get) Token: 0x06006C10 RID: 27664 RVA: 0x0032E165 File Offset: 0x0032C365
		public int LoggingLimit
		{
			get
			{
				return this.m_ruleValue.LoggingLimit;
			}
		}

		// Token: 0x06006C11 RID: 27665 RVA: 0x0032E172 File Offset: 0x0032C372
		public void Remove()
		{
			this.m_scopeSettings.Rules.Remove(this.m_ruleKey);
		}

		// Token: 0x04003F8B RID: 16267
		private SPResourceTrackingRuleKey m_ruleKey;

		// Token: 0x04003F8C RID: 16268
		private SPResourceTrackingRuleValue m_ruleValue;

		// Token: 0x04003F8D RID: 16269
		private SPResourceTrackingSettings m_scopeSettings;
	}
}
