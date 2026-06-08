using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.PrincipalMigration
{
	// Token: 0x02001DDB RID: 7643
	internal class SPSiteSecurityUpdateEmitter : IMigrationSPSiteProcessor
	{
		// Token: 0x06012E0F RID: 77327 RVA: 0x00742A2D File Offset: 0x00740C2D
		internal SPSiteSecurityUpdateEmitter(ISPUserEnumerator userEnumerator)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20760479U), ULSCat.msoulscat_WSS_Migrate, "userEnumerator", userEnumerator);
			this.m_UserEnumerator = userEnumerator;
		}

		// Token: 0x06012E10 RID: 77328 RVA: 0x00742A58 File Offset: 0x00740C58
		public bool TryProcessSPSiteForMigration(SPContentDatabase database, SPSite site, out Exception migrationException)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20760480U), ULSCat.msoulscat_WSS_Migrate, "database", database);
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20760481U), ULSCat.msoulscat_WSS_Migrate, "site", site);
			bool flag = false;
			migrationException = null;
			try
			{
				bool flag2 = false;
				foreach (SPUser spuser in this.m_UserEnumerator.GetSiteUsers(site))
				{
					if (spuser == null)
					{
						ULS.SendTraceTag(20760482U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "SPSiteSecurityUpdateEmitter.TryProcessSPSiteForMigration user enumerator emitted a null site user. URL: '{0}', ID: '{1}'.", new object[]
						{
							site.Url,
							site.ID.ToString()
						});
					}
					else
					{
						ULS.SendTraceTag(20760483U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "SPSiteSecurityUpdateEmitter.TryProcessSPSiteForMigration found a migratable user. URL: '{0}', ID: '{1}', Login: '{2}'.", new object[]
						{
							site.Url,
							site.ID.ToString(),
							spuser.LoginName
						});
						flag2 = true;
						if (this.TryEmitSiteSecurityPolicyChange(database, site, out migrationException))
						{
							ULS.SendTraceTag(20760512U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "SPSiteSecurityUpdateEmitter.TryProcessSPSiteForMigration emits site security change event. URL: '{0}', ID: '{1}', Login: '{2}'.", new object[]
							{
								site.Url,
								site.ID.ToString(),
								spuser.LoginName
							});
							flag = true;
							break;
						}
						ULS.SendTraceTag(20760513U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "SPSiteSecurityUpdateEmitter.TryProcessSPSiteForMigration fails to emit site security change event. URL: '{0}', ID: '{1}', Login: '{2}'.", new object[]
						{
							site.Url,
							site.ID.ToString(),
							spuser.LoginName
						});
						flag = false;
						break;
					}
				}
				if (!flag2)
				{
					ULS.SendTraceTag(20760514U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "SPSiteSecurityUpdateEmitter.TryProcessSPSiteForMigration succeeds without emitting event because no migratable users were found in the site. URL: '{0}', ID: '{1}'.", new object[]
					{
						site.Url,
						site.ID.ToString()
					});
					flag = true;
				}
			}
			catch (Exception ex)
			{
				flag = false;
				migrationException = ex;
				ULS.SendTraceTag(20760515U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "SPSiteSecurityUpdateEmitter.TryProcessSPSiteForMigration fails. Exception: '{0}'.", new object[] { ex });
			}
			return flag;
		}

		// Token: 0x06012E11 RID: 77329 RVA: 0x00742CD0 File Offset: 0x00740ED0
		private bool TryEmitSiteSecurityPolicyChange(SPContentDatabase database, SPSite site, out Exception migrationException)
		{
			bool flag = false;
			migrationException = null;
			try
			{
				if (site.ID == Guid.Empty)
				{
					ULS.SendTraceTag(20760516U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "TryEmitSiteSecurityPolicyChange receives an SPSite with an empty GUID ID.");
				}
				else
				{
					ULS.SendTraceTag(20760517U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "Emitting security policy modify event for SPSite. URL: '{0}', ID: '{1}'.", new object[]
					{
						site.Url,
						site.ID.ToString()
					});
					database.LogChange(site.ID, SPChangeCollection.SPChangeTypeSQL.Modify, SPChangeCollection.SPChangeObjectType.SecurityPolicy, null);
					flag = true;
				}
			}
			catch (Exception ex)
			{
				flag = false;
				migrationException = ex;
				ULS.SendTraceTag(20760518U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "TryEmitSiteSecurityPolicyChange fails. Exception: '{0}'.", new object[] { ex });
			}
			return flag;
		}

		// Token: 0x0400C631 RID: 50737
		private ISPUserEnumerator m_UserEnumerator;
	}
}
