using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000992 RID: 2450
	[Guid("0744D79A-CB14-4ba4-8FDA-32161133D87D")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPQuota : SPAutoSerializingObject
	{
		// Token: 0x0600656A RID: 25962 RVA: 0x002FC964 File Offset: 0x002FAB64
		public SPQuota()
		{
		}

		// Token: 0x0600656B RID: 25963 RVA: 0x002FC96C File Offset: 0x002FAB6C
		internal SPQuota(SPSite site)
		{
			this.m_Site = site;
			int num = 0;
			site.Request.GetSiteQuota(site.DefaultPageUrl, out this.m_QuotaId, out this.m_StorageQuota, out this.m_StorageWarning, out num, out this.m_UserCodeMaximumLevel, out this.m_UserCodeWarningLevel);
			if (site.WebApplication.Farm.Services.GetValue<SPWebService>().CreateActiveDirectoryAccounts)
			{
				this.m_UserQuota = num;
			}
		}

		// Token: 0x17001CC1 RID: 7361
		// (get) Token: 0x0600656C RID: 25964 RVA: 0x002FC9DC File Offset: 0x002FABDC
		// (set) Token: 0x0600656D RID: 25965 RVA: 0x002FC9E4 File Offset: 0x002FABE4
		public ushort QuotaID
		{
			get
			{
				return this.m_QuotaId;
			}
			set
			{
				this.m_QuotaId = value;
				this.Update();
			}
		}

		// Token: 0x17001CC2 RID: 7362
		// (get) Token: 0x0600656E RID: 25966 RVA: 0x002FC9F3 File Offset: 0x002FABF3
		// (set) Token: 0x0600656F RID: 25967 RVA: 0x002FC9FB File Offset: 0x002FABFB
		public long StorageMaximumLevel
		{
			get
			{
				return this.m_StorageQuota;
			}
			set
			{
				if (value < this.m_StorageWarning)
				{
					throw new ArgumentOutOfRangeException(SPResource.GetString("StorageMaxLevelRange", new object[0]));
				}
				this.m_StorageQuota = value;
				this.Update();
			}
		}

		// Token: 0x17001CC3 RID: 7363
		// (get) Token: 0x06006570 RID: 25968 RVA: 0x002FCA29 File Offset: 0x002FAC29
		// (set) Token: 0x06006571 RID: 25969 RVA: 0x002FCA31 File Offset: 0x002FAC31
		public int InvitedUserMaximumLevel
		{
			get
			{
				return this.m_UserQuota;
			}
			set
			{
				this.m_UserQuota = value;
				this.Update();
			}
		}

		// Token: 0x17001CC4 RID: 7364
		// (get) Token: 0x06006572 RID: 25970 RVA: 0x002FCA40 File Offset: 0x002FAC40
		// (set) Token: 0x06006573 RID: 25971 RVA: 0x002FCA48 File Offset: 0x002FAC48
		public long StorageWarningLevel
		{
			get
			{
				return this.m_StorageWarning;
			}
			set
			{
				if (value < 0L || value > this.m_StorageQuota)
				{
					throw new ArgumentOutOfRangeException(SPResource.GetString("StorageWarnLevelRange", new object[0]));
				}
				this.m_StorageWarning = value;
				this.Update();
			}
		}

		// Token: 0x17001CC5 RID: 7365
		// (get) Token: 0x06006574 RID: 25972 RVA: 0x002FCA7B File Offset: 0x002FAC7B
		// (set) Token: 0x06006575 RID: 25973 RVA: 0x002FCA83 File Offset: 0x002FAC83
		public double UserCodeWarningLevel
		{
			get
			{
				return this.m_UserCodeWarningLevel;
			}
			set
			{
				if (value < 0.0 || value > this.m_UserCodeMaximumLevel)
				{
					throw new ArgumentOutOfRangeException(SPResource.GetString("ResourceUsageMaxLevelRange", new object[0]));
				}
				this.m_UserCodeWarningLevel = value;
				this.Update();
			}
		}

		// Token: 0x17001CC6 RID: 7366
		// (get) Token: 0x06006576 RID: 25974 RVA: 0x002FCABD File Offset: 0x002FACBD
		// (set) Token: 0x06006577 RID: 25975 RVA: 0x002FCAC5 File Offset: 0x002FACC5
		public double UserCodeMaximumLevel
		{
			get
			{
				return this.m_UserCodeMaximumLevel;
			}
			set
			{
				if (value < this.m_UserCodeWarningLevel)
				{
					throw new ArgumentOutOfRangeException(SPResource.GetString("ResourceUsageWarnLevelRange", new object[0]));
				}
				this.m_UserCodeMaximumLevel = value;
				this.Update();
			}
		}

		// Token: 0x06006578 RID: 25976 RVA: 0x002FCAF4 File Offset: 0x002FACF4
		internal void Update()
		{
			if (this.m_Site != null)
			{
				if (this.m_UserQuota != 0 && !this.m_Site.WebApplication.Farm.Services.GetValue<SPWebService>().CreateActiveDirectoryAccounts)
				{
					throw new ArgumentException(SPResource.GetString("UserQuotaUnsupported", new object[0]));
				}
				if (!SPFarm.LocalOrThrow.CurrentUserIsAdministrator() && this.m_Site.CurrentUserIsTenantAdmin())
				{
					this.m_Site.Request.SetSiteQuota(this.m_Site.DefaultPageUrl, this.QuotaID, this.StorageMaximumLevel, this.StorageWarningLevel, this.InvitedUserMaximumLevel, this.m_UserCodeMaximumLevel, this.m_UserCodeWarningLevel, true);
					return;
				}
				bool administratorOperationMode = this.m_Site.AdministratorOperationMode;
				this.m_Site.AdministratorOperationMode = true;
				try
				{
					this.m_Site.Request.SetSiteQuota(this.m_Site.DefaultPageUrl, this.QuotaID, this.StorageMaximumLevel, this.StorageWarningLevel, this.InvitedUserMaximumLevel, this.m_UserCodeMaximumLevel, this.m_UserCodeWarningLevel, false);
				}
				finally
				{
					this.m_Site.AdministratorOperationMode = administratorOperationMode;
				}
			}
		}

		// Token: 0x06006579 RID: 25977 RVA: 0x002FCC1C File Offset: 0x002FAE1C
		internal void InitializeFromClone(SPQuota master)
		{
			if (master == null)
			{
				this.m_QuotaId = 0;
				this.m_StorageQuota = 0L;
				this.m_UserQuota = 0;
				this.m_StorageWarning = 0L;
				this.m_UserCodeMaximumLevel = 300.0;
				this.m_UserCodeWarningLevel = 100.0;
				return;
			}
			this.m_UserQuota = master.InvitedUserMaximumLevel;
			this.m_StorageWarning = master.StorageWarningLevel;
			this.m_StorageQuota = master.StorageMaximumLevel;
			this.m_QuotaId = master.QuotaID;
			this.m_UserCodeMaximumLevel = master.UserCodeMaximumLevel;
			this.m_UserCodeWarningLevel = master.UserCodeWarningLevel;
		}

		// Token: 0x04003C7A RID: 15482
		protected const double c_DefaultUserCodeMaximumLevel = 300.0;

		// Token: 0x04003C7B RID: 15483
		protected const double c_DefaultUserCodeWarningLevel = 100.0;

		// Token: 0x04003C7C RID: 15484
		private SPSite m_Site;

		// Token: 0x04003C7D RID: 15485
		[Persisted]
		private ushort m_QuotaId;

		// Token: 0x04003C7E RID: 15486
		[Persisted]
		private long m_StorageQuota;

		// Token: 0x04003C7F RID: 15487
		[Persisted]
		private int m_UserQuota;

		// Token: 0x04003C80 RID: 15488
		[Persisted]
		private long m_StorageWarning;

		// Token: 0x04003C81 RID: 15489
		[Persisted]
		private double m_UserCodeMaximumLevel;

		// Token: 0x04003C82 RID: 15490
		[Persisted]
		private double m_UserCodeWarningLevel;
	}
}
