using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.PrincipalMigration;

internal class SPSiteSecurityUpdateEmitter : IMigrationSPSiteProcessor
{
	private ISPUserEnumerator m_UserEnumerator;

	internal SPSiteSecurityUpdateEmitter(ISPUserEnumerator userEnumerator)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20760479u), ULSCat.msoulscat_WSS_Migrate, "userEnumerator", userEnumerator);
		m_UserEnumerator = userEnumerator;
	}

	public bool TryProcessSPSiteForMigration(SPContentDatabase database, SPSite site, out Exception migrationException)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20760480u), ULSCat.msoulscat_WSS_Migrate, "database", database);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20760481u), ULSCat.msoulscat_WSS_Migrate, "site", site);
		bool result = false;
		migrationException = null;
		try
		{
			bool flag = false;
			foreach (SPUser siteUser in m_UserEnumerator.GetSiteUsers(site))
			{
				if (siteUser == null)
				{
					ULS.SendTraceTag(20760482u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "SPSiteSecurityUpdateEmitter.TryProcessSPSiteForMigration user enumerator emitted a null site user. URL: '{0}', ID: '{1}'.", site.Url, site.ID.ToString());
					continue;
				}
				ULS.SendTraceTag(20760483u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "SPSiteSecurityUpdateEmitter.TryProcessSPSiteForMigration found a migratable user. URL: '{0}', ID: '{1}', Login: '{2}'.", site.Url, site.ID.ToString(), siteUser.LoginName);
				flag = true;
				if (TryEmitSiteSecurityPolicyChange(database, site, out migrationException))
				{
					ULS.SendTraceTag(20760512u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "SPSiteSecurityUpdateEmitter.TryProcessSPSiteForMigration emits site security change event. URL: '{0}', ID: '{1}', Login: '{2}'.", site.Url, site.ID.ToString(), siteUser.LoginName);
					result = true;
				}
				else
				{
					ULS.SendTraceTag(20760513u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "SPSiteSecurityUpdateEmitter.TryProcessSPSiteForMigration fails to emit site security change event. URL: '{0}', ID: '{1}', Login: '{2}'.", site.Url, site.ID.ToString(), siteUser.LoginName);
					result = false;
				}
				break;
			}
			if (!flag)
			{
				ULS.SendTraceTag(20760514u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "SPSiteSecurityUpdateEmitter.TryProcessSPSiteForMigration succeeds without emitting event because no migratable users were found in the site. URL: '{0}', ID: '{1}'.", site.Url, site.ID.ToString());
				result = true;
			}
		}
		catch (Exception ex)
		{
			result = false;
			migrationException = ex;
			ULS.SendTraceTag(20760515u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "SPSiteSecurityUpdateEmitter.TryProcessSPSiteForMigration fails. Exception: '{0}'.", ex);
		}
		return result;
	}

	private bool TryEmitSiteSecurityPolicyChange(SPContentDatabase database, SPSite site, out Exception migrationException)
	{
		bool result = false;
		migrationException = null;
		try
		{
			if (site.ID == Guid.Empty)
			{
				ULS.SendTraceTag(20760516u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "TryEmitSiteSecurityPolicyChange receives an SPSite with an empty GUID ID.");
			}
			else
			{
				ULS.SendTraceTag(20760517u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "Emitting security policy modify event for SPSite. URL: '{0}', ID: '{1}'.", site.Url, site.ID.ToString());
				database.LogChange(site.ID, SPChangeCollection.SPChangeTypeSQL.Modify, SPChangeCollection.SPChangeObjectType.SecurityPolicy);
				result = true;
			}
		}
		catch (Exception ex)
		{
			result = false;
			migrationException = ex;
			ULS.SendTraceTag(20760518u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "TryEmitSiteSecurityPolicyChange fails. Exception: '{0}'.", ex);
		}
		return result;
	}
}
