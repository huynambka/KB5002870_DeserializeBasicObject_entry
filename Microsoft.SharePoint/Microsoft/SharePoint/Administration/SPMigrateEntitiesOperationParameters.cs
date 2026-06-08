using System;
using System.Collections.Generic;
using System.Security.Principal;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02001DCF RID: 7631
	public class SPMigrateEntitiesOperationParameters
	{
		// Token: 0x06012DBB RID: 77243 RVA: 0x00740594 File Offset: 0x0073E794
		public SPMigrateEntitiesOperationParameters()
		{
			this.m_DatabasesSubset = new HashSet<SPContentDatabase>();
			this.m_MigrateDatabaseSubset = false;
			this.m_MigrateSites = true;
			this.m_MigrateSecurityPolicies = true;
		}

		// Token: 0x06012DBC RID: 77244 RVA: 0x007405C8 File Offset: 0x0073E7C8
		public SPMigrateEntitiesOperationParameters(SPWebApplication.SPMigrateUserParameters parameters)
		{
			if (parameters == null)
			{
				ULS.SendTraceTag(20283720U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The parameters is null.");
				throw new ArgumentNullException("parameters");
			}
			this.m_DatabasesSubset = new HashSet<SPContentDatabase>();
			this.m_MigrateSecurityPolicies = true;
			if (parameters.OnlyMigratePolicyUsers)
			{
				this.m_MigrateSites = false;
			}
			else
			{
				this.m_MigrateSites = true;
			}
			if (parameters.HasDatabaseToMigrate)
			{
				this.m_MigrateDatabaseSubset = true;
				this.m_DatabasesSubset = new HashSet<SPContentDatabase>(parameters.DatabasesToMigrate);
				return;
			}
			this.m_MigrateDatabaseSubset = false;
		}

		// Token: 0x06012DBD RID: 77245 RVA: 0x00740660 File Offset: 0x0073E860
		public void AddDatabaseToMigrate(SPContentDatabase database)
		{
			if (null == database)
			{
				ULS.SendTraceTag(20283721U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The database is null.");
				throw new ArgumentNullException("database");
			}
			if (!this.m_MigrateSites)
			{
				throw new NotSupportedException();
			}
			this.m_MigrateDatabaseSubset = true;
			this.m_DatabasesSubset.Add(database);
		}

		// Token: 0x17005B07 RID: 23303
		// (get) Token: 0x06012DBE RID: 77246 RVA: 0x007406B9 File Offset: 0x0073E8B9
		internal int DatabaseCount
		{
			get
			{
				return this.m_DatabasesSubset.Count;
			}
		}

		// Token: 0x17005B08 RID: 23304
		// (get) Token: 0x06012DBF RID: 77247 RVA: 0x007406C6 File Offset: 0x0073E8C6
		public IEnumerable<SPContentDatabase> DatabasesSubsetToMigrate
		{
			get
			{
				return this.m_DatabasesSubset;
			}
		}

		// Token: 0x17005B09 RID: 23305
		// (get) Token: 0x06012DC0 RID: 77248 RVA: 0x007406CE File Offset: 0x0073E8CE
		internal bool MigrateAllDatabases
		{
			get
			{
				return !this.m_MigrateDatabaseSubset;
			}
		}

		// Token: 0x17005B0A RID: 23306
		// (get) Token: 0x06012DC1 RID: 77249 RVA: 0x007406D9 File Offset: 0x0073E8D9
		// (set) Token: 0x06012DC2 RID: 77250 RVA: 0x007406E1 File Offset: 0x0073E8E1
		public bool MigrateSites
		{
			get
			{
				return this.m_MigrateSites;
			}
			set
			{
				this.m_MigrateSites = value;
			}
		}

		// Token: 0x17005B0B RID: 23307
		// (get) Token: 0x06012DC3 RID: 77251 RVA: 0x007406EA File Offset: 0x0073E8EA
		// (set) Token: 0x06012DC4 RID: 77252 RVA: 0x007406F2 File Offset: 0x0073E8F2
		public bool MigrateSecurityPolicies
		{
			get
			{
				return this.m_MigrateSecurityPolicies;
			}
			set
			{
				this.m_MigrateSecurityPolicies = value;
			}
		}

		// Token: 0x17005B0C RID: 23308
		// (get) Token: 0x06012DC5 RID: 77253 RVA: 0x007406FB File Offset: 0x0073E8FB
		// (set) Token: 0x06012DC6 RID: 77254 RVA: 0x00740703 File Offset: 0x0073E903
		public NTAccount Account
		{
			get
			{
				return this.m_Account;
			}
			set
			{
				this.m_Account = value;
			}
		}

		// Token: 0x17005B0D RID: 23309
		// (get) Token: 0x06012DC7 RID: 77255 RVA: 0x0074070C File Offset: 0x0073E90C
		// (set) Token: 0x06012DC8 RID: 77256 RVA: 0x00740714 File Offset: 0x0073E914
		public bool RemoveAccountPermissionsAfter
		{
			get
			{
				return this.m_RemoveAccountPermissionsAfter;
			}
			set
			{
				this.m_RemoveAccountPermissionsAfter = value;
			}
		}

		// Token: 0x17005B0E RID: 23310
		// (get) Token: 0x06012DC9 RID: 77257 RVA: 0x0074071D File Offset: 0x0073E91D
		// (set) Token: 0x06012DCA RID: 77258 RVA: 0x00740725 File Offset: 0x0073E925
		public string LoggingDirectory
		{
			get
			{
				return this.m_LoggingDirectory;
			}
			set
			{
				this.m_LoggingDirectory = value;
			}
		}

		// Token: 0x06012DCB RID: 77259 RVA: 0x00740730 File Offset: 0x0073E930
		internal bool TryGetSingleTenantSiteSubscriptionId(out Guid siteSubscriptionId)
		{
			bool flag = false;
			siteSubscriptionId = default(Guid);
			if (this.m_SingleTenantSiteSubscriptionId != null)
			{
				if (this.m_SingleTenantSiteSubscriptionId.Value == Guid.Empty)
				{
					ULS.SendTraceTag(22410581U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The parameters object has an empty GUID for the single site subscription ID. TryGetSingleTenantSiteSubscriptionId returns false.");
				}
				else
				{
					flag = true;
					siteSubscriptionId = this.m_SingleTenantSiteSubscriptionId.Value;
				}
			}
			return flag;
		}

		// Token: 0x0400C601 RID: 50689
		private HashSet<SPContentDatabase> m_DatabasesSubset;

		// Token: 0x0400C602 RID: 50690
		private bool m_MigrateDatabaseSubset;

		// Token: 0x0400C603 RID: 50691
		private bool m_MigrateSites;

		// Token: 0x0400C604 RID: 50692
		private bool m_MigrateSecurityPolicies;

		// Token: 0x0400C605 RID: 50693
		private NTAccount m_Account;

		// Token: 0x0400C606 RID: 50694
		private bool m_RemoveAccountPermissionsAfter;

		// Token: 0x0400C607 RID: 50695
		private string m_LoggingDirectory;

		// Token: 0x0400C608 RID: 50696
		private Guid? m_SingleTenantSiteSubscriptionId = null;
	}
}
