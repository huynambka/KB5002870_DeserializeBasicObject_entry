using System;
using System.Collections.Generic;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A16 RID: 2582
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPResourceTrackingSettings : SPAutoSerializingObject
	{
		// Token: 0x06006C2E RID: 27694 RVA: 0x0032E550 File Offset: 0x0032C750
		public SPResourceTrackingSettings()
		{
		}

		// Token: 0x06006C2F RID: 27695 RVA: 0x0032E558 File Offset: 0x0032C758
		internal SPResourceTrackingSettings(SPFarm farm)
			: this()
		{
			this.m_rules = new SPResourceTrackingRuleDictionary();
			this.m_farm = farm;
		}

		// Token: 0x06006C30 RID: 27696 RVA: 0x0032E574 File Offset: 0x0032C774
		internal void Init(TimeSpan windowSize, int windowCount, IDictionary<SPResourceKind, SPResourceTrackingRuleValue> rules)
		{
			this.m_windowSize = windowSize;
			this.m_windowCount = windowCount;
			this.m_rules = new SPResourceTrackingRuleDictionary();
			if (rules != null)
			{
				foreach (KeyValuePair<SPResourceKind, SPResourceTrackingRuleValue> keyValuePair in rules)
				{
					this.m_rules.Add(new SPResourceTrackingRuleKey(keyValuePair.Key, null), keyValuePair.Value);
				}
			}
		}

		// Token: 0x06006C31 RID: 27697 RVA: 0x0032E5F0 File Offset: 0x0032C7F0
		protected override void OnDeserialization()
		{
			this.m_farm = this.m_ContainingObject.Farm;
			base.OnDeserialization();
			this.InvalidateCache();
		}

		// Token: 0x17001EAB RID: 7851
		// (get) Token: 0x06006C32 RID: 27698 RVA: 0x0032E610 File Offset: 0x0032C810
		public SPResourceTrackingRuleCollection Rules
		{
			get
			{
				bool flag = this.m_farm.CurrentUserIsAdministrator();
				return new SPResourceTrackingRuleCollection(this.m_rules, this, flag);
			}
		}

		// Token: 0x17001EAC RID: 7852
		// (get) Token: 0x06006C33 RID: 27699 RVA: 0x0032E636 File Offset: 0x0032C836
		// (set) Token: 0x06006C34 RID: 27700 RVA: 0x0032E63E File Offset: 0x0032C83E
		public TimeSpan WindowSize
		{
			get
			{
				return this.m_windowSize;
			}
			set
			{
				this.AssertCurrentUserIsAdministrator();
				this.m_windowSize = value;
				this.InvalidateCache();
			}
		}

		// Token: 0x17001EAD RID: 7853
		// (get) Token: 0x06006C35 RID: 27701 RVA: 0x0032E653 File Offset: 0x0032C853
		// (set) Token: 0x06006C36 RID: 27702 RVA: 0x0032E65B File Offset: 0x0032C85B
		public int WindowCount
		{
			get
			{
				return this.m_windowCount;
			}
			set
			{
				this.AssertCurrentUserIsAdministrator();
				this.m_windowCount = value;
				this.InvalidateCache();
			}
		}

		// Token: 0x17001EAE RID: 7854
		// (get) Token: 0x06006C37 RID: 27703 RVA: 0x0032E670 File Offset: 0x0032C870
		// (set) Token: 0x06006C38 RID: 27704 RVA: 0x0032E678 File Offset: 0x0032C878
		internal bool UseFarmWideTally
		{
			get
			{
				return this.m_useFarmWideTally;
			}
			set
			{
				this.AssertCurrentUserIsAdministrator();
				this.m_useFarmWideTally = value;
				this.InvalidateCache();
			}
		}

		// Token: 0x06006C39 RID: 27705 RVA: 0x0032E68D File Offset: 0x0032C88D
		private void AssertCurrentUserIsAdministrator()
		{
			if (!this.m_farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
		}

		// Token: 0x06006C3A RID: 27706 RVA: 0x0032E6B2 File Offset: 0x0032C8B2
		protected internal virtual void InvalidateCache()
		{
		}

		// Token: 0x04003F97 RID: 16279
		[Persisted]
		private SPResourceTrackingRuleDictionary m_rules;

		// Token: 0x04003F98 RID: 16280
		[Persisted]
		private TimeSpan m_windowSize;

		// Token: 0x04003F99 RID: 16281
		[Persisted]
		private int m_windowCount;

		// Token: 0x04003F9A RID: 16282
		[Persisted]
		private bool m_useFarmWideTally;

		// Token: 0x04003F9B RID: 16283
		private SPFarm m_farm;
	}
}
