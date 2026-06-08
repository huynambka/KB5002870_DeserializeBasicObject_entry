using System;
using System.Collections.Generic;
using Microsoft.SharePoint.AppManagement;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000929 RID: 2345
	internal sealed class LicenseStore
	{
		// Token: 0x06006188 RID: 24968 RVA: 0x002E0093 File Offset: 0x002DE293
		public LicenseStore(SPContentDatabase contentDatabase)
		{
			this.m_contentDatabase = contentDatabase;
		}

		// Token: 0x06006189 RID: 24969 RVA: 0x002E00A2 File Offset: 0x002DE2A2
		public LicenseStore(AppManagementServiceApplication appManagementServiceApplication)
		{
			this.m_appManagementServiceApplication = appManagementServiceApplication;
		}

		// Token: 0x17001B81 RID: 7041
		// (get) Token: 0x0600618A RID: 24970 RVA: 0x002E00B1 File Offset: 0x002DE2B1
		public string DisplayName
		{
			get
			{
				if (this.m_appManagementServiceApplication != null)
				{
					return this.m_appManagementServiceApplication.DisplayName;
				}
				return this.m_contentDatabase.DisplayName;
			}
		}

		// Token: 0x17001B82 RID: 7042
		// (get) Token: 0x0600618B RID: 24971 RVA: 0x002E00D8 File Offset: 0x002DE2D8
		public Guid Id
		{
			get
			{
				if (this.m_appManagementServiceApplication != null)
				{
					return this.m_appManagementServiceApplication.Id;
				}
				return this.m_contentDatabase.Id;
			}
		}

		// Token: 0x0600618C RID: 24972 RVA: 0x002E00FF File Offset: 0x002DE2FF
		public SPAppLicenseCollection AcquireEntitlementsForRenewal(Guid startingTenantId, Guid startingProductId, Guid startingLicenseId, Guid retrialMappingsTicket, out Guid mappingsTicket)
		{
			return AppManagementServiceApplication.AcquireEntitlementsForRenewal(startingLicenseId, startingProductId, startingTenantId, retrialMappingsTicket, out mappingsTicket, this.m_appManagementServiceApplication, this.m_contentDatabase);
		}

		// Token: 0x0600618D RID: 24973 RVA: 0x002E011C File Offset: 0x002DE31C
		public IEnumerable<KeyValuePair<SPAppLicenseKey, int>> BulkImportLicense(List<SPAppLicense> renewedEntitlements, List<SPAppLicenseKey> entitlementsToBeDeleted, List<SPAppLicenseKey> entitlementsToBePreserved, List<SPAppLicenseKey> entitlementsToBeRetried, Dictionary<Guid, Guid> deploymentIdTenantIdMap, Guid startingTenantId, Guid startingProductId, Guid endingTenantId, Guid endingProductId, Guid retrialMappingsTicket, out Guid mappingsTicket)
		{
			return AppManagementServiceApplication.BulkImportLicense(renewedEntitlements, entitlementsToBeDeleted, entitlementsToBePreserved, entitlementsToBeRetried, deploymentIdTenantIdMap, startingTenantId, startingProductId, endingTenantId, endingProductId, retrialMappingsTicket, out mappingsTicket, this.m_appManagementServiceApplication, this.m_contentDatabase);
		}

		// Token: 0x04003A3F RID: 14911
		private SPContentDatabase m_contentDatabase;

		// Token: 0x04003A40 RID: 14912
		private AppManagementServiceApplication m_appManagementServiceApplication;
	}
}
