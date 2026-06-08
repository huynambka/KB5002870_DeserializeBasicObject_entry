using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Administration.PrincipalMigration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02001DC9 RID: 7625
	internal class SPPrincipalMigrator : IDisposable, ISPAclMigrator
	{
		// Token: 0x06012D54 RID: 77140 RVA: 0x00739628 File Offset: 0x00737828
		internal static bool AuthZenMigrationClaimsTitleUpdateKillSwitchEnabled()
		{
			bool flag = false;
			try
			{
				flag = SPKillSwitch.IsActivated(SPPrincipalMigrator.s_AuthZenMigrationClaimsTitleUpdate, "11/1/2016", "SPIN_Auth_Migration");
				if (flag)
				{
					ULS.SendTraceTag(20527173U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "s_AuthZenMigrationClaimsTitleUpdate kill switch is enabled. 'Everyone Except External' claim title update is disabled.");
				}
			}
			catch (Exception ex)
			{
				flag = false;
				ULS.SendTraceTag(20527174U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "AuthZenMigrationClaimsTitleUpdateKillSwitchEnabled failed. Exception: '{0}'.", new object[] { ex });
			}
			return flag;
		}

		// Token: 0x06012D55 RID: 77141 RVA: 0x007396A0 File Offset: 0x007378A0
		internal static bool AuthZenMigrationMappingForEmailKillSwitchEnabled()
		{
			bool flag = false;
			try
			{
				flag = SPKillSwitch.IsActivated(SPPrincipalMigrator.s_AuthZenMigrationMappingForEmailKillSwitchId, "03/06/2017", "SPIN_Auth_OnlineToOnlineMigration");
				if (flag)
				{
					ULS.SendTraceTag(22131089U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "s_AuthZenMigrationMappingForEmailKillSwitchId kill switch is enabled. Identity mapping upgrade is disabled.");
				}
			}
			catch (Exception ex)
			{
				flag = false;
				ULS.SendTraceTag(22131090U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "AuthZenMigrationMappingForEmailKillSwitchEnabled failed. Exception: '{0}'.", new object[] { ex });
			}
			return flag;
		}

		// Token: 0x17005AF8 RID: 23288
		// (get) Token: 0x06012D56 RID: 77142 RVA: 0x00739718 File Offset: 0x00737918
		private SPContentDatabase ContentDatabase
		{
			get
			{
				return this.m_ContentDatabase;
			}
		}

		// Token: 0x17005AF9 RID: 23289
		// (get) Token: 0x06012D57 RID: 77143 RVA: 0x00739720 File Offset: 0x00737920
		private SPSite Site
		{
			get
			{
				return this.m_Site;
			}
		}

		// Token: 0x17005AFA RID: 23290
		// (get) Token: 0x06012D58 RID: 77144 RVA: 0x00739728 File Offset: 0x00737928
		// (set) Token: 0x06012D59 RID: 77145 RVA: 0x00739730 File Offset: 0x00737930
		private SqlCommand SqlBatchCommand
		{
			get
			{
				return this.m_SqlBatchCommand;
			}
			set
			{
				this.m_SqlBatchCommand = value;
			}
		}

		// Token: 0x17005AFB RID: 23291
		// (get) Token: 0x06012D5A RID: 77146 RVA: 0x00739739 File Offset: 0x00737939
		protected SPPrincipalMigrationEventCounter EventCounter
		{
			get
			{
				return this.m_EventCounter;
			}
		}

		// Token: 0x17005AFC RID: 23292
		// (get) Token: 0x06012D5B RID: 77147 RVA: 0x00739741 File Offset: 0x00737941
		internal ICollection<Guid> InaccessibleTenants
		{
			get
			{
				return this.m_InaccessibleTenants;
			}
		}

		// Token: 0x17005AFD RID: 23293
		// (get) Token: 0x06012D5C RID: 77148 RVA: 0x00739749 File Offset: 0x00737949
		protected IMigrateEntityForWebApplicationCallback MigrateEntityCallback
		{
			get
			{
				return this.m_MigrateEntityCallback;
			}
		}

		// Token: 0x17005AFE RID: 23294
		// (get) Token: 0x06012D5D RID: 77149 RVA: 0x00739751 File Offset: 0x00737951
		protected SPWebApplication.IMigrateUserCallback MigrateUserCallback
		{
			get
			{
				return this.m_MigrateUserCallback;
			}
		}

		// Token: 0x17005AFF RID: 23295
		// (get) Token: 0x06012D5E RID: 77150 RVA: 0x0073975C File Offset: 0x0073795C
		protected Dictionary<string, SPMigrationRecord> MigrationCache
		{
			get
			{
				SPClaimsMigration spclaimsMigration = this.MigrateEntityCallback as SPClaimsMigration;
				Dictionary<string, SPMigrationRecord> dictionary;
				if (spclaimsMigration != null)
				{
					dictionary = spclaimsMigration.KeyMigrationCache;
				}
				else
				{
					dictionary = this.m_MigrationCache;
				}
				return dictionary;
			}
		}

		// Token: 0x17005B00 RID: 23296
		// (get) Token: 0x06012D5F RID: 77151 RVA: 0x0073978B File Offset: 0x0073798B
		public IList<SPWebApplicationMigrationFailure> MigrationFailures
		{
			get
			{
				return this.m_MigrationFailures;
			}
		}

		// Token: 0x17005B01 RID: 23297
		// (get) Token: 0x06012D60 RID: 77152 RVA: 0x00739793 File Offset: 0x00737993
		protected SPMigrateEntitiesOperationParameters MigrationInputParameters
		{
			get
			{
				return this.m_MigrationInputParameters;
			}
		}

		// Token: 0x17005B02 RID: 23298
		// (get) Token: 0x06012D61 RID: 77153 RVA: 0x0073979B File Offset: 0x0073799B
		protected SPWebApplication WebApplication
		{
			get
			{
				return this.m_WebApplication;
			}
		}

		// Token: 0x06012D62 RID: 77154 RVA: 0x007397A4 File Offset: 0x007379A4
		private SPPrincipalMigrator(SPWebApplication application, SPMigrateEntitiesOperationParameters parameters)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20308746U), ULSCat.msoulscat_WSS_Migrate, "application", application);
			this.m_WebApplication = application;
			this.m_Site = null;
			this.m_UserInfoList = null;
			this.m_UserInfoListLoginColumnName = null;
			this.m_UserInfoListTitleColumnName = null;
			this.m_UserInfoListDeleteColumnName = null;
			this.m_UserInfoListEmailColumnName = null;
			this.m_SqlBatchCommand = null;
			this.m_EventCounter = new SPPrincipalMigrationEventCounter();
			this.m_MigrationCache = new Dictionary<string, SPMigrationRecord>();
			if (parameters != null)
			{
				this.m_MigrationInputParameters = parameters;
			}
		}

		// Token: 0x06012D63 RID: 77155 RVA: 0x00739860 File Offset: 0x00737A60
		public SPPrincipalMigrator(SPWebApplication application, SPMigrateEntitiesOperationParameters parameters, SPWebApplication.IMigrateUserCallback callback)
			: this(application, parameters)
		{
			this.m_MigrateEntityCallback = null;
			this.m_MigrateUserCallback = callback;
		}

		// Token: 0x06012D64 RID: 77156 RVA: 0x00739878 File Offset: 0x00737A78
		public SPPrincipalMigrator(SPWebApplication application, SPMigrateEntitiesOperationParameters parameters, IMigrateEntityForWebApplicationCallback callback, ISPSiteEnumerator siteEnumerator)
			: this(application, parameters)
		{
			this.m_MigrateEntityCallback = callback;
			this.m_MigrateUserCallback = null;
			this.m_SiteEnumerator = siteEnumerator;
		}

		// Token: 0x06012D65 RID: 77157 RVA: 0x00739898 File Offset: 0x00737A98
		public SPPrincipalMigrator(SPWebApplication application, SPMigrateEntitiesOperationParameters parameters, IMigrateEntityForWebApplicationCallback callback)
			: this(application, parameters)
		{
			this.m_MigrateEntityCallback = callback;
			this.m_MigrateUserCallback = null;
		}

		// Token: 0x06012D66 RID: 77158 RVA: 0x007398B0 File Offset: 0x00737AB0
		internal SPPrincipalMigrator(SPWebApplication application, SPMigrateEntitiesOperationParameters parameters, IMigrateEntityForWebApplicationCallback callback, ISPSiteSubscriptionEnumerator siteSubscriptionEnumerator, ICollection<IMigratableSPAclStore> aclStores)
			: this(application, parameters, callback)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20985221U), ULSCat.msoulscat_WSS_Migrate, "siteSubscriptionEnumerator", siteSubscriptionEnumerator);
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20985222U), ULSCat.msoulscat_WSS_Migrate, "aclStores", aclStores);
			this.m_SiteSubscriptionEnumerator = siteSubscriptionEnumerator;
			this.m_AclStores = aclStores;
		}

		// Token: 0x06012D67 RID: 77159 RVA: 0x0073990C File Offset: 0x00737B0C
		internal SPPrincipalMigrator(SPWebApplication application, SPMigrateEntitiesOperationParameters parameters, ISPContentDatabaseEnumerator databaseEnumerator, ISPSiteEnumerator siteEnumerator, ISPSiteSubscriptionEnumerator siteSubscriptionEnumerator, IMigrationSPSiteProcessor siteProcessor, ICollection<IMigratableSPAclStore> aclStores)
			: this(application, parameters)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20760385U), ULSCat.msoulscat_WSS_Migrate, "databaseEnumerator", databaseEnumerator);
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20760386U), ULSCat.msoulscat_WSS_Migrate, "siteEnumerator", siteEnumerator);
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20985223U), ULSCat.msoulscat_WSS_Migrate, "siteSubscriptionEnumerator", siteSubscriptionEnumerator);
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20760387U), ULSCat.msoulscat_WSS_Migrate, "siteProcessor", siteProcessor);
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20985224U), ULSCat.msoulscat_WSS_Migrate, "aclStores", aclStores);
			this.m_DatabaseEnumerator = databaseEnumerator;
			this.m_SiteEnumerator = siteEnumerator;
			this.m_SiteSubscriptionEnumerator = siteSubscriptionEnumerator;
			this.m_SiteProcessor = siteProcessor;
			this.m_AclStores = aclStores;
		}

		// Token: 0x06012D68 RID: 77160 RVA: 0x007399D0 File Offset: 0x00737BD0
		internal SPPrincipalMigrator(SPWebApplication application, SPMigrateEntitiesOperationParameters parameters, IMigrateEntityForWebApplicationCallback callback, ISPContentDatabaseEnumerator databaseEnumerator, ISPSiteEnumerator siteEnumerator, ISPSiteSubscriptionEnumerator siteSubscriptionEnumerator, ISPUserEnumerator userEnumerator, ICollection<IMigratableSPAclStore> aclStores)
			: this(application, parameters, callback)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20829010U), ULSCat.msoulscat_WSS_Migrate, "databaseEnumerator", databaseEnumerator);
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20829011U), ULSCat.msoulscat_WSS_Migrate, "siteEnumerator", siteEnumerator);
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20985225U), ULSCat.msoulscat_WSS_Migrate, "siteSubscriptionEnumerator", siteSubscriptionEnumerator);
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20829012U), ULSCat.msoulscat_WSS_Migrate, "userEnumerator", userEnumerator);
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20985226U), ULSCat.msoulscat_WSS_Migrate, "aclStores", aclStores);
			this.m_DatabaseEnumerator = databaseEnumerator;
			this.m_SiteEnumerator = siteEnumerator;
			this.m_SiteSubscriptionEnumerator = siteSubscriptionEnumerator;
			this.m_UserEnumerator = userEnumerator;
			this.m_AclStores = aclStores;
		}

		// Token: 0x06012D69 RID: 77161 RVA: 0x00739A95 File Offset: 0x00737C95
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual void Dispose()
		{
			if (this.SqlBatchCommand != null)
			{
				ULS.SendTraceTag(20308747U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Had to dispose of a SQL statement. This shouldn't happen and means there are probably unmigrated accounts.");
				this.SqlBatchCommand.Dispose();
				this.SqlBatchCommand = null;
			}
		}

		// Token: 0x06012D6A RID: 77162 RVA: 0x00739AC8 File Offset: 0x00737CC8
		public bool TryMigrateAcl<T>(Guid tenantSiteSubscriptionId, SPAcl<T> acl)
		{
			SPArgumentHelper.LogAndThrowOnDefault<Guid>(TaggingUtilities.ReserveTag(20829013U), ULSCat.msoulscat_WSS_Migrate, "tenantSiteSubscriptionId", tenantSiteSubscriptionId);
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20829014U), ULSCat.msoulscat_WSS_Migrate, "acl", acl);
			bool flag = true;
			try
			{
				ICollection<string> usedPrincipalNamesFromSPAcl = this.GetUsedPrincipalNamesFromSPAcl<T>(acl);
				if (usedPrincipalNamesFromSPAcl.Count < 1)
				{
					ULS.SendTraceTag(20829015U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "SPAcl contained no migratable SPAce objects.");
				}
				else
				{
					ULS.SendTraceTag(20829016U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "Attempting to migrate SPAces. Count: '{0}'.", new object[] { usedPrincipalNamesFromSPAcl.Count.ToString(CultureInfo.InvariantCulture) });
					foreach (string text in usedPrincipalNamesFromSPAcl)
					{
						if (this.TryMigrateAce<T>(tenantSiteSubscriptionId, acl, text))
						{
							ULS.SendTraceTag(20829017U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Migrated ACE. Source name: '{0}'.", new object[] { text });
						}
						else
						{
							flag = false;
							ULS.SendTraceTag(20829018U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Failed to migrate ACE. Principal name: '{0}'.", new object[] { text });
						}
					}
				}
			}
			catch (Exception ex)
			{
				flag = false;
				ULS.SendTraceTag(20829019U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "TryMigrateAcl fails. Exception: '{0}'.", new object[] { ex });
			}
			return flag;
		}

		// Token: 0x06012D6B RID: 77163 RVA: 0x00739C3C File Offset: 0x00737E3C
		private ICollection<string> GetUsedPrincipalNamesFromSPAcl<T>(SPAcl<T> acl)
		{
			List<string> list = new List<string>();
			foreach (SPAce<T> space in acl)
			{
				if (space == null)
				{
					ULS.SendTraceTag(20829020U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "SPAcl contains a null SPAce.");
				}
				else if (string.IsNullOrEmpty(space.PrincipalName))
				{
					ULS.SendTraceTag(20829021U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "SPAce has a null or empty principal name. Name: '{0}'.", new object[] { space.PrincipalName ?? "Null" });
				}
				else if (list.Contains(space.PrincipalName))
				{
					ULS.SendTraceTag(20829022U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Principal name already seen in this SPAcl. Name: '{0}'.", new object[] { space.PrincipalName ?? "Null" });
				}
				else
				{
					ULS.SendTraceTag(20829023U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Adding SPAce principal name to list to be migrated. Name: '{0}'.", new object[] { space.PrincipalName ?? "Null" });
					list.Add(space.PrincipalName);
				}
			}
			return list;
		}

		// Token: 0x06012D6C RID: 77164 RVA: 0x00739D6C File Offset: 0x00737F6C
		private bool IsMappingResultFailure(SPMigrateEntityCallbackResult mappingResult)
		{
			if (mappingResult != SPMigrateEntityCallbackResult.Failure)
			{
				switch (mappingResult)
				{
				case SPMigrateEntityCallbackResult.FailureInvalidContext:
				case SPMigrateEntityCallbackResult.FailureCorruptEntityData:
					break;
				default:
					ULS.SendTraceTag(35452573U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Mapping result indicates success. Returning false. Result: '{0}'.", new object[] { mappingResult.ToString() });
					return false;
				}
			}
			ULS.SendTraceTag(35452572U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Mapping result indicates a retriable failure. Returning true. Result: '{0}'.", new object[] { mappingResult.ToString() });
			return true;
		}

		// Token: 0x06012D6D RID: 77165 RVA: 0x00739DF4 File Offset: 0x00737FF4
		private bool TryMigrateAce<T>(Guid tenantSiteSubscriptionId, SPAcl<T> acl, string acePrincipalName)
		{
			SPArgumentHelper.LogAndThrowOnDefault<Guid>(TaggingUtilities.ReserveTag(20829024U), ULSCat.msoulscat_WSS_Migrate, "tenantSiteSubscriptionId", tenantSiteSubscriptionId);
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20829025U), ULSCat.msoulscat_WSS_Migrate, "acl", acl);
			SPArgumentHelper.LogAndThrowOnWhiteSpace(TaggingUtilities.ReserveTag(20829026U), ULSCat.msoulscat_WSS_Migrate, "acePrincipalName", acePrincipalName);
			bool flag = false;
			try
			{
				SPClaimMigrationContext spclaimMigrationContext = new SPClaimMigrationContext(this.WebApplication, tenantSiteSubscriptionId);
				SPMigrationEntity spmigrationEntity = new SPMigrationEntity(acePrincipalName, acePrincipalName);
				SPMigrateEntityCallbackResult entityMigrationData = this.GetEntityMigrationData(spclaimMigrationContext, spmigrationEntity);
				if (entityMigrationData == SPMigrateEntityCallbackResult.Success)
				{
					ULS.SendTraceTag(20829027U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Got principal identifiers for ACE. Attempting migration. Entity: '{0}'.", new object[] { spmigrationEntity.LogString() });
					flag = acl.TryMigratePrincipal(acePrincipalName, spmigrationEntity.MigratedTitle, spmigrationEntity.MigratedName, spmigrationEntity.MigratedKeyBytes);
				}
				else if (SPKillSwitch.IsActivated(SPPrincipalMigrator.s_SkipIgnoredAces, "1/26/2018", "SPIN_Auth_SkipIgnoredAces"))
				{
					if (entityMigrationData == SPMigrateEntityCallbackResult.AlreadyMigrated)
					{
						flag = true;
						ULS.SendTraceTag(20829056U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "ACE is already migrated. Entity: '{0}'.", new object[] { spmigrationEntity.LogString() });
					}
					else
					{
						flag = false;
						ULS.SendTraceTag(20829057U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "MapEntity fails. Result: '{0}', Entity: '{1}'.", new object[]
						{
							flag.ToString(),
							spmigrationEntity.LogString()
						});
					}
				}
				else if (this.IsMappingResultFailure(entityMigrationData))
				{
					flag = false;
					ULS.SendTraceTag(35452574U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "MapEntity fails. Result: '{0}', Entity: '{1}'.", new object[]
					{
						entityMigrationData.ToString(),
						spmigrationEntity.LogString()
					});
				}
				else
				{
					flag = true;
					ULS.SendTraceTag(35452575U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "MapEntity returns an ignorable non-success result. Result: '{0}', Entity: '{1}'.", new object[]
					{
						entityMigrationData.ToString(),
						spmigrationEntity.LogString()
					});
				}
			}
			catch (Exception ex)
			{
				flag = false;
				ULS.SendTraceTag(20829058U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "TryMigrateAce fails. Exception: '{0}'.", new object[] { ex });
			}
			return flag;
		}

		// Token: 0x06012D6E RID: 77166 RVA: 0x0073A010 File Offset: 0x00738210
		public bool Run()
		{
			ULS.SendTraceTag(20308748U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}: Starting migration of web application.", new object[] { this.LogPrefix() });
			bool flag = true;
			if (!this.Setup())
			{
				flag = false;
				ULS.SendTraceTag(20308749U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Setup failed.", new object[] { this.LogPrefix() });
			}
			if (flag)
			{
				if (this.MigrationInputParameters != null)
				{
					if (!this.MigrationInputParameters.MigrateSites)
					{
						goto IL_00CB;
					}
				}
				try
				{
					if (!this.MigrateMultipleContentDatabases())
					{
						flag = false;
					}
				}
				catch (Exception ex)
				{
					flag = false;
					string text = SPUtility.ExceptionTraceString(ex, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected);
					ULS.SendTraceTag(20308750U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Could not properly migrate SPContentDatabases. Exception: '{1}' at '{2}' ", new object[]
					{
						this.LogPrefix(),
						ex,
						text
					});
				}
			}
			IL_00CB:
			if (flag)
			{
				if (this.MigrationInputParameters != null)
				{
					if (!this.MigrationInputParameters.MigrateSecurityPolicies)
					{
						goto IL_0144;
					}
				}
				try
				{
					if (!this.MigrateSecurityPolicies())
					{
						flag = false;
					}
				}
				catch (Exception ex2)
				{
					flag = false;
					string text2 = SPUtility.ExceptionTraceString(ex2, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected);
					ULS.SendTraceTag(20308751U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Could not properly migrate Policy. Exception: '{1}' at '{2}' ", new object[]
					{
						this.LogPrefix(),
						ex2,
						text2
					});
				}
				this.WebApplication.LogSecurityPolicyChange(SPChangeSecurityPolicy.Flags.Migration);
			}
			IL_0144:
			if (flag)
			{
				flag = this.MigrateExternalSPAclStores();
			}
			if (!this.MigrateThirdPartyData())
			{
				flag = false;
			}
			if (!this.Cleanup())
			{
				ULS.SendTraceTag(20308752U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Cleanup failed.", new object[] { this.LogPrefix() });
			}
			this.WriteEndOfMigrationLogs(flag);
			return flag;
		}

		// Token: 0x06012D6F RID: 77167 RVA: 0x0073A1CC File Offset: 0x007383CC
		private bool Setup()
		{
			bool flag = this.SetupWebApplicationPolicy();
			if (flag && !this.CurrentUserCanMigrateUsers())
			{
				ULS.SendTraceTag(20308753U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Current user does not have permissions to run migration.", new object[] { this.LogPrefix() });
				this.MigrationFailures.Add(SPWebApplicationMigrationFailure.PermissionMissingException);
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			if (flag)
			{
				flag = this.SetupMigrateEntityCallback();
			}
			if (flag)
			{
				flag = this.SetupUserDataLogFile();
			}
			return flag;
		}

		// Token: 0x06012D70 RID: 77168 RVA: 0x0073A24C File Offset: 0x0073844C
		private bool CurrentUserCanMigrateUsers()
		{
			foreach (SPContentDatabase spcontentDatabase in this.GetContentDatabasesToMigrate())
			{
				ULS.SendTraceTag(20308754U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "{0}: Checking access to database {1}", new object[]
				{
					this.LogPrefix(),
					spcontentDatabase.Name
				});
				if (!SPDatabase.IsCurrentUserSqlSecurityAdmin(spcontentDatabase.SqlSession))
				{
					ULS.SendTraceTag(20308755U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Current user has no access to database {1}", new object[]
					{
						this.LogPrefix(),
						spcontentDatabase.Name
					});
					return false;
				}
			}
			ULS.SendTraceTag(20308756U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "{0}: Current user has access to all databases", new object[] { this.LogPrefix() });
			return true;
		}

		// Token: 0x06012D71 RID: 77169 RVA: 0x0073A338 File Offset: 0x00738538
		private bool SetupMigrateEntityCallback()
		{
			bool flag = true;
			if (flag && this.MigrateEntityCallback != null)
			{
				try
				{
					if (!this.MigrateEntityCallback.IntializaForWebApplication(this.WebApplication))
					{
						flag = false;
						this.MigrationFailures.Add(SPWebApplicationMigrationFailure.CallbackSetupFailure);
						ULS.SendTraceTag(20308757U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Migrator doesn't support web application configuration.", new object[] { this.LogPrefix() });
					}
					else
					{
						flag = true;
					}
				}
				catch (Exception ex)
				{
					flag = false;
					this.MigrationFailures.Add(SPWebApplicationMigrationFailure.CallbackSetupException);
					ULS.SendTraceTag(20308758U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Could not properly initialize the web application for migration. Exception: '{1}'", new object[]
					{
						this.LogPrefix(),
						ex
					});
					throw;
				}
			}
			return flag;
		}

		// Token: 0x06012D72 RID: 77170 RVA: 0x0073A3F4 File Offset: 0x007385F4
		private bool SetupWebApplicationPolicy()
		{
			bool flag = true;
			if (this.MigrationInputParameters != null && null != this.MigrationInputParameters.Account)
			{
				bool flag2 = false;
				try
				{
					this.WebApplication.AddMigrateUserToClaimsPolicy(this.MigrationInputParameters.Account.Value, out flag2, out this.m_Policy, out this.m_PolicyRole);
					if (!flag2)
					{
						this.MigrationInputParameters.RemoveAccountPermissionsAfter = false;
					}
					else
					{
						this.WebApplication.Update();
					}
				}
				catch (Exception)
				{
					ULS.SendTraceTag(20308759U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Problem adding permissions for the account. Account '{1}'", new object[]
					{
						this.LogPrefix(),
						this.MigrationInputParameters.Account
					});
					this.MigrationFailures.Add(SPWebApplicationMigrationFailure.PermissionAddException);
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x06012D73 RID: 77171 RVA: 0x0073A4C8 File Offset: 0x007386C8
		private bool SetupUserDataLogFile()
		{
			bool flag = true;
			if (flag && this.MigrationInputParameters != null && !string.IsNullOrEmpty(this.MigrationInputParameters.LoggingDirectory))
			{
				try
				{
					Guid guid = Guid.NewGuid();
					DirectoryInfo directoryInfo = new DirectoryInfo(this.MigrationInputParameters.LoggingDirectory);
					directoryInfo.GetFiles();
					string text = Path.Combine(this.MigrationInputParameters.LoggingDirectory, string.Format(CultureInfo.InvariantCulture, "migration-log-{0}.txt", new object[] { guid.ToString() }));
					FileInfo fileInfo = new FileInfo(text);
					FileStream fileStream = fileInfo.OpenWrite();
					this.m_UserDataLogFile = new StreamWriter(fileStream);
					this.m_UserDataLogFile.WriteLine("# context,userName,useKey,failureType");
					ULS.SendTraceTag(20308760U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}: Using log file for migration. LogFile: '{1}'.", new object[]
					{
						this.LogPrefix(),
						text
					});
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(20308761U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Could not open log file. Exception: '{1}'", new object[]
					{
						this.LogPrefix(),
						ex
					});
					this.m_UserDataLogFile = null;
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x06012D74 RID: 77172 RVA: 0x0073A608 File Offset: 0x00738808
		private bool MigrateMultipleContentDatabases()
		{
			ULS.SendTraceTag(20308762U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}: Starting migration of SPContentDatabase(s).", new object[] { this.LogPrefix() });
			bool flag = true;
			try
			{
				foreach (SPContentDatabase spcontentDatabase in this.GetContentDatabasesToMigrate())
				{
					try
					{
						if (null == spcontentDatabase)
						{
							ULS.SendTraceTag(20308763U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Got null database.", new object[] { this.LogPrefix() });
						}
						else
						{
							this.EventCounter.ContentDatabaseCount++;
							if (!this.MigrateSingleContentDatabase(spcontentDatabase))
							{
								ULS.SendTraceTag(20308764U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}, SPContentDatabase '{1}': Did not successfully migrate database.", new object[]
								{
									this.LogPrefix(),
									spcontentDatabase.Id
								});
								flag = false;
							}
						}
					}
					catch (Exception ex)
					{
						flag = false;
						string text = SPUtility.ExceptionTraceString(ex, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected);
						ULS.SendTraceTag(20308765U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}, SPContentDatabase '{1}': Could not properly migrate content database. Exception: '{2}' at '{3}' ", new object[]
						{
							this.LogPrefix(),
							spcontentDatabase.Id,
							ex,
							text
						});
					}
				}
			}
			catch (Exception ex2)
			{
				flag = false;
				this.m_MigrationFailures.Add(SPWebApplicationMigrationFailure.ContentDatabaseLoadException);
				string text2 = SPUtility.ExceptionTraceString(ex2, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected);
				ULS.SendTraceTag(20308766U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Exception loading database. Entire migration derailed. Exception: '{1}' at '{2}'.", new object[]
				{
					this.LogPrefix(),
					ex2,
					text2
				});
			}
			ULS.SendTraceTag(20308767U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}: Ended migration of SPContentDatabase(s). Success: '{1}'.", new object[]
			{
				this.LogPrefix(),
				flag
			});
			return flag;
		}

		// Token: 0x06012D75 RID: 77173 RVA: 0x0073A838 File Offset: 0x00738A38
		private IEnumerable<SPContentDatabase> GetContentDatabasesToMigrate()
		{
			if (this.m_DatabaseEnumerator == null)
			{
				ULS.SendTraceTag(20760388U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "GetContentDatabasesToMigrate calls original method.");
				return this.GetContentDatabasesToMigrateNonComponentized();
			}
			ULS.SendTraceTag(20760389U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "GetContentDatabasesToMigrate calls component.");
			return this.m_DatabaseEnumerator.GetContentDatabasesToMigrate();
		}

		// Token: 0x06012D76 RID: 77174 RVA: 0x0073ACB4 File Offset: 0x00738EB4
		private IEnumerable<SPContentDatabase> GetContentDatabasesToMigrateNonComponentized()
		{
			if (this.MigrationInputParameters != null && this.MigrationInputParameters.MigrateSites && !this.MigrationInputParameters.MigrateAllDatabases)
			{
				ULS.SendTraceTag(20308768U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}: Migrating configured set of the content databases.", new object[] { this.LogPrefix() });
				foreach (SPContentDatabase database in this.MigrationInputParameters.DatabasesSubsetToMigrate)
				{
					if (null == database.WebApplication)
					{
						ULS.SendTraceTag(20308769U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Content database '{1}' is not attatched to SPWebApplication so skipping it.", new object[]
						{
							this.LogPrefix(),
							database.Id
						});
					}
					else if (database.WebApplication.Id != this.WebApplication.Id)
					{
						ULS.SendTraceTag(20308770U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Content database '{1}' belongs  to different SPWebApplication '{2}' so skipping it.", new object[]
						{
							this.LogPrefix(),
							database.Id,
							database.WebApplication.Id
						});
					}
					else
					{
						yield return database;
					}
				}
			}
			else if (this.MigrationInputParameters == null || (this.MigrationInputParameters.MigrateSites && this.MigrationInputParameters.MigrateAllDatabases))
			{
				ULS.SendTraceTag(20308771U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}: Migrating all the content databases.", new object[] { this.LogPrefix() });
				foreach (SPContentDatabase database2 in this.WebApplication.ContentDatabases)
				{
					yield return database2;
				}
			}
			else
			{
				yield return null;
			}
			yield break;
		}

		// Token: 0x06012D77 RID: 77175 RVA: 0x0073ACD4 File Offset: 0x00738ED4
		private bool MigrateSingleContentDatabase(SPContentDatabase database)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20308800U), ULSCat.msoulscat_WSS_Migrate, "database", database);
			this.m_ContentDatabase = database;
			ULS.SendTraceTag(20308801U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}: Starting migration of database.", new object[] { this.LogPrefix() });
			bool flag = true;
			this.SqlBatchCommand = new SqlCommand();
			try
			{
				foreach (SPSite spsite in this.GetSitesToMigrate())
				{
					try
					{
						if (spsite == null)
						{
							ULS.SendTraceTag(20308802U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Got null site.", new object[] { this.LogPrefix() });
						}
						else if (!this.MigrateSPSite(spsite))
						{
							flag = false;
						}
					}
					catch (Exception ex)
					{
						flag = false;
						this.m_MigrationFailures.Add(SPWebApplicationMigrationFailure.SiteMigrateException);
						string text = SPUtility.ExceptionTraceString(ex, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected);
						ULS.SendTraceTag(20308803U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}, SPSite '{1}': Could not properly migrate site. Exception: '{2}' at '{3}'.", new object[]
						{
							this.LogPrefix(),
							spsite.ID,
							ex,
							text
						});
					}
					finally
					{
						spsite.Dispose();
					}
				}
			}
			catch (Exception ex2)
			{
				flag = false;
				this.m_MigrationFailures.Add(SPWebApplicationMigrationFailure.SiteLoadException);
				string text2 = SPUtility.ExceptionTraceString(ex2, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected);
				ULS.SendTraceTag(20308804U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Exception loading site. Datebase migration derailed. Exception: '{1}' at '{2}'.", new object[]
				{
					this.LogPrefix(),
					ex2,
					text2
				});
			}
			finally
			{
				if (this.SqlBatchCommand != null)
				{
					this.SqlBatchCommand.Dispose();
					this.SqlBatchCommand = null;
				}
			}
			ULS.SendTraceTag(20308805U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}: Ended migration of database. Success: '{1}'.", new object[]
			{
				this.LogPrefix(),
				flag
			});
			this.m_ContentDatabase = null;
			return flag;
		}

		// Token: 0x06012D78 RID: 77176 RVA: 0x0073AF44 File Offset: 0x00739144
		private IEnumerable<SPSite> GetSitesToMigrate()
		{
			if (this.m_SiteEnumerator == null)
			{
				ULS.SendTraceTag(20760390U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "GetSitesToMigrate calls original method.");
				return this.GetSitesToMigrateNonComponentized();
			}
			ULS.SendTraceTag(20760391U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "GetSitesToMigrate calls component.");
			return this.m_SiteEnumerator.GetSitesToMigrate(this.ContentDatabase);
		}

		// Token: 0x06012D79 RID: 77177 RVA: 0x0073B1E8 File Offset: 0x007393E8
		private IEnumerable<SPSite> GetSitesToMigrateNonComponentized()
		{
			if (null != this.ContentDatabase)
			{
				ULS.SendTraceTag(20308806U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}: Migrating all the sites in the content database.", new object[] { this.LogPrefix() });
				foreach (object obj in this.ContentDatabase.Sites)
				{
					SPSite site = (SPSite)obj;
					if (site != null)
					{
						yield return site;
					}
				}
			}
			else
			{
				ULS.SendTraceTag(20308807U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: No database to migrate.", new object[] { this.LogPrefix() });
				yield return null;
			}
			yield break;
		}

		// Token: 0x06012D7A RID: 77178 RVA: 0x0073B208 File Offset: 0x00739408
		private IEnumerable<SPUser> GetSiteUsersToMigrate()
		{
			if (this.m_UserEnumerator == null)
			{
				ULS.SendTraceTag(20829059U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "GetSiteUsersToMigrate calls original method.");
				return this.GetSiteUsersToMigrateNonComponentized();
			}
			ULS.SendTraceTag(20829060U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "GetSiteUsersToMigrate calls component.");
			return this.m_UserEnumerator.GetSiteUsers(this.Site);
		}

		// Token: 0x06012D7B RID: 77179 RVA: 0x0073B4AC File Offset: 0x007396AC
		private IEnumerable<SPUser> GetSiteUsersToMigrateNonComponentized()
		{
			if (this.Site != null)
			{
				ULS.SendTraceTag(20308808U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}: Migrating all the users in the site.", new object[] { this.LogPrefix() });
				foreach (object obj in this.Site.RootWeb.SiteUsers)
				{
					SPUser user = (SPUser)obj;
					if (user != null)
					{
						yield return user;
					}
				}
			}
			else
			{
				ULS.SendTraceTag(20308809U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: No database to migrate.", new object[] { this.LogPrefix() });
				yield return null;
			}
			yield break;
		}

		// Token: 0x06012D7C RID: 77180 RVA: 0x0073B4CC File Offset: 0x007396CC
		private void LogSiteLevelFailure(SPSite site, Exception migrationException)
		{
			try
			{
				string text = string.Empty;
				if (migrationException != null)
				{
					text = migrationException.ToString();
				}
				this.LogSiteLevelFailure(site, text);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24946722U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}, LogSiteLevelFailure failed. Exception: '{1}'.", new object[]
				{
					this.LogPrefix(),
					ex
				});
			}
		}

		// Token: 0x06012D7D RID: 77181 RVA: 0x0073B534 File Offset: 0x00739734
		private void LogSiteLevelFailure(SPSite site, string migrationError)
		{
			try
			{
				SPSiteMigrationFailureEntry spsiteMigrationFailureEntry = default(SPSiteMigrationFailureEntry);
				spsiteMigrationFailureEntry.SiteId = site.ID;
				spsiteMigrationFailureEntry.SiteUrl = site.Url;
				spsiteMigrationFailureEntry.MigrationException = migrationError;
				spsiteMigrationFailureEntry.TimeStamp = DateTime.UtcNow;
				this.m_SiteMigrationFailures.Add(spsiteMigrationFailureEntry);
				ULS.SendTraceTag(20308810U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}, LogSiteLevelFailure added failure information. Site ID: '{1}', Url: '{2}', Exception: '{3}'.", new object[]
				{
					this.LogPrefix(),
					spsiteMigrationFailureEntry.SiteId.ToString(),
					spsiteMigrationFailureEntry.SiteUrl,
					spsiteMigrationFailureEntry.MigrationException
				});
				if (this.m_UserDataLogFile == null)
				{
					ULS.SendTraceTag(20308811U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}, LogSiteLevelFailure is trying to write to user log file but the stream object is null.", new object[] { this.LogPrefix() });
				}
				else
				{
					this.m_UserDataLogFile.WriteLine("Site level failure at '{0}'. ID: '{1}', Url: '{2}', Exception: '{3}'.", new object[] { spsiteMigrationFailureEntry.TimeStamp, spsiteMigrationFailureEntry.SiteId, spsiteMigrationFailureEntry.SiteUrl, spsiteMigrationFailureEntry.MigrationException });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20308812U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}, LogSiteLevelFailure failed. Exception: '{1}'.", new object[]
				{
					this.LogPrefix(),
					ex
				});
			}
		}

		// Token: 0x06012D7E RID: 77182 RVA: 0x0073B6A4 File Offset: 0x007398A4
		private bool MigrateSPSite(SPSite site)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20308813U), ULSCat.msoulscat_WSS_Migrate, "site", site);
			bool flag = true;
			bool flag2 = false;
			try
			{
				this.EventCounter.SPSiteCount++;
				if (this.ShouldSkipSite(site))
				{
					this.EventCounter.SPSitesSkipped++;
				}
				else
				{
					flag2 = this.UnlockSPSiteForMigration(site);
					if (this.m_SiteProcessor == null)
					{
						if (!this.MigrateSiteHelper(site))
						{
							flag = false;
							this.LogSiteLevelFailure(site, "Failure migrating one or more principals in site.");
						}
					}
					else
					{
						Exception ex = null;
						if (!this.m_SiteProcessor.TryProcessSPSiteForMigration(this.ContentDatabase, site, out ex))
						{
							flag = false;
							this.LogSiteLevelFailure(site, ex);
						}
					}
					if (flag)
					{
						this.EventCounter.SPSiteSuccess++;
						ULS.SendTraceTag(20308814U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "{0}, Site migration succeeded. Site ID: '{1}'.", new object[]
						{
							this.LogPrefix(),
							site.ID.ToString()
						});
					}
					else
					{
						this.EventCounter.SPSitesMigrationError++;
						ULS.SendTraceTag(20308815U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}, Site migration failed. Site ID: '{1}'.", new object[]
						{
							this.LogPrefix(),
							site.ID.ToString()
						});
					}
				}
			}
			catch (SPException ex2)
			{
				flag = this.CheckAndLogSiteLevelSPException(site, ex2);
			}
			catch (DirectoryNotFoundException ex3)
			{
				this.EventCounter.SPSitesNotInContentDb++;
				ULS.SendTraceTag(20308816U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}: Site does not exist in content DB. Site map cache likely out of date. Returning true because this exception does not indicate a failed migration. Site: '{1}', Exception: '{2}'.", new object[]
				{
					this.LogPrefix(),
					site.Url,
					ex3
				});
			}
			catch (Exception ex4)
			{
				this.EventCounter.SPSitesMigrationError++;
				this.LogSiteLevelFailure(site, ex4);
				ULS.SendTraceTag(20308817U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}, Site migration failure. Site ID: '{1}', Exception: '{2}'.", new object[]
				{
					this.LogPrefix(),
					site.ID.ToString(),
					ex4
				});
				flag = false;
			}
			finally
			{
				if (flag2)
				{
					this.TryReadLockSPSite(site);
				}
			}
			return flag;
		}

		// Token: 0x06012D7F RID: 77183 RVA: 0x0073B944 File Offset: 0x00739B44
		private bool CheckAndLogSiteLevelSPException(SPSite site, SPException ex)
		{
			bool flag = false;
			if (ex == null)
			{
				ULS.SendTraceTag(34091527U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "HandleAndLogSiteLevelSPException receives a null SPException.");
			}
			else if (site == null)
			{
				ULS.SendTraceTag(34091528U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "HandleAndLogSiteLevelSPException receives a null SPSite.");
			}
			else if (ex.ErrorCode == -2130575322)
			{
				this.EventCounter.SPSitesNotInContentDb++;
				ULS.SendTraceTag(34091529U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Site with userinfo list not found in content DB. Returning true because this exception does not indicate a failed migration. Site: '{1}', Exception: '{2}'.", new object[]
				{
					this.LogPrefix(),
					site.Url,
					ex
				});
				flag = true;
			}
			else
			{
				this.EventCounter.SPSitesMigrationError++;
				this.LogSiteLevelFailure(site, ex);
				ULS.SendTraceTag(34091530U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}, Site migration failure. Site ID: '{1}', Exception: '{2}'.", new object[]
				{
					this.LogPrefix(),
					site.ID.ToString(),
					ex
				});
				flag = false;
			}
			return flag;
		}

		// Token: 0x06012D80 RID: 77184 RVA: 0x0073BA48 File Offset: 0x00739C48
		private bool MigrateSiteHelper(SPSite site)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20308818U), ULSCat.msoulscat_WSS_Migrate, "site", site);
			this.m_Site = site;
			ULS.SendTraceTag(20308819U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}: Starting migration of site.", new object[] { this.LogPrefix() });
			bool flag = true;
			this.ReadSiteUserInfoListPropertiesAndStoreInMigratorObjectInstanceMembers(site);
			SPClaimMigrationContext spclaimMigrationContext = new SPClaimMigrationContext(this.m_Site);
			SPMigrateEntityCallbackResult spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
			int userSucceededCount = this.EventCounter.UserSucceededCount;
			try
			{
				foreach (SPUser spuser in this.GetSiteUsersToMigrate())
				{
					try
					{
						if (spuser == null)
						{
							ULS.SendTraceTag(20308820U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Got null user.", new object[] { this.LogPrefix() });
						}
						else if (!this.MigrateUserHelper(spclaimMigrationContext, spuser, out spmigrateEntityCallbackResult))
						{
							ULS.SendTraceTag(20308821U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}, SPUser '{1}': Did not successfully migrate user.", new object[]
							{
								this.LogPrefix(),
								spuser.ID
							});
							flag = false;
						}
					}
					catch (Exception ex)
					{
						flag = false;
						this.EventCounter.UserFailedCount++;
						this.m_MigrationFailures.Add(SPWebApplicationMigrationFailure.UserMigrateException);
						string text = SPUtility.ExceptionTraceString(ex, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected);
						ULS.SendTraceTag(20308822U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}, SPUser '{1}': Could not properly migrate user. Skipping this user. Exception: '{2}' at '{3}'.", new object[]
						{
							this.LogPrefix(),
							spuser.ID,
							ex,
							text
						});
					}
				}
			}
			catch (Exception ex2)
			{
				this.m_MigrationFailures.Add(SPWebApplicationMigrationFailure.UserLoadException);
				string text2 = SPUtility.ExceptionTraceString(ex2, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected);
				ULS.SendTraceTag(20308823U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Exception loading user. Site migration derailed. Exception: '{1}' at '{2}'.", new object[]
				{
					this.LogPrefix(),
					ex2,
					text2
				});
				throw;
			}
			flag = this.ExecuteLastSqlBatch(flag);
			flag = this.EmitSecurityUpdateEventIfPrincipalsMigrated(flag, userSucceededCount);
			ULS.SendTraceTag(20308824U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}: Ended migration of site. Success: '{1}'.", new object[]
			{
				this.LogPrefix(),
				flag
			});
			this.m_Site = null;
			return flag;
		}

		// Token: 0x06012D81 RID: 77185 RVA: 0x0073BCE0 File Offset: 0x00739EE0
		private bool ExecuteLastSqlBatch(bool siteMigraitonRequest)
		{
			bool flag = siteMigraitonRequest;
			if (!string.IsNullOrEmpty(this.SqlBatchCommand.CommandText))
			{
				flag = this.ExecuteSqlRequest() && siteMigraitonRequest;
			}
			return flag;
		}

		// Token: 0x06012D82 RID: 77186 RVA: 0x0073BD10 File Offset: 0x00739F10
		private bool EmitSecurityUpdateEventIfPrincipalsMigrated(bool siteProcessingComplete, int totalPrincipalsMigratedBeforeThisSite)
		{
			bool flag = siteProcessingComplete;
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenEmitPostMigrationSecurityUpdate))
			{
				ULS.SendTraceTag(20308825U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "{0}, EmitSecurityUpdateEventIfPrincipalsMigrated skips emitting change event for site with migrated principals because flight is disabled.", new object[] { this.LogPrefix() });
			}
			else
			{
				ULS.SendTraceTag(20308826U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}, EmitSecurityUpdateEventIfPrincipalsMigrated start. Site processing complete: '{1}', Principals migrated before this site: '{2}', After: '{3}'.", new object[]
				{
					this.LogPrefix(),
					siteProcessingComplete.ToString(),
					totalPrincipalsMigratedBeforeThisSite.ToString(CultureInfo.InvariantCulture),
					this.EventCounter.UserSucceededCount.ToString(CultureInfo.InvariantCulture)
				});
				if (totalPrincipalsMigratedBeforeThisSite == this.EventCounter.UserSucceededCount)
				{
					ULS.SendTraceTag(20308827U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}, EmitSecurityUpdateEventIfPrincipalsMigrated skips emitting change event because no principals were migrated. Site processing successful: '{1}'.", new object[]
					{
						this.LogPrefix(),
						flag.ToString()
					});
				}
				else if (this.TryEmitSiteSecurityPolicyChange())
				{
					ULS.SendTraceTag(20308828U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}, EmitSecurityUpdateEventIfPrincipalsMigrated emits change event for site with migrated principals.", new object[] { this.LogPrefix() });
				}
				else
				{
					ULS.SendTraceTag(20308829U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}, EmitSecurityUpdateEventIfPrincipalsMigrated failed to emit change event for site with migrated principals.", new object[] { this.LogPrefix() });
					this.MigrationFailures.Add(SPWebApplicationMigrationFailure.SiteRecrawlEventNotSet);
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x06012D83 RID: 77187 RVA: 0x0073BE60 File Offset: 0x0073A060
		private void ReadSiteUserInfoListPropertiesAndStoreInMigratorObjectInstanceMembers(SPSite site)
		{
			this.m_UserInfoList = site.RootWeb.SiteUserInfoList;
			this.m_UserInfoListLoginColumnName = this.m_UserInfoList.Fields.GetFieldByInternalName("Name").ColName;
			this.m_UserInfoListDeleteColumnName = this.m_UserInfoList.Fields.GetFieldByInternalName("Deleted").ColName;
			if (!SPPrincipalMigrator.AuthZenMigrationClaimsTitleUpdateKillSwitchEnabled())
			{
				this.m_UserInfoListTitleColumnName = this.m_UserInfoList.Fields.GetFieldByInternalName("Title").ColName;
				if (!SPPrincipalMigrator.AuthZenMigrationMappingForEmailKillSwitchEnabled())
				{
					if (this.m_UserInfoListTitleColumnName == null)
					{
						ULS.SendTraceTag(22131091U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "UserInfoListTitleColumnName is NULL.");
						throw new InvalidOperationException("UserInfoListTitleColumnName");
					}
					this.m_UserInfoListEmailColumnName = this.m_UserInfoList.Fields.GetFieldByInternalName("EMail").ColName;
					if (this.m_UserInfoListEmailColumnName == null)
					{
						ULS.SendTraceTag(22131092U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "UserInfoListEmailColumnName is NULL.");
						throw new InvalidOperationException("UserInfoListEmailColumnName");
					}
				}
			}
		}

		// Token: 0x06012D84 RID: 77188 RVA: 0x0073BF64 File Offset: 0x0073A164
		private bool ShouldSkipSite(SPSite site)
		{
			bool flag = false;
			try
			{
				if (site == null)
				{
					ULS.SendTraceTag(20308830U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0} ShouldSkipSite received a null 'site'.", new object[] { this.LogPrefix() });
				}
				else if (site.SafeSubScriptionId == SPSiteMaster.SiteMasterSubscriptionId)
				{
					flag = true;
					ULS.SendTraceTag(20308831U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0} ShouldSkipSite found a sitemaster site by subscription ID. Skipping. Url: '{1}'.", new object[]
					{
						this.LogPrefix(),
						site.Url
					});
				}
				else if (site.Url.StartsWith("https://sitemaster-", StringComparison.OrdinalIgnoreCase))
				{
					flag = true;
					ULS.SendTraceTag(20308832U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0} ShouldSkipSite found a sitemaster site by URL. Skipping. Url: '{1}'.", new object[]
					{
						this.LogPrefix(),
						site.Url
					});
				}
				else if (site.Url.StartsWith("http://sitemaster-", StringComparison.OrdinalIgnoreCase))
				{
					flag = true;
					ULS.SendTraceTag(20308833U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0} ShouldSkipSite found a sitemaster site by URL. Skipping. Url: '{1}'.", new object[]
					{
						this.LogPrefix(),
						site.Url
					});
				}
				else if (site.RootWebTemplateId == (SPWebTemplate.WebTemplate)10043)
				{
					flag = true;
					ULS.SendTraceTag(20308834U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0} ShouldSkipSite found a fundamental site. Skipping. Url: '{1}'.", new object[]
					{
						this.LogPrefix(),
						site.Url
					});
				}
				else
				{
					flag = false;
					ULS.SendTraceTag(20308835U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "{0} ShouldSkipSite returns false. Migrating. Url: '{1}'.", new object[]
					{
						this.LogPrefix(),
						site.Url
					});
				}
			}
			catch (Exception ex)
			{
				flag = false;
				ULS.SendTraceTag(20308864U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0} ShouldSkipSite failed. Assuming not a skippable site, and attempting to migrate so failure can surface as a site-level error. Exception: '{1}'.", new object[]
				{
					this.LogPrefix(),
					ex
				});
			}
			return flag;
		}

		// Token: 0x06012D85 RID: 77189 RVA: 0x0073C154 File Offset: 0x0073A354
		private bool TryEmitSiteSecurityPolicyChange()
		{
			bool flag = false;
			try
			{
				if (this.Site.ID == Guid.Empty)
				{
					ULS.SendTraceTag(20308865U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}, Current SPSite ID is the empty GUID.", new object[] { this.LogPrefix() });
				}
				else
				{
					ULS.SendTraceTag(20308866U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}, Emitting security policy modify event for SPSite.", new object[] { this.LogPrefix() });
					this.ContentDatabase.LogChange(this.Site.ID, SPChangeCollection.SPChangeTypeSQL.Modify, SPChangeCollection.SPChangeObjectType.SecurityPolicy, null);
					flag = true;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20308867U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}, TryEmitSiteSecurityPolicyChange failed. Exception: '{1}'.", new object[]
				{
					this.LogPrefix(),
					ex
				});
				flag = false;
			}
			return flag;
		}

		// Token: 0x06012D86 RID: 77190 RVA: 0x0073C240 File Offset: 0x0073A440
		private bool TryReadLockSPSite(SPSite site)
		{
			bool flag = false;
			try
			{
				if (site == null)
				{
					ULS.SendTraceTag(20308868U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}, Supplied 'site' is null.", new object[] { this.LogPrefix() });
				}
				else
				{
					ULS.SendTraceTag(20308869U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Monitorable, "{0}, Restoring read lock to SPSite after migration.", new object[] { this.LogPrefix() });
					site.IsReadLocked = true;
					flag = true;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20308870U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}, Failed to restore read lock to SPSite after migration. Exception: '{1}'.", new object[]
				{
					this.LogPrefix(),
					ex
				});
			}
			return flag;
		}

		// Token: 0x06012D87 RID: 77191 RVA: 0x0073C2F0 File Offset: 0x0073A4F0
		private bool UnlockSPSiteForMigration(SPSite site)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20308871U), ULSCat.msoulscat_WSS_Migrate, "site", site);
			bool flag = false;
			if (site.IsReadLocked)
			{
				ULS.SendTraceTag(20308872U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Monitorable, "{0}, Removing read lock from SPSite before migration.", new object[] { this.LogPrefix() });
				try
				{
					site.IsReadLocked = false;
				}
				catch (Exception ex)
				{
					this.EventCounter.SPSitesCouldNotUnlock++;
					ULS.SendTraceTag(20308873U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}, Failed to unlock site. Site ID: '{1}', Exception: '{2}'.", new object[]
					{
						this.LogPrefix(),
						site.ID.ToString(),
						ex
					});
					throw;
				}
				flag = true;
			}
			return flag;
		}

		// Token: 0x06012D88 RID: 77192 RVA: 0x0073C3C0 File Offset: 0x0073A5C0
		private bool MigrateUserHelper(SPClaimMigrationContext context, SPUser user, out SPMigrateEntityCallbackResult migrationResult)
		{
			this.LogAndThrowOnInvalid(TaggingUtilities.ReserveTag(20308874U), "context", context);
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20308875U), ULSCat.msoulscat_WSS_Migrate, "user", user);
			ULS.SendTraceTag(20308876U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "{0}, SPUser '{1}': Starting migration of user.", new object[]
			{
				this.LogPrefix(),
				user.ID
			});
			SPMigrationEntity spmigrationEntity = new SPMigrationEntity(user);
			migrationResult = this.GetEntityMigrationData(context, spmigrationEntity);
			bool flag = this.LogUserMigrationResult(context, user, spmigrationEntity, migrationResult);
			if (SPMigrateEntityCallbackResult.Success != migrationResult)
			{
				return flag;
			}
			if (!this.MigrateUserEntity(context, user, spmigrationEntity))
			{
				ULS.SendTraceTag(20308877U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "{0}, SPUser '{1}': Failed to migrate user.", new object[]
				{
					this.LogPrefix(),
					user.ID
				});
			}
			ULS.SendTraceTag(20308878U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "{0}, SPUser '{1}': Ended migration of user. Result: '{2}'.", new object[]
			{
				this.LogPrefix(),
				user.ID,
				flag
			});
			if (flag)
			{
				this.PostUserMigrationEvent(flag, migrationResult);
			}
			return flag;
		}

		// Token: 0x06012D89 RID: 77193 RVA: 0x0073C4EC File Offset: 0x0073A6EC
		private SPMigrateEntityCallbackResult GetEntityMigrationData(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			this.LogAndThrowOnInvalid(TaggingUtilities.ReserveTag(20308879U), "context", context);
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20308880U), ULSCat.msoulscat_WSS_Migrate, "entity", entity);
			bool flag = false;
			SPMigrateEntityCallbackResult spmigrateEntityCallbackResult;
			if (this.GetEntityMigrationDataFromCache(entity))
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
				flag = true;
			}
			else if (this.MigrateUserCallback != null)
			{
				spmigrateEntityCallbackResult = this.GetEntityMigrationDataFromOldCallback(entity);
			}
			else if (this.MigrateEntityCallback != null)
			{
				spmigrateEntityCallbackResult = this.GetEntityMigrationDataFromCallback(context, entity);
			}
			else
			{
				ULS.SendTraceTag(20308881U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Configuration error. No migrator configured.", new object[] { this.LogPrefix() });
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
			}
			if (SPMigrateEntityCallbackResult.Success == spmigrateEntityCallbackResult)
			{
				if (SPMigrateEntityCallbackResult.Success == spmigrateEntityCallbackResult && entity.IsAlreadyMigrated)
				{
					spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.AlreadyMigrated;
				}
				else if (251 < entity.MigratedName.Length)
				{
					ULS.SendTraceTag(20308882U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: New name for entity is too long to us. {1}", new object[]
					{
						this.LogPrefix(),
						entity.LogString()
					});
					spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
				}
				else if (string.IsNullOrEmpty(entity.MigratedKey))
				{
					ULS.SendTraceTag(20308883U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Couldn't find new key for entity. {1}.", new object[]
					{
						this.LogPrefix(),
						entity.LogString()
					});
					spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
				}
				else if (entity.MigratedKeyBytes == null)
				{
					ULS.SendTraceTag(20308884U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Couldn't find new key bytes for entity. {1}.", new object[]
					{
						this.LogPrefix(),
						entity.LogString()
					});
					spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
				}
				else if (!flag)
				{
					this.CacheEntityMigrationData(entity);
				}
			}
			return spmigrateEntityCallbackResult;
		}

		// Token: 0x06012D8A RID: 77194 RVA: 0x0073C680 File Offset: 0x0073A880
		private bool GetEntityMigrationDataFromCache(SPMigrationEntity entity)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20308885U), ULSCat.msoulscat_WSS_Migrate, "entity", entity);
			bool flag = false;
			SPMigrationRecord spmigrationRecord;
			if (string.IsNullOrEmpty(entity.Key))
			{
				ULS.SendTraceTag(20308886U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Entity key is missing.", new object[] { this.LogPrefix() });
			}
			else if (this.MigrationCache == null)
			{
				ULS.SendTraceTag(20308887U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Missing cache data.", new object[] { this.LogPrefix() });
			}
			else if (this.MigrationCache.Count == 0)
			{
				ULS.SendTraceTag(20308888U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "{0}: No cache data. Key: '{1}'.", new object[]
				{
					this.LogPrefix(),
					entity.Key
				});
			}
			else if (!this.MigrationCache.ContainsKey(entity.Key))
			{
				ULS.SendTraceTag(20308889U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "{0}: No cache data for key. Key: '{1}'.", new object[]
				{
					this.LogPrefix(),
					entity.Key
				});
			}
			else if ((spmigrationRecord = this.MigrationCache[entity.Key]) == null)
			{
				ULS.SendTraceTag(20308890U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Null data cached. Key: '{1}'.", new object[]
				{
					this.LogPrefix(),
					entity.Key
				});
			}
			else if (!spmigrationRecord.IncludesKey)
			{
				ULS.SendTraceTag(20308891U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Cached data does not have key information. Key: '{1}'.", new object[]
				{
					this.LogPrefix(),
					entity.Key
				});
			}
			else
			{
				entity.MigratedName = spmigrationRecord.MigratedName;
				entity.MigratedKey = spmigrationRecord.MigratedKey;
				if (!SPPrincipalMigrator.AuthZenMigrationClaimsTitleUpdateKillSwitchEnabled() && !string.IsNullOrWhiteSpace(spmigrationRecord.MigratedTitle))
				{
					entity.MigratedTitle = spmigrationRecord.MigratedTitle;
				}
				if (!SPPrincipalMigrator.AuthZenMigrationMappingForEmailKillSwitchEnabled() && !string.IsNullOrWhiteSpace(spmigrationRecord.MigratedEmail))
				{
					entity.MigratedEmail = spmigrationRecord.MigratedEmail;
				}
				flag = true;
				ULS.SendTraceTag(20308892U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "{0}: Found cache data. {1}", new object[]
				{
					this.LogPrefix(),
					entity.LogString()
				});
			}
			return flag;
		}

		// Token: 0x06012D8B RID: 77195 RVA: 0x0073C8D4 File Offset: 0x0073AAD4
		private SPMigrateEntityCallbackResult GetEntityMigrationDataFromCallback(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			this.LogAndThrowOnInvalid(TaggingUtilities.ReserveTag(20308893U), "context", context);
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20308894U), ULSCat.msoulscat_WSS_Migrate, "entity", entity);
			SPMigrateEntityCallbackResult spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
			try
			{
				ULS.SendTraceTag(20308895U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "{0}: Calling convert entity. {1}", new object[]
				{
					this.LogPrefix(),
					entity.LogString()
				});
				spmigrateEntityCallbackResult = this.MigrateEntityCallback.ConvertEntity(context, entity);
				ULS.SendTraceTag(20308896U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "{0}: Called convert entity without exception. {1}", new object[]
				{
					this.LogPrefix(),
					entity.LogString()
				});
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20308897U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Exception getting migration data for entity. {1}, Exception: '{2}'.", new object[]
				{
					this.LogPrefix(),
					entity.LogString(),
					ex
				});
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
				this.m_MigrationFailures.Add(SPWebApplicationMigrationFailure.CallbackException);
			}
			return spmigrateEntityCallbackResult;
		}

		// Token: 0x06012D8C RID: 77196 RVA: 0x0073C9E8 File Offset: 0x0073ABE8
		private SPMigrateEntityCallbackResult GetEntityMigrationDataFromOldCallback(SPMigrationEntity entity)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20308898U), ULSCat.msoulscat_WSS_Migrate, "entity", entity);
			string text = entity.Key;
			string text2 = null;
			if (entity.AuthenticationType == SPWebApplication.AuthenticationMethod.Windows)
			{
				if (string.IsNullOrEmpty(entity.Key))
				{
					ULS.ShipAssertTag(20308899U, ULSCat.msoulscat_WSS_Migrate, SPWebApplication.AuthenticationMethod.Forms == entity.AuthenticationType || SPWebApplication.AuthenticationMethod.Claims == entity.AuthenticationType, "Windows authentication should return a SID.", new object[0]);
				}
			}
			else if (SPWebApplication.AuthenticationMethod.Forms == entity.AuthenticationType || SPWebApplication.AuthenticationMethod.Claims == entity.AuthenticationType)
			{
				text = entity.Name;
			}
			try
			{
				ULS.SendTraceTag(20308928U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "{0}: Calling convert from old user. {1}", new object[]
				{
					this.LogPrefix(),
					entity.LogString()
				});
				text2 = this.m_MigrateUserCallback.ConvertFromOldUser(text, entity.AuthenticationType, entity.IsGroup);
				ULS.SendTraceTag(20308929U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "{0}: Calling convert from old user without exception. {1}", new object[]
				{
					this.LogPrefix(),
					entity.LogString()
				});
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20308930U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Exception getting migration data for user. {1} Exception: '{2}'", new object[]
				{
					this.LogPrefix(),
					entity.LogString(),
					ex
				});
				text2 = null;
				this.MigrationFailures.Add(SPWebApplicationMigrationFailure.CallbackException);
			}
			SPMigrateEntityCallbackResult spmigrateEntityCallbackResult;
			if (text2 != null && string.Equals("skipUser", text2, StringComparison.OrdinalIgnoreCase))
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.AlreadyMigrated;
			}
			else if (string.IsNullOrEmpty(text2))
			{
				ULS.SendTraceTag(20308931U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Could not get migration data for user. Check migrator for further logs. {1}", new object[]
				{
					this.LogPrefix(),
					entity.LogString()
				});
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
			}
			else
			{
				entity.MigratedName = text2;
				if (string.IsNullOrEmpty(entity.MigratedKey))
				{
					ULS.SendTraceTag(20308932U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Could not get migration key for user. {1}", new object[]
					{
						this.LogPrefix(),
						entity.LogString()
					});
					spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
				}
				else
				{
					spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
				}
			}
			return spmigrateEntityCallbackResult;
		}

		// Token: 0x06012D8D RID: 77197 RVA: 0x0073CC04 File Offset: 0x0073AE04
		private bool MigrateUserEntity(SPClaimMigrationContext context, SPUser user, SPMigrationEntity entity)
		{
			this.LogAndThrowOnInvalid(TaggingUtilities.ReserveTag(20308933U), "context", context);
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20308934U), ULSCat.msoulscat_WSS_Migrate, "user", user);
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20308935U), ULSCat.msoulscat_WSS_Migrate, "entity", entity);
			bool flag = true;
			try
			{
				this.BuildSqlRequestForEntity(context, entity);
				this.EventCounter.UserPendingCount++;
			}
			catch (Exception ex)
			{
				flag = false;
				this.EventCounter.UserFailedCount++;
				string text = SPUtility.ExceptionTraceString(ex, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected);
				ULS.SendTraceTag(20308936U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}, SPUser '{1}': Could not build SQL query for entity. {2} Exception: '{3}' at '{4}'.", new object[]
				{
					this.LogPrefix(),
					user.ID,
					entity.LogString(),
					ex,
					text
				});
			}
			return flag;
		}

		// Token: 0x06012D8E RID: 77198 RVA: 0x0073CCF8 File Offset: 0x0073AEF8
		private bool ShouldUseNewMigrationSproc(SPContentDatabase contentDatabase)
		{
			bool flag = false;
			try
			{
				if (contentDatabase == null)
				{
					ULS.SendTraceTag(20308938U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The supplied content database object is null.");
				}
				else if (!contentDatabase.SupportsSiteAdminUpdateOnUserInfoMigration)
				{
					ULS.SendTraceTag(20308939U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "The supplied content database does not have the new sproc.");
				}
				else
				{
					ULS.SendTraceTag(20308940U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Using the migration sproc that updates tp_SiteAdmin.");
					flag = true;
				}
			}
			catch (Exception ex)
			{
				flag = false;
				ULS.SendTraceTag(20308941U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "ShouldUseNewMigrationSproc failed. Exception: '{0}'.", new object[] { ex });
			}
			return flag;
		}

		// Token: 0x06012D8F RID: 77199 RVA: 0x0073CD9C File Offset: 0x0073AF9C
		private void BuildSqlRequestForEntity(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20308942U), ULSCat.msoulscat_WSS_Migrate, "context", context);
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20308943U), ULSCat.msoulscat_WSS_Migrate, "entity", entity);
			if (!entity.IsReadyToMigrate)
			{
				ULS.SendTraceTag(20308944U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is not ready to migrate.");
				throw new InvalidOperationException();
			}
			SPContentDatabase spcontentDatabase = null;
			if (!SPPrincipalMigrator.AuthZenMigrationClaimsTitleUpdateKillSwitchEnabled())
			{
				if (context.Site == null || null == context.Site.ContentDatabase)
				{
					ULS.SendTraceTag(20308945U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "ContentDatabase is null.");
					throw new InvalidOperationException();
				}
				spcontentDatabase = context.Site.ContentDatabase;
			}
			string text = this.SqlBatchCommand.CommandText.Length.ToString(CultureInfo.InvariantCulture);
			if (this.ShouldUseNewMigrationSproc(this.ContentDatabase))
			{
				SqlCommand sqlBatchCommand = this.SqlBatchCommand;
				sqlBatchCommand.CommandText = sqlBatchCommand.CommandText + "exec proc_SecMigrateUser2 @siteID" + text;
			}
			else
			{
				SqlCommand sqlBatchCommand2 = this.SqlBatchCommand;
				sqlBatchCommand2.CommandText = sqlBatchCommand2.CommandText + "exec proc_SecMigrateUser @siteID" + text;
			}
			this.SqlBatchCommand.Parameters.AddWithValue("@siteID" + text, this.m_Site.ID);
			SqlCommand sqlBatchCommand3 = this.SqlBatchCommand;
			sqlBatchCommand3.CommandText = sqlBatchCommand3.CommandText + ", @oldLogin" + text;
			this.SqlBatchCommand.Parameters.AddWithValue("@oldLogin" + text, entity.Name);
			SqlCommand sqlBatchCommand4 = this.SqlBatchCommand;
			sqlBatchCommand4.CommandText = sqlBatchCommand4.CommandText + ", @newLogin" + text;
			this.SqlBatchCommand.Parameters.AddWithValue("@newLogin" + text, entity.MigratedName);
			SqlCommand sqlBatchCommand5 = this.SqlBatchCommand;
			sqlBatchCommand5.CommandText = sqlBatchCommand5.CommandText + ", @newSid" + text;
			this.SqlBatchCommand.Parameters.AddWithValue("@newSid" + text, entity.MigratedKeyBytes);
			SqlCommand sqlBatchCommand6 = this.SqlBatchCommand;
			sqlBatchCommand6.CommandText = sqlBatchCommand6.CommandText + ", @isWindowsAuth" + text;
			this.SqlBatchCommand.Parameters.AddWithValue("@isWindowsAuth" + text, SPUtility.IsWindowsAuthenticationModeLoginName(entity.MigratedName));
			SqlCommand sqlBatchCommand7 = this.SqlBatchCommand;
			sqlBatchCommand7.CommandText = sqlBatchCommand7.CommandText + ", @userinfoID" + text;
			this.SqlBatchCommand.Parameters.AddWithValue("@userinfoID" + text, this.m_UserInfoList.ID);
			SqlCommand sqlBatchCommand8 = this.SqlBatchCommand;
			sqlBatchCommand8.CommandText = sqlBatchCommand8.CommandText + ", @loginColName" + text;
			this.SqlBatchCommand.Parameters.AddWithValue("@loginColName" + text, this.m_UserInfoListLoginColumnName);
			SqlCommand sqlBatchCommand9 = this.SqlBatchCommand;
			sqlBatchCommand9.CommandText = sqlBatchCommand9.CommandText + ", @deletedColName" + text;
			this.SqlBatchCommand.Parameters.AddWithValue("@deletedColName" + text, this.m_UserInfoListDeleteColumnName);
			if (!SPPrincipalMigrator.AuthZenMigrationMappingForEmailKillSwitchEnabled())
			{
				if (this.ShouldUseMigrationSprocForTitleUpdate(spcontentDatabase))
				{
					this.BuildSqlRequestForClaimsTitleUpdate(text, entity);
					if (this.ShouldUseMigrationSprocForEmailUpdate(spcontentDatabase))
					{
						if (this.SqlBatchCommand.Parameters.Contains("@titleColumnName" + text))
						{
							this.BuildSqlRequestForEmailUpdate(text, entity);
						}
						else
						{
							ULS.SendTraceTag(22131093U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "@titleColumnName doesn't exist, so skip building sql for Email update.");
						}
					}
				}
			}
			else if (!SPPrincipalMigrator.AuthZenMigrationClaimsTitleUpdateKillSwitchEnabled())
			{
				if (spcontentDatabase.SupportsMigrationClaimsTitleUpdate)
				{
					if (!string.IsNullOrWhiteSpace(this.m_UserInfoListTitleColumnName) && !string.IsNullOrWhiteSpace(entity.MigratedTitle))
					{
						ULS.SendTraceTag(20308946U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Start building SQL request for udpating claims title.");
						this.BuildSqlRequestForClaimsTitleUpdate(text, entity);
					}
					else
					{
						ULS.SendTraceTag(20308947U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Claims title couldn't be found, Skip building SQL rquest for it.");
					}
				}
				else
				{
					ULS.SendTraceTag(20308948U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "ContentDB isn't updated, migrating 'Title' in UserInfo Table and UserInfo List is not supported.");
				}
			}
			SqlCommand sqlBatchCommand10 = this.SqlBatchCommand;
			sqlBatchCommand10.CommandText += ";\n";
		}

		// Token: 0x06012D90 RID: 77200 RVA: 0x0073D1A0 File Offset: 0x0073B3A0
		private bool ShouldUseMigrationSprocForEmailUpdate(SPContentDatabase contentDatabase)
		{
			bool flag = false;
			try
			{
				if (contentDatabase == null)
				{
					ULS.SendTraceTag(22131094U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The supplied content database object is null.");
				}
				else if (!contentDatabase.SupportsMigrationIdentityMappingEmail)
				{
					ULS.SendTraceTag(22131095U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "The supplied content database does not have the new sproc.");
				}
				else if (SPPrincipalMigrator.AuthZenMigrationMappingForEmailKillSwitchEnabled())
				{
					ULS.SendTraceTag(22131096U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "AuthZenMigrationMappingForEmailKillSwitchEnabled is enabled. ShouldUseMigrationSprocForEmailUpdate returns false.");
				}
				else
				{
					ULS.SendTraceTag(22131097U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Using the migration sproc that updates tp_Email.");
					flag = true;
				}
			}
			catch (Exception ex)
			{
				flag = false;
				ULS.SendTraceTag(22131098U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "ShouldUseMigrationSprocForEmailUpdate failed. Exception: '{0}'.", new object[] { ex });
			}
			return flag;
		}

		// Token: 0x06012D91 RID: 77201 RVA: 0x0073D264 File Offset: 0x0073B464
		private void BuildSqlRequestForEmailUpdate(string paramSuffix, SPMigrationEntity entity)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(22131099U), ULSCat.msoulscat_WSS_Migrate, "paramSuffix", paramSuffix);
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(22131100U), ULSCat.msoulscat_WSS_Migrate, "entity", entity);
			if (string.IsNullOrWhiteSpace(this.m_UserInfoListEmailColumnName))
			{
				ULS.SendTraceTag(22131101U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "EmailColumnName couldn't be found, Skip building SQL rquest for it.'{0}'. '{1}'", new object[]
				{
					string.IsNullOrWhiteSpace(this.m_UserInfoListEmailColumnName),
					string.IsNullOrWhiteSpace(entity.MigratedEmail)
				});
				return;
			}
			ULS.SendTraceTag(22131102U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Building SQL commands for @newEmail. @newEmail: '{0}'.", new object[] { entity.MigratedEmail });
			SqlCommand sqlBatchCommand = this.SqlBatchCommand;
			sqlBatchCommand.CommandText = sqlBatchCommand.CommandText + ", @newEmail" + paramSuffix;
			this.SqlBatchCommand.Parameters.Add("@newEmail" + paramSuffix, SqlDbType.NVarChar);
			if (!string.IsNullOrEmpty(entity.MigratedEmail))
			{
				this.SqlBatchCommand.Parameters["@newEmail" + paramSuffix].Value = entity.MigratedEmail;
			}
			else
			{
				this.SqlBatchCommand.Parameters["@newEmail" + paramSuffix].Value = DBNull.Value;
			}
			ULS.SendTraceTag(22131103U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Building SQL commands for @emailColumnName. @emailColumnName: '{0}'.", new object[] { this.m_UserInfoListEmailColumnName });
			SqlCommand sqlBatchCommand2 = this.SqlBatchCommand;
			sqlBatchCommand2.CommandText = sqlBatchCommand2.CommandText + ", @emailColumnName" + paramSuffix;
			this.SqlBatchCommand.Parameters.AddWithValue("@emailColumnName" + paramSuffix, this.m_UserInfoListEmailColumnName);
		}

		// Token: 0x06012D92 RID: 77202 RVA: 0x0073D418 File Offset: 0x0073B618
		private bool ShouldUseMigrationSprocForTitleUpdate(SPContentDatabase contentDatabase)
		{
			bool flag = false;
			try
			{
				if (contentDatabase == null)
				{
					ULS.SendTraceTag(22131104U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The supplied content database object is null.");
				}
				else if (!contentDatabase.SupportsMigrationClaimsTitleUpdate)
				{
					ULS.SendTraceTag(22131105U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "The supplied content database does not have the new sproc.");
				}
				else if (SPPrincipalMigrator.AuthZenMigrationClaimsTitleUpdateKillSwitchEnabled())
				{
					ULS.SendTraceTag(22131106U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "AuthZenMigrationClaimsTitleUpdateKillSwitchEnabled is enabled. AuthZenMigrationClaimsTitleUpdateKillSwitchEnabled returns false.");
				}
				else
				{
					ULS.SendTraceTag(22131107U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Using the migration sproc that updates tp_Email.");
					flag = true;
				}
			}
			catch (Exception ex)
			{
				flag = false;
				ULS.SendTraceTag(22131136U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "ShouldUseMigrationSprocForTitleUpdate failed. Exception: '{0}'.", new object[] { ex });
			}
			return flag;
		}

		// Token: 0x06012D93 RID: 77203 RVA: 0x0073D4DC File Offset: 0x0073B6DC
		private void BuildSqlRequestForClaimsTitleUpdate(string paramSuffix, SPMigrationEntity entity)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20308949U), ULSCat.msoulscat_WSS_Migrate, "paramSuffix", paramSuffix);
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20308950U), ULSCat.msoulscat_WSS_Migrate, "entity", entity);
			if (!SPPrincipalMigrator.AuthZenMigrationMappingForEmailKillSwitchEnabled())
			{
				if (string.IsNullOrWhiteSpace(this.m_UserInfoListTitleColumnName))
				{
					ULS.SendTraceTag(22131137U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Claims title column name couldn't be found, Skip building SQL rquest for it.'{0}'. '{1}'", new object[]
					{
						string.IsNullOrWhiteSpace(this.m_UserInfoListTitleColumnName),
						string.IsNullOrWhiteSpace(entity.MigratedTitle)
					});
					return;
				}
			}
			else if (string.IsNullOrWhiteSpace(this.m_UserInfoListTitleColumnName) || string.IsNullOrWhiteSpace(entity.MigratedTitle))
			{
				ULS.SendTraceTag(20308951U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Claims title couldn't be found, Skip building SQL rquest for it.'{0}'. '{1}'", new object[]
				{
					string.IsNullOrWhiteSpace(this.m_UserInfoListTitleColumnName),
					string.IsNullOrWhiteSpace(entity.MigratedTitle)
				});
				return;
			}
			Guid empty = Guid.Empty;
			ULS.SendTraceTag(20308952U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Building SQL commands for @oldSid. @oldSid: '{0}'.", new object[] { entity.OldKeyBytes });
			SqlCommand sqlBatchCommand = this.SqlBatchCommand;
			sqlBatchCommand.CommandText = sqlBatchCommand.CommandText + ", @oldSid" + paramSuffix;
			this.SqlBatchCommand.Parameters.Add("@oldSid" + paramSuffix, SqlDbType.VarBinary);
			if (entity.OldKeyBytes != null)
			{
				this.SqlBatchCommand.Parameters["@oldSid" + paramSuffix].Value = entity.OldKeyBytes;
			}
			else
			{
				this.SqlBatchCommand.Parameters["@oldSid" + paramSuffix].Value = DBNull.Value;
			}
			ULS.SendTraceTag(20308953U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Building SQL commands for @requestGuid. @requestGuid: '{0}'.", new object[] { (empty == Guid.Empty) ? new Guid?(empty) : null });
			SqlCommand sqlBatchCommand2 = this.SqlBatchCommand;
			sqlBatchCommand2.CommandText = sqlBatchCommand2.CommandText + ", @requestGuid" + paramSuffix;
			this.SqlBatchCommand.Parameters.Add("@requestGuid" + paramSuffix, SqlDbType.UniqueIdentifier);
			if (Guid.Empty != empty)
			{
				this.SqlBatchCommand.Parameters["@requestGuid" + paramSuffix].Value = empty;
			}
			else
			{
				this.SqlBatchCommand.Parameters["@requestGuid" + paramSuffix].Value = DBNull.Value;
			}
			ULS.SendTraceTag(20308954U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Building SQL commands for @newTitle. @newTitle: '{0}'.", new object[] { entity.MigratedTitle });
			SqlCommand sqlBatchCommand3 = this.SqlBatchCommand;
			sqlBatchCommand3.CommandText = sqlBatchCommand3.CommandText + ", @newTitle" + paramSuffix;
			if (!SPPrincipalMigrator.AuthZenMigrationMappingForEmailKillSwitchEnabled())
			{
				this.SqlBatchCommand.Parameters.Add("@newTitle" + paramSuffix, SqlDbType.NVarChar);
				if (!string.IsNullOrEmpty(entity.MigratedTitle))
				{
					this.SqlBatchCommand.Parameters["@newTitle" + paramSuffix].Value = entity.MigratedTitle;
				}
				else
				{
					this.SqlBatchCommand.Parameters["@newTitle" + paramSuffix].Value = DBNull.Value;
				}
			}
			else
			{
				this.SqlBatchCommand.Parameters.AddWithValue("@newTitle" + paramSuffix, entity.MigratedTitle);
			}
			ULS.SendTraceTag(20308955U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Building SQL commands for @titleColumnName. @titleColumnName: '{0}'.", new object[] { this.m_UserInfoListTitleColumnName });
			SqlCommand sqlBatchCommand4 = this.SqlBatchCommand;
			sqlBatchCommand4.CommandText = sqlBatchCommand4.CommandText + ", @titleColumnName" + paramSuffix;
			this.SqlBatchCommand.Parameters.AddWithValue("@titleColumnName" + paramSuffix, this.m_UserInfoListTitleColumnName);
		}

		// Token: 0x06012D94 RID: 77204 RVA: 0x0073D8C4 File Offset: 0x0073BAC4
		private bool ExecuteSqlRequestIfNeeded()
		{
			bool flag = false;
			bool flag2 = false;
			if (this.SqlBatchCommand == null)
			{
				ULS.SendTraceTag(20308956U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Missing SQL update query.", new object[] { this.LogPrefix() });
				flag = false;
			}
			else if (!string.IsNullOrEmpty(this.SqlBatchCommand.CommandText) && this.m_SqlBatchCommandTextThreshhold < this.SqlBatchCommand.CommandText.Length)
			{
				ULS.SendTraceTag(20308957U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "{0}: Executing SQL update query early because its command text is now length '{1}'.", new object[]
				{
					this.LogPrefix(),
					this.SqlBatchCommand.CommandText.Length
				});
				flag2 = true;
			}
			else if (this.m_SqlBatchParamCountThreshhold < this.SqlBatchCommand.Parameters.Count)
			{
				ULS.SendTraceTag(20308958U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "{0}: Executing SQL update query early because its parameter count is now '{1}'.", new object[]
				{
					this.LogPrefix(),
					this.SqlBatchCommand.Parameters.Count
				});
				flag2 = true;
			}
			else
			{
				ULS.SendTraceTag(20308959U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "{0}: No need to execure the SQL update query.", new object[] { this.LogPrefix() });
				flag = true;
			}
			if (flag2)
			{
				flag = this.ExecuteSqlRequest();
			}
			return flag;
		}

		// Token: 0x06012D95 RID: 77205 RVA: 0x0073DA11 File Offset: 0x0073BC11
		private bool PostUserMigrationEvent(bool userMigrationResult, SPMigrateEntityCallbackResult migrationResult)
		{
			this.ExecuteSqlRequestIfNeeded();
			return userMigrationResult;
		}

		// Token: 0x06012D96 RID: 77206 RVA: 0x0073DA1C File Offset: 0x0073BC1C
		private bool LogUserMigrationResult(SPClaimMigrationContext context, SPUser user, SPMigrationEntity entity, SPMigrateEntityCallbackResult migrationResult)
		{
			this.LogAndThrowOnInvalid(TaggingUtilities.ReserveTag(20308960U), "context", context);
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20308961U), ULSCat.msoulscat_WSS_Migrate, "user", user);
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20308962U), ULSCat.msoulscat_WSS_Migrate, "entity", entity);
			if (migrationResult == SPMigrateEntityCallbackResult.Failure)
			{
				ULS.SendTraceTag(20308963U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}, SPUser '{1}': Could not get migration data for entity so SKIPPING. Check migrator for further logs. {2}", new object[]
				{
					this.LogPrefix(),
					user.ID,
					entity.LogString()
				});
				this.EventCounter.UserFailedCount++;
				this.LogEntityResult(context, entity, migrationResult);
				return false;
			}
			if (SPMigrateEntityCallbackResult.FailureInvalidContext == migrationResult)
			{
				ULS.SendTraceTag(20308992U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Context for migration was marked as invalid. Check migrator for further logs. {1}", new object[]
				{
					this.LogPrefix(),
					entity.LogString()
				});
				this.EventCounter.UserFailedCount++;
				this.LogEntityResult(context, entity, migrationResult);
				return false;
			}
			if (SPMigrateEntityCallbackResult.FailureCorruptEntityData == migrationResult)
			{
				ULS.SendTraceTag(20308993U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: User was marked as corrupt Check migrator for further logs. {1}", new object[]
				{
					this.LogPrefix(),
					entity.LogString()
				});
				this.EventCounter.UserFailedCount++;
				this.LogEntityResult(context, entity, migrationResult);
				return false;
			}
			if (SPMigrateEntityCallbackResult.UnmigratedNotInSourceFormat == migrationResult)
			{
				ULS.SendTraceTag(20308994U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}, SPUser '{1}': Entity was not in source format so can't migrate. Check migrator for further logs. {2}", new object[]
				{
					this.LogPrefix(),
					user.ID,
					entity.LogString()
				});
				this.EventCounter.UserNotInSourceFormatCount++;
				this.LogEntityResult(context, entity, migrationResult);
				return true;
			}
			if (SPMigrateEntityCallbackResult.UnmigratedUnhandledEntityData == migrationResult)
			{
				ULS.SendTraceTag(20308995U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}: Entity is marked unmigrated as the enity data was unhandled. {1}", new object[]
				{
					this.LogPrefix(),
					entity.LogString()
				});
				this.EventCounter.UserUnhandledCount++;
				this.LogEntityResult(context, entity, migrationResult);
				return true;
			}
			if (SPMigrateEntityCallbackResult.UnmigratedIgnored == migrationResult)
			{
				ULS.SendTraceTag(20308996U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "{0}: Entity is marked unmigrated as the enity data was ignored. {1}", new object[]
				{
					this.LogPrefix(),
					entity.LogString()
				});
				this.EventCounter.UserIgnoredCount++;
				this.LogEntityResult(context, entity, migrationResult);
				return true;
			}
			if (SPMigrateEntityCallbackResult.Skipped == migrationResult)
			{
				ULS.SendTraceTag(20308997U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "{0}, SPUser '{1}': Entity is marked as to be skipped so SKIPPING. {2}", new object[]
				{
					this.LogPrefix(),
					user.ID,
					entity.LogString()
				});
				this.EventCounter.UserSkipped++;
				this.LogEntityResult(context, entity, migrationResult);
				return true;
			}
			if (SPMigrateEntityCallbackResult.AlreadyMigrated == migrationResult)
			{
				ULS.SendTraceTag(20308998U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "{0}, SPUser '{1}': Entity is already in proper state so skipping. {2}", new object[]
				{
					this.LogPrefix(),
					user.ID,
					entity.LogString()
				});
				this.EventCounter.UserAlreadyMigrated++;
				this.LogEntityResult(context, entity, migrationResult);
				return true;
			}
			if (251 < entity.MigratedName.Length)
			{
				ULS.SendTraceTag(20309002U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}, SPUser '{1}': New name for entity is too long to use so SKIPPING. {2}", new object[]
				{
					this.LogPrefix(),
					user.ID,
					entity.LogString()
				});
				this.EventCounter.UserFailedCount++;
				this.LogEntityResult(context, entity, SPMigrateEntityCallbackResult.Failure);
				return false;
			}
			if (SPMigrateEntityCallbackResult.Success == migrationResult)
			{
				return true;
			}
			ULS.SendTraceTag(20309003U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}, SPUser '{1}': Unknown status. Status: '{2}', {3}", new object[]
			{
				this.LogPrefix(),
				user.ID,
				migrationResult,
				entity.LogString()
			});
			this.EventCounter.UserFailedCount++;
			this.LogEntityResult(context, entity, migrationResult);
			return false;
		}

		// Token: 0x06012D97 RID: 77207 RVA: 0x0073DE44 File Offset: 0x0073C044
		private void LogTenantUadpNotFound(SPClaimMigrationContext context)
		{
			try
			{
				if (context == null)
				{
					ULS.SendTraceTag(35452577U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "LogTenantUadpNotFound receives a null context.");
				}
				else if (context.Site == null)
				{
					ULS.SendTraceTag(35452578U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "LogTenantUadpNotFound receives a context with a null SPSite.");
				}
				else if (context.Site.SafeSubScriptionId == Guid.Empty)
				{
					ULS.SendTraceTag(35452579U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "LogTenantUadpNotFound receives a context with an SPSite that has the empty GUID as its site subscription ID.");
				}
				else
				{
					Guid safeSubScriptionId = context.Site.SafeSubScriptionId;
					if (this.m_InaccessibleTenants.Add(safeSubScriptionId))
					{
						ULS.SendTraceTag(35452608U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "LogTenantUadpNotFound logs a site subscription ID for a tenant missing UADP. ID: '{0}'.", new object[] { safeSubScriptionId.ToString() });
					}
					else
					{
						ULS.SendTraceTag(35452609U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "LogTenantUadpNotFound skips a site subscription ID for which this error has already been logged. ID: '{0}'.", new object[] { safeSubScriptionId.ToString() });
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(35452610U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "LogTenantUadpNotFound fails. Exception: '{0}'.", new object[] { ex });
			}
		}

		// Token: 0x06012D98 RID: 77208 RVA: 0x0073DF74 File Offset: 0x0073C174
		private void LogAndThrowOnInvalid(uint id, string name, SPClaimMigrationContext value)
		{
			SPArgumentHelper.LogAndThrowOnNull(id, ULSCat.msoulscat_WSS_Migrate, name, value);
			if (null == value.WebApplication)
			{
				ULS.SendTraceTag(id, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The argument's WebApplication property is null.");
				throw new ArgumentOutOfRangeException(name);
			}
			if (value.WebApplication.Id != this.m_WebApplication.Id)
			{
				ULS.SendTraceTag(id, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The argument's WebApplication property does not match this web application. Argument WebApplication: '{0}', Initialized WebApplication: '{1}'.", new object[]
				{
					value.WebApplication.Id,
					this.m_WebApplication.Id
				});
				throw new ArgumentException(name);
			}
		}

		// Token: 0x06012D99 RID: 77209 RVA: 0x0073E01C File Offset: 0x0073C21C
		private string LogPrefixForSecurityPolicyMigration(string zoneName, SPPolicy policy)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (null != this.WebApplication)
			{
				stringBuilder.AppendFormat("SPWebApplication '{0}'", this.WebApplication.Id);
			}
			if (!string.IsNullOrEmpty(zoneName))
			{
				stringBuilder.AppendFormat(",  SPUrlZone '{0}'", zoneName);
			}
			if (policy != null)
			{
				stringBuilder.AppendFormat(", SPPolicy '{0}'", policy.Id);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06012D9A RID: 77210 RVA: 0x0073E08C File Offset: 0x0073C28C
		private SPMigrateEntityCallbackResult MigrateEntityForSecurityPolicy(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			if (context == null)
			{
				ULS.SendTraceTag(20309004U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
				throw new ArgumentNullException("context");
			}
			if (null == context.WebApplication)
			{
				ULS.SendTraceTag(20309005U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context's WebApplication property is null.");
				throw new ArgumentException(null, "context");
			}
			if (context.WebApplication.Id != this.WebApplication.Id)
			{
				ULS.SendTraceTag(20309006U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context's WebApplication property does not match this web application. Context WebApplication: '{0}', Initialized WebApplication: '{1}'.", new object[]
				{
					context.WebApplication.Id,
					this.WebApplication.Id
				});
				throw new ArgumentException(null, "context");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(20309007U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			bool flag = false;
			SPMigrateEntityCallbackResult spmigrateEntityCallbackResult;
			if (this.GetEntityMigrationDataFromCache(entity))
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
				flag = true;
			}
			else if (this.m_MigrateUserCallback != null)
			{
				spmigrateEntityCallbackResult = this.GetEntityMigrationDataFromOldCallback(entity);
			}
			else if (this.MigrateEntityCallback != null)
			{
				spmigrateEntityCallbackResult = this.GetEntityMigrationDataFromCallback(context, entity);
			}
			else
			{
				ULS.SendTraceTag(20309008U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Configuration error. No migrator configured.", new object[] { this.LogPrefix() });
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
			}
			if (SPMigrateEntityCallbackResult.Success == spmigrateEntityCallbackResult && entity.IsAlreadyMigrated)
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.AlreadyMigrated;
			}
			else if (SPMigrateEntityCallbackResult.Success == spmigrateEntityCallbackResult)
			{
				if (string.IsNullOrEmpty(entity.MigratedKey))
				{
					ULS.SendTraceTag(20309009U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Couldn't find new key for entity. {1}.", new object[]
					{
						this.LogPrefix(),
						entity.LogString()
					});
					spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
				}
				else if (entity.MigratedKeyBytes == null)
				{
					ULS.SendTraceTag(20309010U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Couldn't find new key bytes for entity. {1}.", new object[]
					{
						this.LogPrefix(),
						entity.LogString()
					});
					spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
				}
				else if (!flag)
				{
					this.CacheEntityMigrationData(entity);
				}
			}
			return spmigrateEntityCallbackResult;
		}

		// Token: 0x06012D9B RID: 77211 RVA: 0x0073E28C File Offset: 0x0073C48C
		private bool MigrateSecurityPolicies()
		{
			bool flag = true;
			bool flag2 = false;
			bool flag3 = false;
			foreach (KeyValuePair<int, SPPolicyCollection> keyValuePair in this.WebApplication.m_SecurityPolicies)
			{
				string zoneName = this.WebApplication.GetZoneName((SPUrlZone)keyValuePair.Key);
				if (!this.MigrateSecurityPolicyCollection(zoneName, keyValuePair.Value, out flag3))
				{
					flag = false;
				}
				flag2 = flag2 || flag3;
			}
			if (flag2)
			{
				this.WebApplication.Update();
			}
			return flag;
		}

		// Token: 0x06012D9C RID: 77212 RVA: 0x0073E320 File Offset: 0x0073C520
		private bool MigrateSecurityPolicy(string zoneName, SPPolicyCollection policyCollection, SPPolicy policy, out bool updatedPolicyCollection)
		{
			if (string.IsNullOrEmpty(zoneName))
			{
				ULS.SendTraceTag(20309011U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The zoneName is null or empty.");
				throw new ArgumentNullException("zoneName");
			}
			if (policyCollection == null)
			{
				ULS.SendTraceTag(20309012U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The policyCollection is null.");
				throw new ArgumentNullException("policyCollection");
			}
			if (policy == null)
			{
				ULS.SendTraceTag(20309013U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The policy is null.");
				throw new ArgumentNullException("policy");
			}
			ULS.SendTraceTag(20309014U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}: Starting migration of policy.", new object[] { this.LogPrefixForSecurityPolicyMigration(zoneName, policy) });
			SPMigrationEntity spmigrationEntity = new SPMigrationEntity(policy);
			updatedPolicyCollection = false;
			SPClaimMigrationContext spclaimMigrationContext = new SPClaimMigrationContext(this.WebApplication);
			SPMigrateEntityCallbackResult spmigrateEntityCallbackResult = this.MigrateEntityForSecurityPolicy(spclaimMigrationContext, spmigrationEntity);
			if (spmigrateEntityCallbackResult == SPMigrateEntityCallbackResult.Failure)
			{
				ULS.SendTraceTag(20309015U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Could not get migration data for entity so SKIPPING. Check migrator for further logs. {1}", new object[]
				{
					this.LogPrefixForSecurityPolicyMigration(zoneName, policy),
					spmigrationEntity.LogString()
				});
				this.EventCounter.UserFailedCount++;
				return false;
			}
			if (SPMigrateEntityCallbackResult.FailureInvalidContext == spmigrateEntityCallbackResult)
			{
				ULS.SendTraceTag(20309016U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Context for migration was marked as invalid. Check migrator for further logs. {1}", new object[]
				{
					this.LogPrefixForSecurityPolicyMigration(zoneName, policy),
					spmigrationEntity.LogString()
				});
				this.EventCounter.UserFailedCount++;
				this.LogEntityResult(null, spmigrationEntity, spmigrateEntityCallbackResult);
				return false;
			}
			if (SPMigrateEntityCallbackResult.FailureCorruptEntityData == spmigrateEntityCallbackResult)
			{
				ULS.SendTraceTag(20309017U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: User was marked as corrupt Check migrator for further logs. {1}", new object[]
				{
					this.LogPrefixForSecurityPolicyMigration(zoneName, policy),
					spmigrationEntity.LogString()
				});
				this.EventCounter.UserFailedCount++;
				this.LogEntityResult(null, spmigrationEntity, spmigrateEntityCallbackResult);
				return false;
			}
			if (SPMigrateEntityCallbackResult.UnmigratedNotInSourceFormat == spmigrateEntityCallbackResult)
			{
				ULS.SendTraceTag(20309018U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}: Entity was not in source format so can't migrate. Check migrator for further logs. {1}", new object[]
				{
					this.LogPrefixForSecurityPolicyMigration(zoneName, policy),
					spmigrationEntity.LogString()
				});
				this.EventCounter.UserNotInSourceFormatCount++;
				this.LogEntityResult(null, spmigrationEntity, spmigrateEntityCallbackResult);
				return true;
			}
			if (SPMigrateEntityCallbackResult.UnmigratedUnhandledEntityData == spmigrateEntityCallbackResult)
			{
				ULS.SendTraceTag(20309019U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}: Entity is marked unmigrated as the enity data was unhandled. {1}", new object[]
				{
					this.LogPrefixForSecurityPolicyMigration(zoneName, policy),
					spmigrationEntity.LogString()
				});
				this.EventCounter.UserUnhandledCount++;
				this.LogEntityResult(null, spmigrationEntity, spmigrateEntityCallbackResult);
				return true;
			}
			if (SPMigrateEntityCallbackResult.UnmigratedIgnored == spmigrateEntityCallbackResult)
			{
				ULS.SendTraceTag(20309020U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}: Entity is marked unmigrated as the enity data was ignored. {1}", new object[]
				{
					this.LogPrefixForSecurityPolicyMigration(zoneName, policy),
					spmigrationEntity.LogString()
				});
				this.EventCounter.UserIgnoredCount++;
				this.LogEntityResult(null, spmigrationEntity, spmigrateEntityCallbackResult);
				return true;
			}
			if (SPMigrateEntityCallbackResult.Skipped == spmigrateEntityCallbackResult)
			{
				ULS.SendTraceTag(20309021U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "{0}: Entity is marked as to be skipped so SKIPPING. {1}", new object[]
				{
					this.LogPrefixForSecurityPolicyMigration(zoneName, policy),
					spmigrationEntity.LogString()
				});
				this.EventCounter.UserSkipped++;
				this.LogEntityResult(null, spmigrationEntity, spmigrateEntityCallbackResult);
				return true;
			}
			if (SPMigrateEntityCallbackResult.AlreadyMigrated == spmigrateEntityCallbackResult)
			{
				ULS.SendTraceTag(20309022U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "{0}: Entity is already in proper state so skipping. {1}", new object[]
				{
					this.LogPrefixForSecurityPolicyMigration(zoneName, policy),
					spmigrationEntity.LogString()
				});
				this.EventCounter.UserAlreadyMigrated++;
				this.LogEntityResult(null, spmigrationEntity, spmigrateEntityCallbackResult);
				return true;
			}
			if (251 < spmigrationEntity.MigratedName.Length)
			{
				ULS.SendTraceTag(20309026U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: New name for entity is too long to use so SKIPPING. {1}", new object[]
				{
					this.LogPrefixForSecurityPolicyMigration(zoneName, policy),
					spmigrationEntity.LogString()
				});
				this.EventCounter.UserFailedCount++;
				this.LogEntityResult(null, spmigrationEntity, SPMigrateEntityCallbackResult.Failure);
				return false;
			}
			if (SPMigrateEntityCallbackResult.Success != spmigrateEntityCallbackResult)
			{
				ULS.SendTraceTag(20309027U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Unknown status. {1}", new object[]
				{
					this.LogPrefixForSecurityPolicyMigration(zoneName, policy),
					spmigrationEntity.LogString()
				});
				this.EventCounter.UserFailedCount++;
				this.LogEntityResult(null, spmigrationEntity, spmigrateEntityCallbackResult);
				return false;
			}
			bool flag = true;
			if (policyCollection[spmigrationEntity.MigratedName] != null)
			{
				policyCollection.Remove(spmigrationEntity.MigratedName);
			}
			if (!policy.MigrateUser(spmigrationEntity.MigratedName, spmigrationEntity.MigratedKeyBytes))
			{
				ULS.SendTraceTag(20309056U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Failure to migrate policy. {1}.", new object[]
				{
					this.LogPrefixForSecurityPolicyMigration(zoneName, policy),
					spmigrationEntity.LogString()
				});
				flag = false;
			}
			else
			{
				updatedPolicyCollection = true;
			}
			ULS.SendTraceTag(20309057U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}: End migration of policy.", new object[] { this.LogPrefixForSecurityPolicyMigration(zoneName, policy) });
			return flag;
		}

		// Token: 0x06012D9D RID: 77213 RVA: 0x0073E7FC File Offset: 0x0073C9FC
		private bool MigrateSecurityPolicyCollection(string zoneName, SPPolicyCollection policyCollection, out bool hasChanged)
		{
			bool flag = true;
			bool flag2 = false;
			string value = new SecurityIdentifier(WellKnownSidType.LocalServiceSid, null).Translate(typeof(NTAccount)).Value;
			List<SPPolicy> list = new List<SPPolicy>();
			hasChanged = false;
			foreach (object obj in policyCollection)
			{
				SPPolicy sppolicy = (SPPolicy)obj;
				list.Add(sppolicy);
			}
			foreach (SPPolicy sppolicy2 in list)
			{
				if (policyCollection.m_ZoneId != -1 || !string.Equals(sppolicy2.UserName, value, StringComparison.OrdinalIgnoreCase))
				{
					if (!this.MigrateSecurityPolicy(zoneName, policyCollection, sppolicy2, out flag2))
					{
						flag = false;
					}
					if (flag2)
					{
						hasChanged = true;
						policyCollection.UpdateDictionaries();
					}
				}
			}
			return flag;
		}

		// Token: 0x06012D9E RID: 77214 RVA: 0x0073E8F4 File Offset: 0x0073CAF4
		private bool MigrateExternalSPAclStores()
		{
			bool flag = true;
			try
			{
				IEnumerable<Guid> enumerable = null;
				if (this.m_AclStores == null || this.m_SiteSubscriptionEnumerator == null)
				{
					ULS.SendTraceTag(20829061U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "MigrateExternalSPAclStores takes no action because required components were not supplied to this migrator. Stores: '{0}', Site subscription enumerator: '{1}'.", new object[]
					{
						(this.m_AclStores == null) ? "Null" : "Present",
						(this.m_SiteSubscriptionEnumerator == null) ? "Null" : "Present"
					});
				}
				else if (!this.m_SiteSubscriptionEnumerator.TryGetSiteSubscriptionIdsToMigrate(out enumerable))
				{
					flag = false;
					ULS.SendTraceTag(20829062U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "MigrateExternalSPAclStores failed to get tenant site subscription IDs to migrate.");
				}
				else
				{
					ULS.SendTraceTag(20829063U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Migrating external SPAcl stores. Store count: '{0}'.", new object[] { this.m_AclStores.Count.ToString(CultureInfo.InvariantCulture) });
					foreach (IMigratableSPAclStore migratableSPAclStore in this.m_AclStores)
					{
						if (migratableSPAclStore == null)
						{
							ULS.SendTraceTag(20829064U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "An SPAcl store was null. This shouldn't happen but at this point it isn't actually a failure.");
						}
						else
						{
							ULS.SendTraceTag(20829065U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Migrating external SPAcl store. Name: '{0}'.", new object[] { migratableSPAclStore.GetStoreDisplayNameForLogging() });
							ICollection<Guid> collection = null;
							try
							{
								if (migratableSPAclStore.MigrateTenantScopedSPAcls(enumerable, this, out collection))
								{
									ULS.SendTraceTag(20829066U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Success migrating external SPAcl store. Name: '{0}'.", new object[] { migratableSPAclStore.GetStoreDisplayNameForLogging() });
								}
								else
								{
									flag = false;
									this.LogSPAclMigratorFailure(migratableSPAclStore, null, collection);
								}
							}
							catch (Exception ex)
							{
								flag = false;
								this.LogSPAclMigratorFailure(migratableSPAclStore, ex, collection);
							}
						}
					}
				}
			}
			catch (Exception ex2)
			{
				flag = false;
				ULS.SendTraceTag(20829067U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "MigrateExternalSPAclStores failed. Exception: '{0}'.", new object[] { ex2 });
			}
			return flag;
		}

		// Token: 0x06012D9F RID: 77215 RVA: 0x0073EB24 File Offset: 0x0073CD24
		private void LogSPAclMigratorFailure(IMigratableSPAclStore store, Exception migrationException, ICollection<Guid> failedTenants)
		{
			try
			{
				if (store == null)
				{
					ULS.SendTraceTag(20829068U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "LogSPAclMigratorFailure receives a null store. Exception: '{0}'.", new object[] { migrationException });
				}
				else
				{
					string text = string.Empty;
					if (migrationException != null)
					{
						text = migrationException.ToString();
					}
					StringBuilder stringBuilder = new StringBuilder();
					if (failedTenants != null)
					{
						foreach (Guid guid in failedTenants)
						{
							stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0},", new object[] { guid.ToString() });
						}
					}
					string text2 = string.Format(CultureInfo.InvariantCulture, "Failure migrating external SPAcl store. Name: '{0}', Tenants: '{1}', Exception: '{2}'.", new object[]
					{
						store.GetStoreDisplayNameForLogging(),
						stringBuilder.ToString(),
						text
					});
					ULS.SendTraceTag(20829069U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, text2);
					if (this.m_UserDataLogFile == null)
					{
						ULS.SendTraceTag(20829070U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "LogSPAclMigratorFailure is trying to write to user log file but the stream object is null.");
					}
					else
					{
						this.m_UserDataLogFile.WriteLine(text2);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20829071U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}, LogSPAclMigratorFailure failed. Exception: '{1}'.", new object[]
				{
					this.LogPrefix(),
					ex
				});
			}
		}

		// Token: 0x06012DA0 RID: 77216 RVA: 0x0073ECA8 File Offset: 0x0073CEA8
		private bool MigrateThirdPartyData()
		{
			bool flag = true;
			if (this.MigrationCache.Count != 0)
			{
				try
				{
					ULS.SendTraceTag(20309058U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}: Starting call to third party migrators.", new object[] { this.LogPrefix() });
					SPFarm.ThirdPartyMigrate(this.MigrationCache.Values, false);
					ULS.SendTraceTag(20309059U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}: Ended call to third party migrators.", new object[] { this.LogPrefix() });
				}
				catch (Exception ex)
				{
					flag = false;
					string text = SPUtility.ExceptionTraceString(ex, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected);
					ULS.SendTraceTag(20309060U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Calling third party migrators failed. Exception: '{1}' at '{2}'.", new object[]
					{
						this.LogPrefix(),
						ex,
						text
					});
				}
			}
			return flag;
		}

		// Token: 0x06012DA1 RID: 77217 RVA: 0x0073ED84 File Offset: 0x0073CF84
		private bool Cleanup()
		{
			bool flag = true;
			if (this.MigrationInputParameters != null && null != this.MigrationInputParameters.Account && this.MigrationInputParameters.RemoveAccountPermissionsAfter)
			{
				try
				{
					ULS.SendTraceTag(20309061U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "{0}: Removing user 'Full Control' rights.", new object[] { this.LogPrefix() });
					this.m_Policy.PolicyRoleBindings.RemoveById(this.m_PolicyRole.Id);
					if (this.m_Policy.PolicyRoleBindings.Count == 0)
					{
						this.WebApplication.Policies.Remove(this.m_Policy.UserName);
					}
					this.WebApplication.Update();
					ULS.SendTraceTag(20309062U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "{0}: User has had 'Full Control' rights removed.", new object[] { this.LogPrefix() });
				}
				catch (Exception)
				{
					flag = false;
					if (this.MigrationInputParameters.RemoveAccountPermissionsAfter)
					{
						ULS.SendTraceTag(20309063U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: User has been granted 'Full Control' rights which should have been removed but have not. Please corect this.", new object[] { this.LogPrefix() });
						this.MigrationFailures.Add(SPWebApplicationMigrationFailure.PermissionRemoveException);
					}
					throw;
				}
			}
			if (this.m_UserDataLogFile != null)
			{
				this.m_UserDataLogFile.Flush();
				this.m_UserDataLogFile.BaseStream.Dispose();
			}
			return flag;
		}

		// Token: 0x06012DA2 RID: 77218 RVA: 0x0073EEE4 File Offset: 0x0073D0E4
		private void WriteEndOfMigrationLogs(bool topLevelMigrationResult)
		{
			try
			{
				ULSTraceLevel ulstraceLevel = ULSTraceLevel.High;
				string text = string.Empty;
				if (!topLevelMigrationResult)
				{
					ulstraceLevel = ULSTraceLevel.Unexpected;
					text = " and errors were reported. Please see log for specifics";
				}
				ULS.SendTraceTag(20309064U, ULSCat.msoulscat_WSS_Migrate, ulstraceLevel, "{0}: Ended migration of web application{1}. Statistics: ContentDatabases '{2}', Site Collections '{3}', Users Succeeded '{4}', Users AlreadyMigrated '{5}', Users Failed '{6}', Users Not In Source Format: '{7}', Users Not Handled: '{8}', Users Skipped: '{9}', Users Ignored: '{10}'.", new object[]
				{
					this.LogPrefix(),
					text,
					this.EventCounter.ContentDatabaseCount,
					this.EventCounter.SPSiteCount,
					this.EventCounter.UserSucceededCount,
					this.EventCounter.UserAlreadyMigrated,
					this.EventCounter.UserFailedCount,
					this.EventCounter.UserNotInSourceFormatCount,
					this.EventCounter.UserUnhandledCount,
					this.EventCounter.UserSkipped,
					this.EventCounter.UserIgnoredCount
				});
				ULS.SendTraceTag(20309065U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}: Site statistics. Total SPSites: '{1}', Successfully migrated: '{2}', Skipped by design: '{3}', Not in content DB: '{4}', Failed: '{5}', Could not unlock (included in failure count): '{6}'.", new object[]
				{
					this.LogPrefix(),
					this.EventCounter.SPSiteCount.ToString(CultureInfo.InvariantCulture),
					this.EventCounter.SPSiteSuccess.ToString(CultureInfo.InvariantCulture),
					this.EventCounter.SPSitesSkipped.ToString(CultureInfo.InvariantCulture),
					this.EventCounter.SPSitesNotInContentDb.ToString(CultureInfo.InvariantCulture),
					this.EventCounter.SPSitesMigrationError.ToString(CultureInfo.InvariantCulture),
					this.EventCounter.SPSitesCouldNotUnlock.ToString(CultureInfo.InvariantCulture)
				});
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20309067U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "WriteEndOfMigrationLogs failed. Exception: '{0}'.", new object[] { ex });
			}
		}

		// Token: 0x06012DA3 RID: 77219 RVA: 0x0073F0E4 File Offset: 0x0073D2E4
		private void CacheEntityMigrationData(SPMigrationEntity entity)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20309068U), ULSCat.msoulscat_WSS_Migrate, "entity", entity);
			if (!entity.IsReadyToMigrate)
			{
				ULS.SendTraceTag(20309069U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Trying to cache data for entity that is not ready to migrate. {1}", new object[]
				{
					this.LogPrefix(),
					entity.LogString()
				});
				return;
			}
			if (!entity.IncludesKey)
			{
				ULS.SendTraceTag(20309070U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Trying to cache data for entity that is not ready to migrate. {1}", new object[]
				{
					this.LogPrefix(),
					entity.LogString()
				});
				return;
			}
			if (!this.MigrationCache.ContainsKey(entity.Key))
			{
				ULS.SendTraceTag(20309071U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "{0}: Caching entity data. {1}", new object[]
				{
					this.LogPrefix(),
					entity.LogString()
				});
				SPMigrationRecord spmigrationRecord = new SPMigrationRecord(entity);
				this.MigrationCache.Add(entity.Key, spmigrationRecord);
				return;
			}
			if (this.MigrationCache[entity.Key] == null)
			{
				ULS.SendTraceTag(20309072U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "{0}: Caching entity data. {1}", new object[]
				{
					this.LogPrefix(),
					entity.LogString()
				});
				SPMigrationRecord spmigrationRecord = new SPMigrationRecord(entity);
				this.MigrationCache[entity.Key] = spmigrationRecord;
				return;
			}
			ULS.SendTraceTag(20309073U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "{0}: Entity is already cached so no operation. {1}", new object[]
			{
				this.LogPrefix(),
				entity.LogString()
			});
		}

		// Token: 0x06012DA4 RID: 77220 RVA: 0x0073F27C File Offset: 0x0073D47C
		private bool ExecuteSqlRequest()
		{
			bool flag = false;
			try
			{
				ULS.SendTraceTag(20309074U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "{0}: Executing SQL update query.", new object[] { this.LogPrefix() });
				this.m_Site.ContentDatabase.SqlSession.ExecuteNonQuery(this.SqlBatchCommand);
				this.EventCounter.UserSucceededCount += this.EventCounter.UserPendingCount;
				this.EventCounter.UserPendingCount = 0;
				ULS.SendTraceTag(20309075U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "{0}: Successfully executed SQL update query.", new object[] { this.LogPrefix() });
				flag = true;
			}
			catch (Exception ex)
			{
				string text = SPUtility.ExceptionTraceString(ex, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected);
				ULS.SendTraceTag(20309076U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Execution of SQL update query failed. Exception: '{1}' at '{2}'.", new object[]
				{
					this.LogPrefix(),
					ex,
					text
				});
				this.EventCounter.UserFailedCount += this.EventCounter.UserPendingCount;
				this.EventCounter.UserPendingCount = 0;
				this.m_MigrationFailures.Add(SPWebApplicationMigrationFailure.SqlException);
				flag = false;
			}
			finally
			{
				this.SqlBatchCommand.Dispose();
				this.SqlBatchCommand = new SqlCommand();
			}
			return flag;
		}

		// Token: 0x06012DA5 RID: 77221 RVA: 0x0073F3F0 File Offset: 0x0073D5F0
		private string LogPrefix()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (null != this.WebApplication)
			{
				stringBuilder.AppendFormat("SPWebApplication '{0}'", this.WebApplication.Id);
			}
			if (null != this.ContentDatabase)
			{
				stringBuilder.AppendFormat(", SPContentDatabase '{0}'", this.ContentDatabase.Id);
			}
			if (this.Site != null)
			{
				stringBuilder.AppendFormat(", SPSite '{0}'", this.Site.ID);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06012DA6 RID: 77222 RVA: 0x0073F484 File Offset: 0x0073D684
		private void LogEntityResult(SPClaimMigrationContext context, SPMigrationEntity entity, SPMigrateEntityCallbackResult migrationResult)
		{
			if (this.m_UserDataLogFile != null)
			{
				string text = string.Empty;
				if (migrationResult != SPMigrateEntityCallbackResult.Failure)
				{
					switch (migrationResult)
					{
					case SPMigrateEntityCallbackResult.FailureInvalidContext:
						text = "InvalidContext";
						break;
					case SPMigrateEntityCallbackResult.FailureCorruptEntityData:
						text = "CorruptEntity";
						break;
					default:
						text = string.Empty;
						break;
					}
				}
				else
				{
					text = "Failure";
				}
				if (!string.IsNullOrEmpty(text))
				{
					string text2 = this.WebApplication.ToString();
					if (context != null && context.Site != null)
					{
						text2 = context.Site.ID.ToString();
					}
					this.m_UserDataLogFile.WriteLine("{0},{1},{2},{3}", new object[] { text2, entity.Name, entity.Key, text });
				}
			}
		}

		// Token: 0x0400C5C9 RID: 50633
		private static Guid s_AuthZenMigrationClaimsTitleUpdate = new Guid("1a0fa226-1de4-4a9e-8251-60682222c84c");

		// Token: 0x0400C5CA RID: 50634
		private static Guid s_AuthZenMigrationMappingForEmailKillSwitchId = new Guid("98a76375-086e-4367-a653-7c980ede8ff5");

		// Token: 0x0400C5CB RID: 50635
		private static Guid s_SkipIgnoredAces = new Guid("9BA51E04-7966-48CC-AF1F-DEA9D7ED60DE");

		// Token: 0x0400C5CC RID: 50636
		private SPContentDatabase m_ContentDatabase;

		// Token: 0x0400C5CD RID: 50637
		private SPSite m_Site;

		// Token: 0x0400C5CE RID: 50638
		private SqlCommand m_SqlBatchCommand;

		// Token: 0x0400C5CF RID: 50639
		private SPList m_UserInfoList;

		// Token: 0x0400C5D0 RID: 50640
		private string m_UserInfoListLoginColumnName;

		// Token: 0x0400C5D1 RID: 50641
		private string m_UserInfoListTitleColumnName;

		// Token: 0x0400C5D2 RID: 50642
		private string m_UserInfoListDeleteColumnName;

		// Token: 0x0400C5D3 RID: 50643
		private string m_UserInfoListEmailColumnName;

		// Token: 0x0400C5D4 RID: 50644
		private SPPrincipalMigrationEventCounter m_EventCounter;

		// Token: 0x0400C5D5 RID: 50645
		private HashSet<Guid> m_InaccessibleTenants = new HashSet<Guid>();

		// Token: 0x0400C5D6 RID: 50646
		private IMigrateEntityForWebApplicationCallback m_MigrateEntityCallback;

		// Token: 0x0400C5D7 RID: 50647
		private SPWebApplication.IMigrateUserCallback m_MigrateUserCallback;

		// Token: 0x0400C5D8 RID: 50648
		private Dictionary<string, SPMigrationRecord> m_MigrationCache;

		// Token: 0x0400C5D9 RID: 50649
		private List<SPWebApplicationMigrationFailure> m_MigrationFailures = new List<SPWebApplicationMigrationFailure>();

		// Token: 0x0400C5DA RID: 50650
		private SPMigrateEntitiesOperationParameters m_MigrationInputParameters;

		// Token: 0x0400C5DB RID: 50651
		protected SPPolicy m_Policy;

		// Token: 0x0400C5DC RID: 50652
		protected SPPolicyRole m_PolicyRole;

		// Token: 0x0400C5DD RID: 50653
		private List<SPSiteMigrationFailureEntry> m_SiteMigrationFailures = new List<SPSiteMigrationFailureEntry>();

		// Token: 0x0400C5DE RID: 50654
		private int m_SqlBatchCommandTextThreshhold = 65000;

		// Token: 0x0400C5DF RID: 50655
		private int m_SqlBatchParamCountThreshhold = 1000;

		// Token: 0x0400C5E0 RID: 50656
		private SPWebApplication m_WebApplication;

		// Token: 0x0400C5E1 RID: 50657
		protected StreamWriter m_UserDataLogFile;

		// Token: 0x0400C5E2 RID: 50658
		private ICollection<IMigratableSPAclStore> m_AclStores;

		// Token: 0x0400C5E3 RID: 50659
		private ISPContentDatabaseEnumerator m_DatabaseEnumerator;

		// Token: 0x0400C5E4 RID: 50660
		private ISPSiteEnumerator m_SiteEnumerator;

		// Token: 0x0400C5E5 RID: 50661
		private IMigrationSPSiteProcessor m_SiteProcessor;

		// Token: 0x0400C5E6 RID: 50662
		private ISPSiteSubscriptionEnumerator m_SiteSubscriptionEnumerator;

		// Token: 0x0400C5E7 RID: 50663
		private ISPUserEnumerator m_UserEnumerator;
	}
}
