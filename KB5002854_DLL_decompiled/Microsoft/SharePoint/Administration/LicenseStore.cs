using System;
using System.Collections.Generic;
using Microsoft.SharePoint.AppManagement;

namespace Microsoft.SharePoint.Administration;

internal sealed class LicenseStore
{
	private SPContentDatabase m_contentDatabase;

	private AppManagementServiceApplication m_appManagementServiceApplication;

	public string DisplayName
	{
		get
		{
			if (m_appManagementServiceApplication != null)
			{
				return m_appManagementServiceApplication.DisplayName;
			}
			return m_contentDatabase.DisplayName;
		}
	}

	public Guid Id
	{
		get
		{
			if (m_appManagementServiceApplication != null)
			{
				return m_appManagementServiceApplication.Id;
			}
			return m_contentDatabase.Id;
		}
	}

	public LicenseStore(SPContentDatabase contentDatabase)
	{
		m_contentDatabase = contentDatabase;
	}

	public LicenseStore(AppManagementServiceApplication appManagementServiceApplication)
	{
		m_appManagementServiceApplication = appManagementServiceApplication;
	}

	public SPAppLicenseCollection AcquireEntitlementsForRenewal(Guid startingTenantId, Guid startingProductId, Guid startingLicenseId, Guid retrialMappingsTicket, out Guid mappingsTicket)
	{
		return AppManagementServiceApplication.AcquireEntitlementsForRenewal(startingLicenseId, startingProductId, startingTenantId, retrialMappingsTicket, out mappingsTicket, m_appManagementServiceApplication, m_contentDatabase);
	}

	public IEnumerable<KeyValuePair<SPAppLicenseKey, int>> BulkImportLicense(List<SPAppLicense> renewedEntitlements, List<SPAppLicenseKey> entitlementsToBeDeleted, List<SPAppLicenseKey> entitlementsToBePreserved, List<SPAppLicenseKey> entitlementsToBeRetried, Dictionary<Guid, Guid> deploymentIdTenantIdMap, Guid startingTenantId, Guid startingProductId, Guid endingTenantId, Guid endingProductId, Guid retrialMappingsTicket, out Guid mappingsTicket)
	{
		return AppManagementServiceApplication.BulkImportLicense(renewedEntitlements, entitlementsToBeDeleted, entitlementsToBePreserved, entitlementsToBeRetried, deploymentIdTenantIdMap, startingTenantId, startingProductId, endingTenantId, endingProductId, retrialMappingsTicket, out mappingsTicket, m_appManagementServiceApplication, m_contentDatabase);
	}
}
