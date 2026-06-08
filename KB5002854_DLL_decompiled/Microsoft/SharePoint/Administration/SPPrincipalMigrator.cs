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

namespace Microsoft.SharePoint.Administration;

internal class SPPrincipalMigrator : IDisposable, ISPAclMigrator
{
	private static Guid s_AuthZenMigrationClaimsTitleUpdate = new Guid("1a0fa226-1de4-4a9e-8251-60682222c84c");

	private static Guid s_AuthZenMigrationMappingForEmailKillSwitchId = new Guid("98a76375-086e-4367-a653-7c980ede8ff5");

	private static Guid s_SkipIgnoredAces = new Guid("9BA51E04-7966-48CC-AF1F-DEA9D7ED60DE");

	private SPContentDatabase m_ContentDatabase;

	private SPSite m_Site;

	private SqlCommand m_SqlBatchCommand;

	private SPList m_UserInfoList;

	private string m_UserInfoListLoginColumnName;

	private string m_UserInfoListTitleColumnName;

	private string m_UserInfoListDeleteColumnName;

	private string m_UserInfoListEmailColumnName;

	private SPPrincipalMigrationEventCounter m_EventCounter;

	private HashSet<Guid> m_InaccessibleTenants = new HashSet<Guid>();

	private IMigrateEntityForWebApplicationCallback m_MigrateEntityCallback;

	private SPWebApplication.IMigrateUserCallback m_MigrateUserCallback;

	private Dictionary<string, SPMigrationRecord> m_MigrationCache;

	private List<SPWebApplicationMigrationFailure> m_MigrationFailures = new List<SPWebApplicationMigrationFailure>();

	private SPMigrateEntitiesOperationParameters m_MigrationInputParameters;

	protected SPPolicy m_Policy;

	protected SPPolicyRole m_PolicyRole;

	private List<SPSiteMigrationFailureEntry> m_SiteMigrationFailures = new List<SPSiteMigrationFailureEntry>();

	private int m_SqlBatchCommandTextThreshhold = 65000;

	private int m_SqlBatchParamCountThreshhold = 1000;

	private SPWebApplication m_WebApplication;

	protected StreamWriter m_UserDataLogFile;

	private ICollection<IMigratableSPAclStore> m_AclStores;

	private ISPContentDatabaseEnumerator m_DatabaseEnumerator;

	private ISPSiteEnumerator m_SiteEnumerator;

	private IMigrationSPSiteProcessor m_SiteProcessor;

	private ISPSiteSubscriptionEnumerator m_SiteSubscriptionEnumerator;

	private ISPUserEnumerator m_UserEnumerator;

	private SPContentDatabase ContentDatabase => m_ContentDatabase;

	private SPSite Site => m_Site;

	private SqlCommand SqlBatchCommand
	{
		get
		{
			return m_SqlBatchCommand;
		}
		set
		{
			m_SqlBatchCommand = value;
		}
	}

	protected SPPrincipalMigrationEventCounter EventCounter => m_EventCounter;

	internal ICollection<Guid> InaccessibleTenants => m_InaccessibleTenants;

	protected IMigrateEntityForWebApplicationCallback MigrateEntityCallback => m_MigrateEntityCallback;

	protected SPWebApplication.IMigrateUserCallback MigrateUserCallback => m_MigrateUserCallback;

	protected Dictionary<string, SPMigrationRecord> MigrationCache
	{
		get
		{
			Dictionary<string, SPMigrationRecord> dictionary = null;
			if (!(MigrateEntityCallback is SPClaimsMigration { KeyMigrationCache: var keyMigrationCache }))
			{
				return m_MigrationCache;
			}
			return keyMigrationCache;
		}
	}

	public IList<SPWebApplicationMigrationFailure> MigrationFailures => m_MigrationFailures;

	protected SPMigrateEntitiesOperationParameters MigrationInputParameters => m_MigrationInputParameters;

	protected SPWebApplication WebApplication => m_WebApplication;

	internal static bool AuthZenMigrationClaimsTitleUpdateKillSwitchEnabled()
	{
		bool flag = false;
		try
		{
			flag = SPKillSwitch.IsActivated(s_AuthZenMigrationClaimsTitleUpdate, "11/1/2016", "SPIN_Auth_Migration");
			if (flag)
			{
				ULS.SendTraceTag(20527173u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "s_AuthZenMigrationClaimsTitleUpdate kill switch is enabled. 'Everyone Except External' claim title update is disabled.");
			}
		}
		catch (Exception ex)
		{
			flag = false;
			ULS.SendTraceTag(20527174u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "AuthZenMigrationClaimsTitleUpdateKillSwitchEnabled failed. Exception: '{0}'.", ex);
		}
		return flag;
	}

	internal static bool AuthZenMigrationMappingForEmailKillSwitchEnabled()
	{
		bool flag = false;
		try
		{
			flag = SPKillSwitch.IsActivated(s_AuthZenMigrationMappingForEmailKillSwitchId, "03/06/2017", "SPIN_Auth_OnlineToOnlineMigration");
			if (flag)
			{
				ULS.SendTraceTag(22131089u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "s_AuthZenMigrationMappingForEmailKillSwitchId kill switch is enabled. Identity mapping upgrade is disabled.");
			}
		}
		catch (Exception ex)
		{
			flag = false;
			ULS.SendTraceTag(22131090u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "AuthZenMigrationMappingForEmailKillSwitchEnabled failed. Exception: '{0}'.", ex);
		}
		return flag;
	}

	private SPPrincipalMigrator(SPWebApplication application, SPMigrateEntitiesOperationParameters parameters)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20308746u), ULSCat.msoulscat_WSS_Migrate, "application", application);
		m_WebApplication = application;
		m_Site = null;
		m_UserInfoList = null;
		m_UserInfoListLoginColumnName = null;
		m_UserInfoListTitleColumnName = null;
		m_UserInfoListDeleteColumnName = null;
		m_UserInfoListEmailColumnName = null;
		m_SqlBatchCommand = null;
		m_EventCounter = new SPPrincipalMigrationEventCounter();
		m_MigrationCache = new Dictionary<string, SPMigrationRecord>();
		if (parameters != null)
		{
			m_MigrationInputParameters = parameters;
		}
	}

	public SPPrincipalMigrator(SPWebApplication application, SPMigrateEntitiesOperationParameters parameters, SPWebApplication.IMigrateUserCallback callback)
		: this(application, parameters)
	{
		m_MigrateEntityCallback = null;
		m_MigrateUserCallback = callback;
	}

	public SPPrincipalMigrator(SPWebApplication application, SPMigrateEntitiesOperationParameters parameters, IMigrateEntityForWebApplicationCallback callback, ISPSiteEnumerator siteEnumerator)
		: this(application, parameters)
	{
		m_MigrateEntityCallback = callback;
		m_MigrateUserCallback = null;
		m_SiteEnumerator = siteEnumerator;
	}

	public SPPrincipalMigrator(SPWebApplication application, SPMigrateEntitiesOperationParameters parameters, IMigrateEntityForWebApplicationCallback callback)
		: this(application, parameters)
	{
		m_MigrateEntityCallback = callback;
		m_MigrateUserCallback = null;
	}

	internal SPPrincipalMigrator(SPWebApplication application, SPMigrateEntitiesOperationParameters parameters, IMigrateEntityForWebApplicationCallback callback, ISPSiteSubscriptionEnumerator siteSubscriptionEnumerator, ICollection<IMigratableSPAclStore> aclStores)
		: this(application, parameters, callback)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20985221u), ULSCat.msoulscat_WSS_Migrate, "siteSubscriptionEnumerator", siteSubscriptionEnumerator);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20985222u), ULSCat.msoulscat_WSS_Migrate, "aclStores", aclStores);
		m_SiteSubscriptionEnumerator = siteSubscriptionEnumerator;
		m_AclStores = aclStores;
	}

	internal SPPrincipalMigrator(SPWebApplication application, SPMigrateEntitiesOperationParameters parameters, ISPContentDatabaseEnumerator databaseEnumerator, ISPSiteEnumerator siteEnumerator, ISPSiteSubscriptionEnumerator siteSubscriptionEnumerator, IMigrationSPSiteProcessor siteProcessor, ICollection<IMigratableSPAclStore> aclStores)
		: this(application, parameters)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20760385u), ULSCat.msoulscat_WSS_Migrate, "databaseEnumerator", databaseEnumerator);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20760386u), ULSCat.msoulscat_WSS_Migrate, "siteEnumerator", siteEnumerator);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20985223u), ULSCat.msoulscat_WSS_Migrate, "siteSubscriptionEnumerator", siteSubscriptionEnumerator);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20760387u), ULSCat.msoulscat_WSS_Migrate, "siteProcessor", siteProcessor);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20985224u), ULSCat.msoulscat_WSS_Migrate, "aclStores", aclStores);
		m_DatabaseEnumerator = databaseEnumerator;
		m_SiteEnumerator = siteEnumerator;
		m_SiteSubscriptionEnumerator = siteSubscriptionEnumerator;
		m_SiteProcessor = siteProcessor;
		m_AclStores = aclStores;
	}

	internal SPPrincipalMigrator(SPWebApplication application, SPMigrateEntitiesOperationParameters parameters, IMigrateEntityForWebApplicationCallback callback, ISPContentDatabaseEnumerator databaseEnumerator, ISPSiteEnumerator siteEnumerator, ISPSiteSubscriptionEnumerator siteSubscriptionEnumerator, ISPUserEnumerator userEnumerator, ICollection<IMigratableSPAclStore> aclStores)
		: this(application, parameters, callback)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20829010u), ULSCat.msoulscat_WSS_Migrate, "databaseEnumerator", databaseEnumerator);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20829011u), ULSCat.msoulscat_WSS_Migrate, "siteEnumerator", siteEnumerator);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20985225u), ULSCat.msoulscat_WSS_Migrate, "siteSubscriptionEnumerator", siteSubscriptionEnumerator);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20829012u), ULSCat.msoulscat_WSS_Migrate, "userEnumerator", userEnumerator);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20985226u), ULSCat.msoulscat_WSS_Migrate, "aclStores", aclStores);
		m_DatabaseEnumerator = databaseEnumerator;
		m_SiteEnumerator = siteEnumerator;
		m_SiteSubscriptionEnumerator = siteSubscriptionEnumerator;
		m_UserEnumerator = userEnumerator;
		m_AclStores = aclStores;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual void Dispose()
	{
		if (SqlBatchCommand != null)
		{
			ULS.SendTraceTag(20308747u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Had to dispose of a SQL statement. This shouldn't happen and means there are probably unmigrated accounts.");
			SqlBatchCommand.Dispose();
			SqlBatchCommand = null;
		}
	}

	public bool TryMigrateAcl<T>(Guid tenantSiteSubscriptionId, SPAcl<T> acl)
	{
		SPArgumentHelper.LogAndThrowOnDefault(TaggingUtilities.ReserveTag(20829013u), ULSCat.msoulscat_WSS_Migrate, "tenantSiteSubscriptionId", tenantSiteSubscriptionId);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20829014u), ULSCat.msoulscat_WSS_Migrate, "acl", acl);
		bool result = true;
		try
		{
			ICollection<string> usedPrincipalNamesFromSPAcl = GetUsedPrincipalNamesFromSPAcl(acl);
			if (usedPrincipalNamesFromSPAcl.Count < 1)
			{
				ULS.SendTraceTag(20829015u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "SPAcl contained no migratable SPAce objects.");
			}
			else
			{
				ULS.SendTraceTag(20829016u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "Attempting to migrate SPAces. Count: '{0}'.", usedPrincipalNamesFromSPAcl.Count.ToString(CultureInfo.InvariantCulture));
				foreach (string item in usedPrincipalNamesFromSPAcl)
				{
					if (TryMigrateAce(tenantSiteSubscriptionId, acl, item))
					{
						ULS.SendTraceTag(20829017u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Migrated ACE. Source name: '{0}'.", item);
					}
					else
					{
						result = false;
						ULS.SendTraceTag(20829018u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Failed to migrate ACE. Principal name: '{0}'.", item);
					}
				}
			}
		}
		catch (Exception ex)
		{
			result = false;
			ULS.SendTraceTag(20829019u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "TryMigrateAcl fails. Exception: '{0}'.", ex);
		}
		return result;
	}

	private ICollection<string> GetUsedPrincipalNamesFromSPAcl<T>(SPAcl<T> acl)
	{
		List<string> list = new List<string>();
		foreach (SPAce<T> item in acl)
		{
			if (item == null)
			{
				ULS.SendTraceTag(20829020u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "SPAcl contains a null SPAce.");
			}
			else if (string.IsNullOrEmpty(item.PrincipalName))
			{
				ULS.SendTraceTag(20829021u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "SPAce has a null or empty principal name. Name: '{0}'.", item.PrincipalName ?? "Null");
			}
			else if (list.Contains(item.PrincipalName))
			{
				ULS.SendTraceTag(20829022u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Principal name already seen in this SPAcl. Name: '{0}'.", item.PrincipalName ?? "Null");
			}
			else
			{
				ULS.SendTraceTag(20829023u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Adding SPAce principal name to list to be migrated. Name: '{0}'.", item.PrincipalName ?? "Null");
				list.Add(item.PrincipalName);
			}
		}
		return list;
	}

	private bool IsMappingResultFailure(SPMigrateEntityCallbackResult mappingResult)
	{
		bool flag = false;
		switch (mappingResult)
		{
		case SPMigrateEntityCallbackResult.Failure:
		case SPMigrateEntityCallbackResult.FailureInvalidContext:
		case SPMigrateEntityCallbackResult.FailureCorruptEntityData:
			ULS.SendTraceTag(35452572u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Mapping result indicates a retriable failure. Returning true. Result: '{0}'.", mappingResult.ToString());
			return true;
		default:
			ULS.SendTraceTag(35452573u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Mapping result indicates success. Returning false. Result: '{0}'.", mappingResult.ToString());
			return false;
		}
	}

	private bool TryMigrateAce<T>(Guid tenantSiteSubscriptionId, SPAcl<T> acl, string acePrincipalName)
	{
		SPArgumentHelper.LogAndThrowOnDefault(TaggingUtilities.ReserveTag(20829024u), ULSCat.msoulscat_WSS_Migrate, "tenantSiteSubscriptionId", tenantSiteSubscriptionId);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20829025u), ULSCat.msoulscat_WSS_Migrate, "acl", acl);
		SPArgumentHelper.LogAndThrowOnWhiteSpace(TaggingUtilities.ReserveTag(20829026u), ULSCat.msoulscat_WSS_Migrate, "acePrincipalName", acePrincipalName);
		bool flag = false;
		try
		{
			SPClaimMigrationContext context = new SPClaimMigrationContext(WebApplication, tenantSiteSubscriptionId);
			SPMigrationEntity sPMigrationEntity = new SPMigrationEntity(acePrincipalName, acePrincipalName);
			SPMigrateEntityCallbackResult entityMigrationData = GetEntityMigrationData(context, sPMigrationEntity);
			if (entityMigrationData == SPMigrateEntityCallbackResult.Success)
			{
				ULS.SendTraceTag(20829027u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Got principal identifiers for ACE. Attempting migration. Entity: '{0}'.", sPMigrationEntity.LogString());
				flag = acl.TryMigratePrincipal(acePrincipalName, sPMigrationEntity.MigratedTitle, sPMigrationEntity.MigratedName, sPMigrationEntity.MigratedKeyBytes);
			}
			else if (SPKillSwitch.IsActivated(s_SkipIgnoredAces, "1/26/2018", "SPIN_Auth_SkipIgnoredAces"))
			{
				if (entityMigrationData == SPMigrateEntityCallbackResult.AlreadyMigrated)
				{
					flag = true;
					ULS.SendTraceTag(20829056u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "ACE is already migrated. Entity: '{0}'.", sPMigrationEntity.LogString());
				}
				else
				{
					flag = false;
					ULS.SendTraceTag(20829057u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "MapEntity fails. Result: '{0}', Entity: '{1}'.", flag.ToString(), sPMigrationEntity.LogString());
				}
			}
			else if (IsMappingResultFailure(entityMigrationData))
			{
				flag = false;
				ULS.SendTraceTag(35452574u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "MapEntity fails. Result: '{0}', Entity: '{1}'.", entityMigrationData.ToString(), sPMigrationEntity.LogString());
			}
			else
			{
				flag = true;
				ULS.SendTraceTag(35452575u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "MapEntity returns an ignorable non-success result. Result: '{0}', Entity: '{1}'.", entityMigrationData.ToString(), sPMigrationEntity.LogString());
			}
		}
		catch (Exception ex)
		{
			flag = false;
			ULS.SendTraceTag(20829058u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "TryMigrateAce fails. Exception: '{0}'.", ex);
		}
		return flag;
	}

	public bool Run()
	{
		ULS.SendTraceTag(20308748u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}: Starting migration of web application.", LogPrefix());
		bool flag = true;
		if (!Setup())
		{
			flag = false;
			ULS.SendTraceTag(20308749u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Setup failed.", LogPrefix());
		}
		if (flag && (MigrationInputParameters == null || MigrationInputParameters.MigrateSites))
		{
			try
			{
				if (!MigrateMultipleContentDatabases())
				{
					flag = false;
				}
			}
			catch (Exception ex)
			{
				flag = false;
				string text = SPUtility.ExceptionTraceString(ex, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected);
				ULS.SendTraceTag(20308750u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Could not properly migrate SPContentDatabases. Exception: '{1}' at '{2}' ", LogPrefix(), ex, text);
			}
		}
		if (flag && (MigrationInputParameters == null || MigrationInputParameters.MigrateSecurityPolicies))
		{
			try
			{
				if (!MigrateSecurityPolicies())
				{
					flag = false;
				}
			}
			catch (Exception ex2)
			{
				flag = false;
				string text2 = SPUtility.ExceptionTraceString(ex2, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected);
				ULS.SendTraceTag(20308751u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Could not properly migrate Policy. Exception: '{1}' at '{2}' ", LogPrefix(), ex2, text2);
			}
			WebApplication.LogSecurityPolicyChange(SPChangeSecurityPolicy.Flags.Migration);
		}
		if (flag)
		{
			flag = MigrateExternalSPAclStores();
		}
		if (!MigrateThirdPartyData())
		{
			flag = false;
		}
		if (!Cleanup())
		{
			ULS.SendTraceTag(20308752u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Cleanup failed.", LogPrefix());
		}
		WriteEndOfMigrationLogs(flag);
		return flag;
	}

	private bool Setup()
	{
		bool flag = true;
		flag = SetupWebApplicationPolicy();
		if (flag && !CurrentUserCanMigrateUsers())
		{
			ULS.SendTraceTag(20308753u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Current user does not have permissions to run migration.", LogPrefix());
			MigrationFailures.Add(SPWebApplicationMigrationFailure.PermissionMissingException);
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
		if (flag)
		{
			flag = SetupMigrateEntityCallback();
		}
		if (flag)
		{
			flag = SetupUserDataLogFile();
		}
		return flag;
	}

	private bool CurrentUserCanMigrateUsers()
	{
		foreach (SPContentDatabase item in GetContentDatabasesToMigrate())
		{
			ULS.SendTraceTag(20308754u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "{0}: Checking access to database {1}", LogPrefix(), item.Name);
			if (!SPDatabase.IsCurrentUserSqlSecurityAdmin(item.SqlSession))
			{
				ULS.SendTraceTag(20308755u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Current user has no access to database {1}", LogPrefix(), item.Name);
				return false;
			}
		}
		ULS.SendTraceTag(20308756u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "{0}: Current user has access to all databases", LogPrefix());
		return true;
	}

	private bool SetupMigrateEntityCallback()
	{
		bool flag = true;
		if (flag && MigrateEntityCallback != null)
		{
			try
			{
				if (!MigrateEntityCallback.IntializaForWebApplication(WebApplication))
				{
					flag = false;
					MigrationFailures.Add(SPWebApplicationMigrationFailure.CallbackSetupFailure);
					ULS.SendTraceTag(20308757u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Migrator doesn't support web application configuration.", LogPrefix());
				}
				else
				{
					flag = true;
				}
			}
			catch (Exception ex)
			{
				flag = false;
				MigrationFailures.Add(SPWebApplicationMigrationFailure.CallbackSetupException);
				ULS.SendTraceTag(20308758u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Could not properly initialize the web application for migration. Exception: '{1}'", LogPrefix(), ex);
				throw;
			}
		}
		return flag;
	}

	private bool SetupWebApplicationPolicy()
	{
		bool result = true;
		if (MigrationInputParameters != null && null != MigrationInputParameters.Account)
		{
			bool permissionsHaveChanged = false;
			try
			{
				WebApplication.AddMigrateUserToClaimsPolicy(MigrationInputParameters.Account.Value, out permissionsHaveChanged, out m_Policy, out m_PolicyRole);
				if (!permissionsHaveChanged)
				{
					MigrationInputParameters.RemoveAccountPermissionsAfter = false;
				}
				else
				{
					WebApplication.Update();
				}
			}
			catch (Exception)
			{
				ULS.SendTraceTag(20308759u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Problem adding permissions for the account. Account '{1}'", LogPrefix(), MigrationInputParameters.Account);
				MigrationFailures.Add(SPWebApplicationMigrationFailure.PermissionAddException);
				result = false;
			}
		}
		return result;
	}

	private bool SetupUserDataLogFile()
	{
		bool flag = true;
		if (flag && MigrationInputParameters != null && !string.IsNullOrEmpty(MigrationInputParameters.LoggingDirectory))
		{
			DirectoryInfo directoryInfo = null;
			try
			{
				Guid guid = Guid.NewGuid();
				directoryInfo = new DirectoryInfo(MigrationInputParameters.LoggingDirectory);
				directoryInfo.GetFiles();
				string text = Path.Combine(MigrationInputParameters.LoggingDirectory, string.Format(CultureInfo.InvariantCulture, "migration-log-{0}.txt", new object[1] { guid.ToString() }));
				FileInfo fileInfo = new FileInfo(text);
				FileStream stream = fileInfo.OpenWrite();
				m_UserDataLogFile = new StreamWriter(stream);
				m_UserDataLogFile.WriteLine("# context,userName,useKey,failureType");
				ULS.SendTraceTag(20308760u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}: Using log file for migration. LogFile: '{1}'.", LogPrefix(), text);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20308761u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Could not open log file. Exception: '{1}'", LogPrefix(), ex);
				m_UserDataLogFile = null;
				flag = false;
			}
		}
		return flag;
	}

	private bool MigrateMultipleContentDatabases()
	{
		ULS.SendTraceTag(20308762u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}: Starting migration of SPContentDatabase(s).", LogPrefix());
		bool flag = true;
		try
		{
			foreach (SPContentDatabase item in GetContentDatabasesToMigrate())
			{
				try
				{
					if (null == item)
					{
						ULS.SendTraceTag(20308763u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Got null database.", LogPrefix());
						continue;
					}
					EventCounter.ContentDatabaseCount++;
					if (!MigrateSingleContentDatabase(item))
					{
						ULS.SendTraceTag(20308764u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}, SPContentDatabase '{1}': Did not successfully migrate database.", LogPrefix(), item.Id);
						flag = false;
					}
				}
				catch (Exception ex)
				{
					flag = false;
					string text = SPUtility.ExceptionTraceString(ex, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected);
					ULS.SendTraceTag(20308765u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}, SPContentDatabase '{1}': Could not properly migrate content database. Exception: '{2}' at '{3}' ", LogPrefix(), item.Id, ex, text);
				}
			}
		}
		catch (Exception ex2)
		{
			flag = false;
			m_MigrationFailures.Add(SPWebApplicationMigrationFailure.ContentDatabaseLoadException);
			string text2 = SPUtility.ExceptionTraceString(ex2, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected);
			ULS.SendTraceTag(20308766u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Exception loading database. Entire migration derailed. Exception: '{1}' at '{2}'.", LogPrefix(), ex2, text2);
		}
		ULS.SendTraceTag(20308767u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}: Ended migration of SPContentDatabase(s). Success: '{1}'.", LogPrefix(), flag);
		return flag;
	}

	private IEnumerable<SPContentDatabase> GetContentDatabasesToMigrate()
	{
		if (m_DatabaseEnumerator == null)
		{
			ULS.SendTraceTag(20760388u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "GetContentDatabasesToMigrate calls original method.");
			return GetContentDatabasesToMigrateNonComponentized();
		}
		ULS.SendTraceTag(20760389u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "GetContentDatabasesToMigrate calls component.");
		return m_DatabaseEnumerator.GetContentDatabasesToMigrate();
	}

	private IEnumerable<SPContentDatabase> GetContentDatabasesToMigrateNonComponentized()
	{
		if (MigrationInputParameters != null && MigrationInputParameters.MigrateSites && !MigrationInputParameters.MigrateAllDatabases)
		{
			ULS.SendTraceTag(20308768u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}: Migrating configured set of the content databases.", LogPrefix());
			{
				foreach (SPContentDatabase database in MigrationInputParameters.DatabasesSubsetToMigrate)
				{
					if (null == database.WebApplication)
					{
						ULS.SendTraceTag(20308769u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Content database '{1}' is not attatched to SPWebApplication so skipping it.", LogPrefix(), database.Id);
					}
					else if (database.WebApplication.Id != WebApplication.Id)
					{
						ULS.SendTraceTag(20308770u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Content database '{1}' belongs  to different SPWebApplication '{2}' so skipping it.", LogPrefix(), database.Id, database.WebApplication.Id);
					}
					else
					{
						yield return database;
					}
				}
				yield break;
			}
		}
		if (MigrationInputParameters == null || (MigrationInputParameters.MigrateSites && MigrationInputParameters.MigrateAllDatabases))
		{
			ULS.SendTraceTag(20308771u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}: Migrating all the content databases.", LogPrefix());
			{
				foreach (SPContentDatabase contentDatabase in WebApplication.ContentDatabases)
				{
					yield return contentDatabase;
				}
				yield break;
			}
		}
		yield return null;
	}

	private bool MigrateSingleContentDatabase(SPContentDatabase database)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20308800u), ULSCat.msoulscat_WSS_Migrate, "database", database);
		m_ContentDatabase = database;
		ULS.SendTraceTag(20308801u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}: Starting migration of database.", LogPrefix());
		bool flag = true;
		SqlBatchCommand = new SqlCommand();
		try
		{
			foreach (SPSite item in GetSitesToMigrate())
			{
				try
				{
					if (item == null)
					{
						ULS.SendTraceTag(20308802u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Got null site.", LogPrefix());
					}
					else if (!MigrateSPSite(item))
					{
						flag = false;
					}
				}
				catch (Exception ex)
				{
					flag = false;
					m_MigrationFailures.Add(SPWebApplicationMigrationFailure.SiteMigrateException);
					string text = SPUtility.ExceptionTraceString(ex, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected);
					ULS.SendTraceTag(20308803u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}, SPSite '{1}': Could not properly migrate site. Exception: '{2}' at '{3}'.", LogPrefix(), item.ID, ex, text);
				}
				finally
				{
					item.Dispose();
				}
			}
		}
		catch (Exception ex2)
		{
			flag = false;
			m_MigrationFailures.Add(SPWebApplicationMigrationFailure.SiteLoadException);
			string text2 = SPUtility.ExceptionTraceString(ex2, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected);
			ULS.SendTraceTag(20308804u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Exception loading site. Datebase migration derailed. Exception: '{1}' at '{2}'.", LogPrefix(), ex2, text2);
		}
		finally
		{
			if (SqlBatchCommand != null)
			{
				SqlBatchCommand.Dispose();
				SqlBatchCommand = null;
			}
		}
		ULS.SendTraceTag(20308805u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}: Ended migration of database. Success: '{1}'.", LogPrefix(), flag);
		m_ContentDatabase = null;
		return flag;
	}

	private IEnumerable<SPSite> GetSitesToMigrate()
	{
		if (m_SiteEnumerator == null)
		{
			ULS.SendTraceTag(20760390u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "GetSitesToMigrate calls original method.");
			return GetSitesToMigrateNonComponentized();
		}
		ULS.SendTraceTag(20760391u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "GetSitesToMigrate calls component.");
		return m_SiteEnumerator.GetSitesToMigrate(ContentDatabase);
	}

	private IEnumerable<SPSite> GetSitesToMigrateNonComponentized()
	{
		if (null != ContentDatabase)
		{
			ULS.SendTraceTag(20308806u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}: Migrating all the sites in the content database.", LogPrefix());
			{
				foreach (SPSite site in ContentDatabase.Sites)
				{
					if (site != null)
					{
						yield return site;
					}
				}
				yield break;
			}
		}
		ULS.SendTraceTag(20308807u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: No database to migrate.", LogPrefix());
		yield return null;
	}

	private IEnumerable<SPUser> GetSiteUsersToMigrate()
	{
		if (m_UserEnumerator == null)
		{
			ULS.SendTraceTag(20829059u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "GetSiteUsersToMigrate calls original method.");
			return GetSiteUsersToMigrateNonComponentized();
		}
		ULS.SendTraceTag(20829060u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "GetSiteUsersToMigrate calls component.");
		return m_UserEnumerator.GetSiteUsers(Site);
	}

	private IEnumerable<SPUser> GetSiteUsersToMigrateNonComponentized()
	{
		if (Site != null)
		{
			ULS.SendTraceTag(20308808u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}: Migrating all the users in the site.", LogPrefix());
			{
				foreach (SPUser user in Site.RootWeb.SiteUsers)
				{
					if (user != null)
					{
						yield return user;
					}
				}
				yield break;
			}
		}
		ULS.SendTraceTag(20308809u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: No database to migrate.", LogPrefix());
		yield return null;
	}

	private void LogSiteLevelFailure(SPSite site, Exception migrationException)
	{
		try
		{
			string migrationError = string.Empty;
			if (migrationException != null)
			{
				migrationError = migrationException.ToString();
			}
			LogSiteLevelFailure(site, migrationError);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24946722u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}, LogSiteLevelFailure failed. Exception: '{1}'.", LogPrefix(), ex);
		}
	}

	private void LogSiteLevelFailure(SPSite site, string migrationError)
	{
		try
		{
			SPSiteMigrationFailureEntry item = new SPSiteMigrationFailureEntry
			{
				SiteId = site.ID,
				SiteUrl = site.Url,
				MigrationException = migrationError,
				TimeStamp = DateTime.UtcNow
			};
			m_SiteMigrationFailures.Add(item);
			ULS.SendTraceTag(20308810u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}, LogSiteLevelFailure added failure information. Site ID: '{1}', Url: '{2}', Exception: '{3}'.", LogPrefix(), item.SiteId.ToString(), item.SiteUrl, item.MigrationException);
			if (m_UserDataLogFile == null)
			{
				ULS.SendTraceTag(20308811u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}, LogSiteLevelFailure is trying to write to user log file but the stream object is null.", LogPrefix());
				return;
			}
			m_UserDataLogFile.WriteLine("Site level failure at '{0}'. ID: '{1}', Url: '{2}', Exception: '{3}'.", item.TimeStamp, item.SiteId, item.SiteUrl, item.MigrationException);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20308812u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}, LogSiteLevelFailure failed. Exception: '{1}'.", LogPrefix(), ex);
		}
	}

	private bool MigrateSPSite(SPSite site)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20308813u), ULSCat.msoulscat_WSS_Migrate, "site", site);
		bool flag = true;
		bool flag2 = false;
		try
		{
			EventCounter.SPSiteCount++;
			if (ShouldSkipSite(site))
			{
				EventCounter.SPSitesSkipped++;
			}
			else
			{
				flag2 = UnlockSPSiteForMigration(site);
				if (m_SiteProcessor == null)
				{
					if (!MigrateSiteHelper(site))
					{
						flag = false;
						LogSiteLevelFailure(site, "Failure migrating one or more principals in site.");
					}
				}
				else
				{
					Exception migrationException = null;
					if (!m_SiteProcessor.TryProcessSPSiteForMigration(ContentDatabase, site, out migrationException))
					{
						flag = false;
						LogSiteLevelFailure(site, migrationException);
					}
				}
				if (flag)
				{
					EventCounter.SPSiteSuccess++;
					ULS.SendTraceTag(20308814u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "{0}, Site migration succeeded. Site ID: '{1}'.", LogPrefix(), site.ID.ToString());
				}
				else
				{
					EventCounter.SPSitesMigrationError++;
					ULS.SendTraceTag(20308815u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}, Site migration failed. Site ID: '{1}'.", LogPrefix(), site.ID.ToString());
				}
			}
		}
		catch (SPException ex)
		{
			flag = CheckAndLogSiteLevelSPException(site, ex);
		}
		catch (DirectoryNotFoundException ex2)
		{
			EventCounter.SPSitesNotInContentDb++;
			ULS.SendTraceTag(20308816u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}: Site does not exist in content DB. Site map cache likely out of date. Returning true because this exception does not indicate a failed migration. Site: '{1}', Exception: '{2}'.", LogPrefix(), site.Url, ex2);
		}
		catch (Exception ex3)
		{
			EventCounter.SPSitesMigrationError++;
			LogSiteLevelFailure(site, ex3);
			ULS.SendTraceTag(20308817u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}, Site migration failure. Site ID: '{1}', Exception: '{2}'.", LogPrefix(), site.ID.ToString(), ex3);
			flag = false;
		}
		finally
		{
			if (flag2)
			{
				TryReadLockSPSite(site);
			}
		}
		return flag;
	}

	private bool CheckAndLogSiteLevelSPException(SPSite site, SPException ex)
	{
		bool result = false;
		if (ex == null)
		{
			ULS.SendTraceTag(34091527u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "HandleAndLogSiteLevelSPException receives a null SPException.");
		}
		else if (site == null)
		{
			ULS.SendTraceTag(34091528u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "HandleAndLogSiteLevelSPException receives a null SPSite.");
		}
		else if (ex.ErrorCode == -2130575322)
		{
			EventCounter.SPSitesNotInContentDb++;
			ULS.SendTraceTag(34091529u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Site with userinfo list not found in content DB. Returning true because this exception does not indicate a failed migration. Site: '{1}', Exception: '{2}'.", LogPrefix(), site.Url, ex);
			result = true;
		}
		else
		{
			EventCounter.SPSitesMigrationError++;
			LogSiteLevelFailure(site, ex);
			ULS.SendTraceTag(34091530u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}, Site migration failure. Site ID: '{1}', Exception: '{2}'.", LogPrefix(), site.ID.ToString(), ex);
			result = false;
		}
		return result;
	}

	private bool MigrateSiteHelper(SPSite site)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20308818u), ULSCat.msoulscat_WSS_Migrate, "site", site);
		m_Site = site;
		ULS.SendTraceTag(20308819u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}: Starting migration of site.", LogPrefix());
		bool siteMigraitonRequest = true;
		ReadSiteUserInfoListPropertiesAndStoreInMigratorObjectInstanceMembers(site);
		SPClaimMigrationContext context = new SPClaimMigrationContext(m_Site);
		SPMigrateEntityCallbackResult migrationResult = SPMigrateEntityCallbackResult.Failure;
		int userSucceededCount = EventCounter.UserSucceededCount;
		try
		{
			foreach (SPUser item in GetSiteUsersToMigrate())
			{
				try
				{
					if (item == null)
					{
						ULS.SendTraceTag(20308820u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Got null user.", LogPrefix());
					}
					else if (!MigrateUserHelper(context, item, out migrationResult))
					{
						ULS.SendTraceTag(20308821u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}, SPUser '{1}': Did not successfully migrate user.", LogPrefix(), item.ID);
						siteMigraitonRequest = false;
					}
				}
				catch (Exception ex)
				{
					siteMigraitonRequest = false;
					EventCounter.UserFailedCount++;
					m_MigrationFailures.Add(SPWebApplicationMigrationFailure.UserMigrateException);
					string text = SPUtility.ExceptionTraceString(ex, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected);
					ULS.SendTraceTag(20308822u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}, SPUser '{1}': Could not properly migrate user. Skipping this user. Exception: '{2}' at '{3}'.", LogPrefix(), item.ID, ex, text);
				}
			}
		}
		catch (Exception ex2)
		{
			m_MigrationFailures.Add(SPWebApplicationMigrationFailure.UserLoadException);
			string text2 = SPUtility.ExceptionTraceString(ex2, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected);
			ULS.SendTraceTag(20308823u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Exception loading user. Site migration derailed. Exception: '{1}' at '{2}'.", LogPrefix(), ex2, text2);
			throw;
		}
		siteMigraitonRequest = ExecuteLastSqlBatch(siteMigraitonRequest);
		siteMigraitonRequest = EmitSecurityUpdateEventIfPrincipalsMigrated(siteMigraitonRequest, userSucceededCount);
		ULS.SendTraceTag(20308824u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}: Ended migration of site. Success: '{1}'.", LogPrefix(), siteMigraitonRequest);
		m_Site = null;
		return siteMigraitonRequest;
	}

	private bool ExecuteLastSqlBatch(bool siteMigraitonRequest)
	{
		bool result = siteMigraitonRequest;
		if (!string.IsNullOrEmpty(SqlBatchCommand.CommandText))
		{
			result = ExecuteSqlRequest() && siteMigraitonRequest;
		}
		return result;
	}

	private bool EmitSecurityUpdateEventIfPrincipalsMigrated(bool siteProcessingComplete, int totalPrincipalsMigratedBeforeThisSite)
	{
		bool result = siteProcessingComplete;
		if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenEmitPostMigrationSecurityUpdate))
		{
			ULS.SendTraceTag(20308825u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "{0}, EmitSecurityUpdateEventIfPrincipalsMigrated skips emitting change event for site with migrated principals because flight is disabled.", LogPrefix());
		}
		else
		{
			ULS.SendTraceTag(20308826u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}, EmitSecurityUpdateEventIfPrincipalsMigrated start. Site processing complete: '{1}', Principals migrated before this site: '{2}', After: '{3}'.", LogPrefix(), siteProcessingComplete.ToString(), totalPrincipalsMigratedBeforeThisSite.ToString(CultureInfo.InvariantCulture), EventCounter.UserSucceededCount.ToString(CultureInfo.InvariantCulture));
			if (totalPrincipalsMigratedBeforeThisSite == EventCounter.UserSucceededCount)
			{
				ULS.SendTraceTag(20308827u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}, EmitSecurityUpdateEventIfPrincipalsMigrated skips emitting change event because no principals were migrated. Site processing successful: '{1}'.", LogPrefix(), result.ToString());
			}
			else if (TryEmitSiteSecurityPolicyChange())
			{
				ULS.SendTraceTag(20308828u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}, EmitSecurityUpdateEventIfPrincipalsMigrated emits change event for site with migrated principals.", LogPrefix());
			}
			else
			{
				ULS.SendTraceTag(20308829u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}, EmitSecurityUpdateEventIfPrincipalsMigrated failed to emit change event for site with migrated principals.", LogPrefix());
				MigrationFailures.Add(SPWebApplicationMigrationFailure.SiteRecrawlEventNotSet);
				result = false;
			}
		}
		return result;
	}

	private void ReadSiteUserInfoListPropertiesAndStoreInMigratorObjectInstanceMembers(SPSite site)
	{
		m_UserInfoList = site.RootWeb.SiteUserInfoList;
		m_UserInfoListLoginColumnName = m_UserInfoList.Fields.GetFieldByInternalName("Name").ColName;
		m_UserInfoListDeleteColumnName = m_UserInfoList.Fields.GetFieldByInternalName("Deleted").ColName;
		if (AuthZenMigrationClaimsTitleUpdateKillSwitchEnabled())
		{
			return;
		}
		m_UserInfoListTitleColumnName = m_UserInfoList.Fields.GetFieldByInternalName("Title").ColName;
		if (!AuthZenMigrationMappingForEmailKillSwitchEnabled())
		{
			if (m_UserInfoListTitleColumnName == null)
			{
				ULS.SendTraceTag(22131091u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "UserInfoListTitleColumnName is NULL.");
				throw new InvalidOperationException("UserInfoListTitleColumnName");
			}
			m_UserInfoListEmailColumnName = m_UserInfoList.Fields.GetFieldByInternalName("EMail").ColName;
			if (m_UserInfoListEmailColumnName == null)
			{
				ULS.SendTraceTag(22131092u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "UserInfoListEmailColumnName is NULL.");
				throw new InvalidOperationException("UserInfoListEmailColumnName");
			}
		}
	}

	private bool ShouldSkipSite(SPSite site)
	{
		bool result = false;
		try
		{
			if (site == null)
			{
				ULS.SendTraceTag(20308830u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0} ShouldSkipSite received a null 'site'.", LogPrefix());
			}
			else if (site.SafeSubScriptionId == SPSiteMaster.SiteMasterSubscriptionId)
			{
				result = true;
				ULS.SendTraceTag(20308831u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0} ShouldSkipSite found a sitemaster site by subscription ID. Skipping. Url: '{1}'.", LogPrefix(), site.Url);
			}
			else if (site.Url.StartsWith("https://sitemaster-", StringComparison.OrdinalIgnoreCase))
			{
				result = true;
				ULS.SendTraceTag(20308832u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0} ShouldSkipSite found a sitemaster site by URL. Skipping. Url: '{1}'.", LogPrefix(), site.Url);
			}
			else if (site.Url.StartsWith("http://sitemaster-", StringComparison.OrdinalIgnoreCase))
			{
				result = true;
				ULS.SendTraceTag(20308833u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0} ShouldSkipSite found a sitemaster site by URL. Skipping. Url: '{1}'.", LogPrefix(), site.Url);
			}
			else if (site.RootWebTemplateId == (SPWebTemplate.WebTemplate)10043)
			{
				result = true;
				ULS.SendTraceTag(20308834u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0} ShouldSkipSite found a fundamental site. Skipping. Url: '{1}'.", LogPrefix(), site.Url);
			}
			else
			{
				result = false;
				ULS.SendTraceTag(20308835u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "{0} ShouldSkipSite returns false. Migrating. Url: '{1}'.", LogPrefix(), site.Url);
			}
		}
		catch (Exception ex)
		{
			result = false;
			ULS.SendTraceTag(20308864u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0} ShouldSkipSite failed. Assuming not a skippable site, and attempting to migrate so failure can surface as a site-level error. Exception: '{1}'.", LogPrefix(), ex);
		}
		return result;
	}

	private bool TryEmitSiteSecurityPolicyChange()
	{
		bool result = false;
		try
		{
			if (Site.ID == Guid.Empty)
			{
				ULS.SendTraceTag(20308865u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}, Current SPSite ID is the empty GUID.", LogPrefix());
			}
			else
			{
				ULS.SendTraceTag(20308866u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}, Emitting security policy modify event for SPSite.", LogPrefix());
				ContentDatabase.LogChange(Site.ID, SPChangeCollection.SPChangeTypeSQL.Modify, SPChangeCollection.SPChangeObjectType.SecurityPolicy);
				result = true;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20308867u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}, TryEmitSiteSecurityPolicyChange failed. Exception: '{1}'.", LogPrefix(), ex);
			result = false;
		}
		return result;
	}

	private bool TryReadLockSPSite(SPSite site)
	{
		bool result = false;
		try
		{
			if (site == null)
			{
				ULS.SendTraceTag(20308868u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}, Supplied 'site' is null.", LogPrefix());
			}
			else
			{
				ULS.SendTraceTag(20308869u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Monitorable, "{0}, Restoring read lock to SPSite after migration.", LogPrefix());
				site.IsReadLocked = true;
				result = true;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20308870u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}, Failed to restore read lock to SPSite after migration. Exception: '{1}'.", LogPrefix(), ex);
		}
		return result;
	}

	private bool UnlockSPSiteForMigration(SPSite site)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20308871u), ULSCat.msoulscat_WSS_Migrate, "site", site);
		bool result = false;
		if (site.IsReadLocked)
		{
			ULS.SendTraceTag(20308872u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Monitorable, "{0}, Removing read lock from SPSite before migration.", LogPrefix());
			try
			{
				site.IsReadLocked = false;
			}
			catch (Exception ex)
			{
				EventCounter.SPSitesCouldNotUnlock++;
				ULS.SendTraceTag(20308873u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}, Failed to unlock site. Site ID: '{1}', Exception: '{2}'.", LogPrefix(), site.ID.ToString(), ex);
				throw;
			}
			result = true;
		}
		return result;
	}

	private bool MigrateUserHelper(SPClaimMigrationContext context, SPUser user, out SPMigrateEntityCallbackResult migrationResult)
	{
		LogAndThrowOnInvalid(TaggingUtilities.ReserveTag(20308874u), "context", context);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20308875u), ULSCat.msoulscat_WSS_Migrate, "user", user);
		ULS.SendTraceTag(20308876u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "{0}, SPUser '{1}': Starting migration of user.", LogPrefix(), user.ID);
		bool flag = true;
		SPMigrationEntity entity = new SPMigrationEntity(user);
		migrationResult = GetEntityMigrationData(context, entity);
		flag = LogUserMigrationResult(context, user, entity, migrationResult);
		if (SPMigrateEntityCallbackResult.Success != migrationResult)
		{
			return flag;
		}
		if (!MigrateUserEntity(context, user, entity))
		{
			ULS.SendTraceTag(20308877u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "{0}, SPUser '{1}': Failed to migrate user.", LogPrefix(), user.ID);
		}
		ULS.SendTraceTag(20308878u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "{0}, SPUser '{1}': Ended migration of user. Result: '{2}'.", LogPrefix(), user.ID, flag);
		if (flag)
		{
			PostUserMigrationEvent(flag, migrationResult);
		}
		return flag;
	}

	private SPMigrateEntityCallbackResult GetEntityMigrationData(SPClaimMigrationContext context, SPMigrationEntity entity)
	{
		LogAndThrowOnInvalid(TaggingUtilities.ReserveTag(20308879u), "context", context);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20308880u), ULSCat.msoulscat_WSS_Migrate, "entity", entity);
		SPMigrateEntityCallbackResult sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
		bool flag = false;
		if (GetEntityMigrationDataFromCache(entity))
		{
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
			flag = true;
		}
		else if (MigrateUserCallback != null)
		{
			sPMigrateEntityCallbackResult = GetEntityMigrationDataFromOldCallback(entity);
		}
		else if (MigrateEntityCallback != null)
		{
			sPMigrateEntityCallbackResult = GetEntityMigrationDataFromCallback(context, entity);
		}
		else
		{
			ULS.SendTraceTag(20308881u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Configuration error. No migrator configured.", LogPrefix());
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
		}
		if (SPMigrateEntityCallbackResult.Success == sPMigrateEntityCallbackResult)
		{
			if (SPMigrateEntityCallbackResult.Success == sPMigrateEntityCallbackResult && entity.IsAlreadyMigrated)
			{
				sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.AlreadyMigrated;
			}
			else if (251 < entity.MigratedName.Length)
			{
				ULS.SendTraceTag(20308882u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: New name for entity is too long to us. {1}", LogPrefix(), entity.LogString());
				sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
			}
			else if (string.IsNullOrEmpty(entity.MigratedKey))
			{
				ULS.SendTraceTag(20308883u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Couldn't find new key for entity. {1}.", LogPrefix(), entity.LogString());
				sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
			}
			else if (entity.MigratedKeyBytes == null)
			{
				ULS.SendTraceTag(20308884u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Couldn't find new key bytes for entity. {1}.", LogPrefix(), entity.LogString());
				sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
			}
			else if (!flag)
			{
				CacheEntityMigrationData(entity);
			}
		}
		return sPMigrateEntityCallbackResult;
	}

	private bool GetEntityMigrationDataFromCache(SPMigrationEntity entity)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20308885u), ULSCat.msoulscat_WSS_Migrate, "entity", entity);
		bool result = false;
		SPMigrationRecord sPMigrationRecord = null;
		if (string.IsNullOrEmpty(entity.Key))
		{
			ULS.SendTraceTag(20308886u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Entity key is missing.", LogPrefix());
		}
		else if (MigrationCache == null)
		{
			ULS.SendTraceTag(20308887u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Missing cache data.", LogPrefix());
		}
		else if (MigrationCache.Count == 0)
		{
			ULS.SendTraceTag(20308888u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "{0}: No cache data. Key: '{1}'.", LogPrefix(), entity.Key);
		}
		else if (!MigrationCache.ContainsKey(entity.Key))
		{
			ULS.SendTraceTag(20308889u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "{0}: No cache data for key. Key: '{1}'.", LogPrefix(), entity.Key);
		}
		else if ((sPMigrationRecord = MigrationCache[entity.Key]) == null)
		{
			ULS.SendTraceTag(20308890u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Null data cached. Key: '{1}'.", LogPrefix(), entity.Key);
		}
		else if (!sPMigrationRecord.IncludesKey)
		{
			ULS.SendTraceTag(20308891u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Cached data does not have key information. Key: '{1}'.", LogPrefix(), entity.Key);
			sPMigrationRecord = null;
		}
		else
		{
			entity.MigratedName = sPMigrationRecord.MigratedName;
			entity.MigratedKey = sPMigrationRecord.MigratedKey;
			if (!AuthZenMigrationClaimsTitleUpdateKillSwitchEnabled() && !string.IsNullOrWhiteSpace(sPMigrationRecord.MigratedTitle))
			{
				entity.MigratedTitle = sPMigrationRecord.MigratedTitle;
			}
			if (!AuthZenMigrationMappingForEmailKillSwitchEnabled() && !string.IsNullOrWhiteSpace(sPMigrationRecord.MigratedEmail))
			{
				entity.MigratedEmail = sPMigrationRecord.MigratedEmail;
			}
			result = true;
			ULS.SendTraceTag(20308892u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "{0}: Found cache data. {1}", LogPrefix(), entity.LogString());
		}
		return result;
	}

	private SPMigrateEntityCallbackResult GetEntityMigrationDataFromCallback(SPClaimMigrationContext context, SPMigrationEntity entity)
	{
		LogAndThrowOnInvalid(TaggingUtilities.ReserveTag(20308893u), "context", context);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20308894u), ULSCat.msoulscat_WSS_Migrate, "entity", entity);
		SPMigrateEntityCallbackResult sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
		try
		{
			ULS.SendTraceTag(20308895u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "{0}: Calling convert entity. {1}", LogPrefix(), entity.LogString());
			sPMigrateEntityCallbackResult = MigrateEntityCallback.ConvertEntity(context, entity);
			ULS.SendTraceTag(20308896u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "{0}: Called convert entity without exception. {1}", LogPrefix(), entity.LogString());
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20308897u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Exception getting migration data for entity. {1}, Exception: '{2}'.", LogPrefix(), entity.LogString(), ex);
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
			m_MigrationFailures.Add(SPWebApplicationMigrationFailure.CallbackException);
		}
		return sPMigrateEntityCallbackResult;
	}

	private SPMigrateEntityCallbackResult GetEntityMigrationDataFromOldCallback(SPMigrationEntity entity)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20308898u), ULSCat.msoulscat_WSS_Migrate, "entity", entity);
		SPMigrateEntityCallbackResult sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
		string oldUser = entity.Key;
		string text = null;
		if (entity.AuthenticationType == SPWebApplication.AuthenticationMethod.Windows)
		{
			if (string.IsNullOrEmpty(entity.Key))
			{
				ULS.ShipAssertTag(20308899u, ULSCat.msoulscat_WSS_Migrate, SPWebApplication.AuthenticationMethod.Forms == entity.AuthenticationType || SPWebApplication.AuthenticationMethod.Claims == entity.AuthenticationType, "Windows authentication should return a SID.");
			}
		}
		else if (SPWebApplication.AuthenticationMethod.Forms == entity.AuthenticationType || SPWebApplication.AuthenticationMethod.Claims == entity.AuthenticationType)
		{
			oldUser = entity.Name;
		}
		try
		{
			ULS.SendTraceTag(20308928u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "{0}: Calling convert from old user. {1}", LogPrefix(), entity.LogString());
			text = m_MigrateUserCallback.ConvertFromOldUser(oldUser, entity.AuthenticationType, entity.IsGroup);
			ULS.SendTraceTag(20308929u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "{0}: Calling convert from old user without exception. {1}", LogPrefix(), entity.LogString());
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20308930u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Exception getting migration data for user. {1} Exception: '{2}'", LogPrefix(), entity.LogString(), ex);
			text = null;
			MigrationFailures.Add(SPWebApplicationMigrationFailure.CallbackException);
		}
		if (text != null && string.Equals("skipUser", text, StringComparison.OrdinalIgnoreCase))
		{
			return SPMigrateEntityCallbackResult.AlreadyMigrated;
		}
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(20308931u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Could not get migration data for user. Check migrator for further logs. {1}", LogPrefix(), entity.LogString());
			return SPMigrateEntityCallbackResult.Failure;
		}
		entity.MigratedName = text;
		if (string.IsNullOrEmpty(entity.MigratedKey))
		{
			ULS.SendTraceTag(20308932u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Could not get migration key for user. {1}", LogPrefix(), entity.LogString());
			return SPMigrateEntityCallbackResult.Failure;
		}
		return SPMigrateEntityCallbackResult.Success;
	}

	private bool MigrateUserEntity(SPClaimMigrationContext context, SPUser user, SPMigrationEntity entity)
	{
		LogAndThrowOnInvalid(TaggingUtilities.ReserveTag(20308933u), "context", context);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20308934u), ULSCat.msoulscat_WSS_Migrate, "user", user);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20308935u), ULSCat.msoulscat_WSS_Migrate, "entity", entity);
		bool result = true;
		try
		{
			BuildSqlRequestForEntity(context, entity);
			EventCounter.UserPendingCount++;
		}
		catch (Exception ex)
		{
			result = false;
			EventCounter.UserFailedCount++;
			string text = SPUtility.ExceptionTraceString(ex, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected);
			ULS.SendTraceTag(20308936u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}, SPUser '{1}': Could not build SQL query for entity. {2} Exception: '{3}' at '{4}'.", LogPrefix(), user.ID, entity.LogString(), ex, text);
		}
		return result;
	}

	private bool ShouldUseNewMigrationSproc(SPContentDatabase contentDatabase)
	{
		bool result = false;
		try
		{
			if (contentDatabase == null)
			{
				ULS.SendTraceTag(20308938u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The supplied content database object is null.");
			}
			else if (!contentDatabase.SupportsSiteAdminUpdateOnUserInfoMigration)
			{
				ULS.SendTraceTag(20308939u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "The supplied content database does not have the new sproc.");
			}
			else
			{
				ULS.SendTraceTag(20308940u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Using the migration sproc that updates tp_SiteAdmin.");
				result = true;
			}
		}
		catch (Exception ex)
		{
			result = false;
			ULS.SendTraceTag(20308941u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "ShouldUseNewMigrationSproc failed. Exception: '{0}'.", ex);
		}
		return result;
	}

	private void BuildSqlRequestForEntity(SPClaimMigrationContext context, SPMigrationEntity entity)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20308942u), ULSCat.msoulscat_WSS_Migrate, "context", context);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20308943u), ULSCat.msoulscat_WSS_Migrate, "entity", entity);
		if (!entity.IsReadyToMigrate)
		{
			ULS.SendTraceTag(20308944u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is not ready to migrate.");
			throw new InvalidOperationException();
		}
		SPContentDatabase sPContentDatabase = null;
		if (!AuthZenMigrationClaimsTitleUpdateKillSwitchEnabled())
		{
			if (context.Site == null || null == context.Site.ContentDatabase)
			{
				ULS.SendTraceTag(20308945u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "ContentDatabase is null.");
				throw new InvalidOperationException();
			}
			sPContentDatabase = context.Site.ContentDatabase;
		}
		string text = SqlBatchCommand.CommandText.Length.ToString(CultureInfo.InvariantCulture);
		if (ShouldUseNewMigrationSproc(ContentDatabase))
		{
			SqlCommand sqlBatchCommand = SqlBatchCommand;
			sqlBatchCommand.CommandText = sqlBatchCommand.CommandText + "exec proc_SecMigrateUser2 @siteID" + text;
		}
		else
		{
			SqlCommand sqlBatchCommand2 = SqlBatchCommand;
			sqlBatchCommand2.CommandText = sqlBatchCommand2.CommandText + "exec proc_SecMigrateUser @siteID" + text;
		}
		SqlBatchCommand.Parameters.AddWithValue("@siteID" + text, m_Site.ID);
		SqlCommand sqlBatchCommand3 = SqlBatchCommand;
		sqlBatchCommand3.CommandText = sqlBatchCommand3.CommandText + ", @oldLogin" + text;
		SqlBatchCommand.Parameters.AddWithValue("@oldLogin" + text, entity.Name);
		SqlCommand sqlBatchCommand4 = SqlBatchCommand;
		sqlBatchCommand4.CommandText = sqlBatchCommand4.CommandText + ", @newLogin" + text;
		SqlBatchCommand.Parameters.AddWithValue("@newLogin" + text, entity.MigratedName);
		SqlCommand sqlBatchCommand5 = SqlBatchCommand;
		sqlBatchCommand5.CommandText = sqlBatchCommand5.CommandText + ", @newSid" + text;
		SqlBatchCommand.Parameters.AddWithValue("@newSid" + text, entity.MigratedKeyBytes);
		SqlCommand sqlBatchCommand6 = SqlBatchCommand;
		sqlBatchCommand6.CommandText = sqlBatchCommand6.CommandText + ", @isWindowsAuth" + text;
		SqlBatchCommand.Parameters.AddWithValue("@isWindowsAuth" + text, SPUtility.IsWindowsAuthenticationModeLoginName(entity.MigratedName));
		SqlCommand sqlBatchCommand7 = SqlBatchCommand;
		sqlBatchCommand7.CommandText = sqlBatchCommand7.CommandText + ", @userinfoID" + text;
		SqlBatchCommand.Parameters.AddWithValue("@userinfoID" + text, m_UserInfoList.ID);
		SqlCommand sqlBatchCommand8 = SqlBatchCommand;
		sqlBatchCommand8.CommandText = sqlBatchCommand8.CommandText + ", @loginColName" + text;
		SqlBatchCommand.Parameters.AddWithValue("@loginColName" + text, m_UserInfoListLoginColumnName);
		SqlCommand sqlBatchCommand9 = SqlBatchCommand;
		sqlBatchCommand9.CommandText = sqlBatchCommand9.CommandText + ", @deletedColName" + text;
		SqlBatchCommand.Parameters.AddWithValue("@deletedColName" + text, m_UserInfoListDeleteColumnName);
		if (!AuthZenMigrationMappingForEmailKillSwitchEnabled())
		{
			if (ShouldUseMigrationSprocForTitleUpdate(sPContentDatabase))
			{
				BuildSqlRequestForClaimsTitleUpdate(text, entity);
				if (ShouldUseMigrationSprocForEmailUpdate(sPContentDatabase))
				{
					if (SqlBatchCommand.Parameters.Contains("@titleColumnName" + text))
					{
						BuildSqlRequestForEmailUpdate(text, entity);
					}
					else
					{
						ULS.SendTraceTag(22131093u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "@titleColumnName doesn't exist, so skip building sql for Email update.");
					}
				}
			}
		}
		else if (!AuthZenMigrationClaimsTitleUpdateKillSwitchEnabled())
		{
			if (sPContentDatabase.SupportsMigrationClaimsTitleUpdate)
			{
				if (!string.IsNullOrWhiteSpace(m_UserInfoListTitleColumnName) && !string.IsNullOrWhiteSpace(entity.MigratedTitle))
				{
					ULS.SendTraceTag(20308946u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Start building SQL request for udpating claims title.");
					BuildSqlRequestForClaimsTitleUpdate(text, entity);
				}
				else
				{
					ULS.SendTraceTag(20308947u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Claims title couldn't be found, Skip building SQL rquest for it.");
				}
			}
			else
			{
				ULS.SendTraceTag(20308948u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "ContentDB isn't updated, migrating 'Title' in UserInfo Table and UserInfo List is not supported.");
			}
		}
		SqlBatchCommand.CommandText += ";\n";
	}

	private bool ShouldUseMigrationSprocForEmailUpdate(SPContentDatabase contentDatabase)
	{
		bool result = false;
		try
		{
			if (contentDatabase == null)
			{
				ULS.SendTraceTag(22131094u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The supplied content database object is null.");
			}
			else if (!contentDatabase.SupportsMigrationIdentityMappingEmail)
			{
				ULS.SendTraceTag(22131095u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "The supplied content database does not have the new sproc.");
			}
			else if (AuthZenMigrationMappingForEmailKillSwitchEnabled())
			{
				ULS.SendTraceTag(22131096u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "AuthZenMigrationMappingForEmailKillSwitchEnabled is enabled. ShouldUseMigrationSprocForEmailUpdate returns false.");
			}
			else
			{
				ULS.SendTraceTag(22131097u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Using the migration sproc that updates tp_Email.");
				result = true;
			}
		}
		catch (Exception ex)
		{
			result = false;
			ULS.SendTraceTag(22131098u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "ShouldUseMigrationSprocForEmailUpdate failed. Exception: '{0}'.", ex);
		}
		return result;
	}

	private void BuildSqlRequestForEmailUpdate(string paramSuffix, SPMigrationEntity entity)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(22131099u), ULSCat.msoulscat_WSS_Migrate, "paramSuffix", paramSuffix);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(22131100u), ULSCat.msoulscat_WSS_Migrate, "entity", entity);
		if (string.IsNullOrWhiteSpace(m_UserInfoListEmailColumnName))
		{
			ULS.SendTraceTag(22131101u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "EmailColumnName couldn't be found, Skip building SQL rquest for it.'{0}'. '{1}'", string.IsNullOrWhiteSpace(m_UserInfoListEmailColumnName), string.IsNullOrWhiteSpace(entity.MigratedEmail));
			return;
		}
		ULS.SendTraceTag(22131102u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Building SQL commands for @newEmail. @newEmail: '{0}'.", entity.MigratedEmail);
		SqlCommand sqlBatchCommand = SqlBatchCommand;
		sqlBatchCommand.CommandText = sqlBatchCommand.CommandText + ", @newEmail" + paramSuffix;
		SqlBatchCommand.Parameters.Add("@newEmail" + paramSuffix, SqlDbType.NVarChar);
		if (!string.IsNullOrEmpty(entity.MigratedEmail))
		{
			SqlBatchCommand.Parameters["@newEmail" + paramSuffix].Value = entity.MigratedEmail;
		}
		else
		{
			SqlBatchCommand.Parameters["@newEmail" + paramSuffix].Value = DBNull.Value;
		}
		ULS.SendTraceTag(22131103u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Building SQL commands for @emailColumnName. @emailColumnName: '{0}'.", m_UserInfoListEmailColumnName);
		SqlCommand sqlBatchCommand2 = SqlBatchCommand;
		sqlBatchCommand2.CommandText = sqlBatchCommand2.CommandText + ", @emailColumnName" + paramSuffix;
		SqlBatchCommand.Parameters.AddWithValue("@emailColumnName" + paramSuffix, m_UserInfoListEmailColumnName);
	}

	private bool ShouldUseMigrationSprocForTitleUpdate(SPContentDatabase contentDatabase)
	{
		bool result = false;
		try
		{
			if (contentDatabase == null)
			{
				ULS.SendTraceTag(22131104u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The supplied content database object is null.");
			}
			else if (!contentDatabase.SupportsMigrationClaimsTitleUpdate)
			{
				ULS.SendTraceTag(22131105u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "The supplied content database does not have the new sproc.");
			}
			else if (AuthZenMigrationClaimsTitleUpdateKillSwitchEnabled())
			{
				ULS.SendTraceTag(22131106u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "AuthZenMigrationClaimsTitleUpdateKillSwitchEnabled is enabled. AuthZenMigrationClaimsTitleUpdateKillSwitchEnabled returns false.");
			}
			else
			{
				ULS.SendTraceTag(22131107u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Using the migration sproc that updates tp_Email.");
				result = true;
			}
		}
		catch (Exception ex)
		{
			result = false;
			ULS.SendTraceTag(22131136u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "ShouldUseMigrationSprocForTitleUpdate failed. Exception: '{0}'.", ex);
		}
		return result;
	}

	private void BuildSqlRequestForClaimsTitleUpdate(string paramSuffix, SPMigrationEntity entity)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20308949u), ULSCat.msoulscat_WSS_Migrate, "paramSuffix", paramSuffix);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20308950u), ULSCat.msoulscat_WSS_Migrate, "entity", entity);
		if (!AuthZenMigrationMappingForEmailKillSwitchEnabled())
		{
			if (string.IsNullOrWhiteSpace(m_UserInfoListTitleColumnName))
			{
				ULS.SendTraceTag(22131137u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Claims title column name couldn't be found, Skip building SQL rquest for it.'{0}'. '{1}'", string.IsNullOrWhiteSpace(m_UserInfoListTitleColumnName), string.IsNullOrWhiteSpace(entity.MigratedTitle));
				return;
			}
		}
		else if (string.IsNullOrWhiteSpace(m_UserInfoListTitleColumnName) || string.IsNullOrWhiteSpace(entity.MigratedTitle))
		{
			ULS.SendTraceTag(20308951u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Claims title couldn't be found, Skip building SQL rquest for it.'{0}'. '{1}'", string.IsNullOrWhiteSpace(m_UserInfoListTitleColumnName), string.IsNullOrWhiteSpace(entity.MigratedTitle));
			return;
		}
		Guid empty = Guid.Empty;
		ULS.SendTraceTag(20308952u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Building SQL commands for @oldSid. @oldSid: '{0}'.", entity.OldKeyBytes);
		SqlCommand sqlBatchCommand = SqlBatchCommand;
		sqlBatchCommand.CommandText = sqlBatchCommand.CommandText + ", @oldSid" + paramSuffix;
		SqlBatchCommand.Parameters.Add("@oldSid" + paramSuffix, SqlDbType.VarBinary);
		if (entity.OldKeyBytes != null)
		{
			SqlBatchCommand.Parameters["@oldSid" + paramSuffix].Value = entity.OldKeyBytes;
		}
		else
		{
			SqlBatchCommand.Parameters["@oldSid" + paramSuffix].Value = DBNull.Value;
		}
		ULS.SendTraceTag(20308953u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Building SQL commands for @requestGuid. @requestGuid: '{0}'.", (empty == Guid.Empty) ? new Guid?(empty) : ((Guid?)null));
		SqlCommand sqlBatchCommand2 = SqlBatchCommand;
		sqlBatchCommand2.CommandText = sqlBatchCommand2.CommandText + ", @requestGuid" + paramSuffix;
		SqlBatchCommand.Parameters.Add("@requestGuid" + paramSuffix, SqlDbType.UniqueIdentifier);
		if (Guid.Empty != empty)
		{
			SqlBatchCommand.Parameters["@requestGuid" + paramSuffix].Value = empty;
		}
		else
		{
			SqlBatchCommand.Parameters["@requestGuid" + paramSuffix].Value = DBNull.Value;
		}
		ULS.SendTraceTag(20308954u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Building SQL commands for @newTitle. @newTitle: '{0}'.", entity.MigratedTitle);
		SqlCommand sqlBatchCommand3 = SqlBatchCommand;
		sqlBatchCommand3.CommandText = sqlBatchCommand3.CommandText + ", @newTitle" + paramSuffix;
		if (!AuthZenMigrationMappingForEmailKillSwitchEnabled())
		{
			SqlBatchCommand.Parameters.Add("@newTitle" + paramSuffix, SqlDbType.NVarChar);
			if (!string.IsNullOrEmpty(entity.MigratedTitle))
			{
				SqlBatchCommand.Parameters["@newTitle" + paramSuffix].Value = entity.MigratedTitle;
			}
			else
			{
				SqlBatchCommand.Parameters["@newTitle" + paramSuffix].Value = DBNull.Value;
			}
		}
		else
		{
			SqlBatchCommand.Parameters.AddWithValue("@newTitle" + paramSuffix, entity.MigratedTitle);
		}
		ULS.SendTraceTag(20308955u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Building SQL commands for @titleColumnName. @titleColumnName: '{0}'.", m_UserInfoListTitleColumnName);
		SqlCommand sqlBatchCommand4 = SqlBatchCommand;
		sqlBatchCommand4.CommandText = sqlBatchCommand4.CommandText + ", @titleColumnName" + paramSuffix;
		SqlBatchCommand.Parameters.AddWithValue("@titleColumnName" + paramSuffix, m_UserInfoListTitleColumnName);
	}

	private bool ExecuteSqlRequestIfNeeded()
	{
		bool result = false;
		bool flag = false;
		if (SqlBatchCommand == null)
		{
			ULS.SendTraceTag(20308956u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Missing SQL update query.", LogPrefix());
			result = false;
		}
		else if (!string.IsNullOrEmpty(SqlBatchCommand.CommandText) && m_SqlBatchCommandTextThreshhold < SqlBatchCommand.CommandText.Length)
		{
			ULS.SendTraceTag(20308957u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "{0}: Executing SQL update query early because its command text is now length '{1}'.", LogPrefix(), SqlBatchCommand.CommandText.Length);
			flag = true;
		}
		else if (m_SqlBatchParamCountThreshhold < SqlBatchCommand.Parameters.Count)
		{
			ULS.SendTraceTag(20308958u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "{0}: Executing SQL update query early because its parameter count is now '{1}'.", LogPrefix(), SqlBatchCommand.Parameters.Count);
			flag = true;
		}
		else
		{
			ULS.SendTraceTag(20308959u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "{0}: No need to execure the SQL update query.", LogPrefix());
			result = true;
		}
		if (flag)
		{
			result = ExecuteSqlRequest();
		}
		return result;
	}

	private bool PostUserMigrationEvent(bool userMigrationResult, SPMigrateEntityCallbackResult migrationResult)
	{
		ExecuteSqlRequestIfNeeded();
		return userMigrationResult;
	}

	private bool LogUserMigrationResult(SPClaimMigrationContext context, SPUser user, SPMigrationEntity entity, SPMigrateEntityCallbackResult migrationResult)
	{
		LogAndThrowOnInvalid(TaggingUtilities.ReserveTag(20308960u), "context", context);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20308961u), ULSCat.msoulscat_WSS_Migrate, "user", user);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20308962u), ULSCat.msoulscat_WSS_Migrate, "entity", entity);
		if (migrationResult == SPMigrateEntityCallbackResult.Failure)
		{
			ULS.SendTraceTag(20308963u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}, SPUser '{1}': Could not get migration data for entity so SKIPPING. Check migrator for further logs. {2}", LogPrefix(), user.ID, entity.LogString());
			EventCounter.UserFailedCount++;
			LogEntityResult(context, entity, migrationResult);
			return false;
		}
		if (SPMigrateEntityCallbackResult.FailureInvalidContext == migrationResult)
		{
			ULS.SendTraceTag(20308992u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Context for migration was marked as invalid. Check migrator for further logs. {1}", LogPrefix(), entity.LogString());
			EventCounter.UserFailedCount++;
			LogEntityResult(context, entity, migrationResult);
			return false;
		}
		if (SPMigrateEntityCallbackResult.FailureCorruptEntityData == migrationResult)
		{
			ULS.SendTraceTag(20308993u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: User was marked as corrupt Check migrator for further logs. {1}", LogPrefix(), entity.LogString());
			EventCounter.UserFailedCount++;
			LogEntityResult(context, entity, migrationResult);
			return false;
		}
		if (SPMigrateEntityCallbackResult.UnmigratedNotInSourceFormat == migrationResult)
		{
			ULS.SendTraceTag(20308994u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}, SPUser '{1}': Entity was not in source format so can't migrate. Check migrator for further logs. {2}", LogPrefix(), user.ID, entity.LogString());
			EventCounter.UserNotInSourceFormatCount++;
			LogEntityResult(context, entity, migrationResult);
			return true;
		}
		if (SPMigrateEntityCallbackResult.UnmigratedUnhandledEntityData == migrationResult)
		{
			ULS.SendTraceTag(20308995u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}: Entity is marked unmigrated as the enity data was unhandled. {1}", LogPrefix(), entity.LogString());
			EventCounter.UserUnhandledCount++;
			LogEntityResult(context, entity, migrationResult);
			return true;
		}
		if (SPMigrateEntityCallbackResult.UnmigratedIgnored == migrationResult)
		{
			ULS.SendTraceTag(20308996u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "{0}: Entity is marked unmigrated as the enity data was ignored. {1}", LogPrefix(), entity.LogString());
			EventCounter.UserIgnoredCount++;
			LogEntityResult(context, entity, migrationResult);
			return true;
		}
		if (SPMigrateEntityCallbackResult.Skipped == migrationResult)
		{
			ULS.SendTraceTag(20308997u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "{0}, SPUser '{1}': Entity is marked as to be skipped so SKIPPING. {2}", LogPrefix(), user.ID, entity.LogString());
			EventCounter.UserSkipped++;
			LogEntityResult(context, entity, migrationResult);
			return true;
		}
		if (SPMigrateEntityCallbackResult.AlreadyMigrated == migrationResult)
		{
			ULS.SendTraceTag(20308998u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "{0}, SPUser '{1}': Entity is already in proper state so skipping. {2}", LogPrefix(), user.ID, entity.LogString());
			EventCounter.UserAlreadyMigrated++;
			LogEntityResult(context, entity, migrationResult);
			return true;
		}
		if (251 < entity.MigratedName.Length)
		{
			ULS.SendTraceTag(20309002u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}, SPUser '{1}': New name for entity is too long to use so SKIPPING. {2}", LogPrefix(), user.ID, entity.LogString());
			EventCounter.UserFailedCount++;
			LogEntityResult(context, entity, SPMigrateEntityCallbackResult.Failure);
			return false;
		}
		if (SPMigrateEntityCallbackResult.Success == migrationResult)
		{
			return true;
		}
		ULS.SendTraceTag(20309003u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}, SPUser '{1}': Unknown status. Status: '{2}', {3}", LogPrefix(), user.ID, migrationResult, entity.LogString());
		EventCounter.UserFailedCount++;
		LogEntityResult(context, entity, migrationResult);
		return false;
	}

	private void LogTenantUadpNotFound(SPClaimMigrationContext context)
	{
		try
		{
			if (context == null)
			{
				ULS.SendTraceTag(35452577u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "LogTenantUadpNotFound receives a null context.");
				return;
			}
			if (context.Site == null)
			{
				ULS.SendTraceTag(35452578u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "LogTenantUadpNotFound receives a context with a null SPSite.");
				return;
			}
			if (context.Site.SafeSubScriptionId == Guid.Empty)
			{
				ULS.SendTraceTag(35452579u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "LogTenantUadpNotFound receives a context with an SPSite that has the empty GUID as its site subscription ID.");
				return;
			}
			Guid safeSubScriptionId = context.Site.SafeSubScriptionId;
			if (m_InaccessibleTenants.Add(safeSubScriptionId))
			{
				ULS.SendTraceTag(35452608u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "LogTenantUadpNotFound logs a site subscription ID for a tenant missing UADP. ID: '{0}'.", safeSubScriptionId.ToString());
			}
			else
			{
				ULS.SendTraceTag(35452609u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "LogTenantUadpNotFound skips a site subscription ID for which this error has already been logged. ID: '{0}'.", safeSubScriptionId.ToString());
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(35452610u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "LogTenantUadpNotFound fails. Exception: '{0}'.", ex);
		}
	}

	private void LogAndThrowOnInvalid(uint id, string name, SPClaimMigrationContext value)
	{
		SPArgumentHelper.LogAndThrowOnNull(id, ULSCat.msoulscat_WSS_Migrate, name, value);
		if (null == value.WebApplication)
		{
			ULS.SendTraceTag(id, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The argument's WebApplication property is null.");
			throw new ArgumentOutOfRangeException(name);
		}
		if (value.WebApplication.Id != m_WebApplication.Id)
		{
			ULS.SendTraceTag(id, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The argument's WebApplication property does not match this web application. Argument WebApplication: '{0}', Initialized WebApplication: '{1}'.", value.WebApplication.Id, m_WebApplication.Id);
			throw new ArgumentException(name);
		}
	}

	private string LogPrefixForSecurityPolicyMigration(string zoneName, SPPolicy policy)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (null != WebApplication)
		{
			stringBuilder.AppendFormat("SPWebApplication '{0}'", WebApplication.Id);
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

	private SPMigrateEntityCallbackResult MigrateEntityForSecurityPolicy(SPClaimMigrationContext context, SPMigrationEntity entity)
	{
		if (context == null)
		{
			ULS.SendTraceTag(20309004u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
			throw new ArgumentNullException("context");
		}
		if (null == context.WebApplication)
		{
			ULS.SendTraceTag(20309005u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context's WebApplication property is null.");
			throw new ArgumentException(null, "context");
		}
		if (context.WebApplication.Id != WebApplication.Id)
		{
			ULS.SendTraceTag(20309006u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context's WebApplication property does not match this web application. Context WebApplication: '{0}', Initialized WebApplication: '{1}'.", context.WebApplication.Id, WebApplication.Id);
			throw new ArgumentException(null, "context");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(20309007u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		SPMigrateEntityCallbackResult sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
		bool flag = false;
		if (GetEntityMigrationDataFromCache(entity))
		{
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
			flag = true;
		}
		else if (m_MigrateUserCallback != null)
		{
			sPMigrateEntityCallbackResult = GetEntityMigrationDataFromOldCallback(entity);
		}
		else if (MigrateEntityCallback != null)
		{
			sPMigrateEntityCallbackResult = GetEntityMigrationDataFromCallback(context, entity);
		}
		else
		{
			ULS.SendTraceTag(20309008u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Configuration error. No migrator configured.", LogPrefix());
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
		}
		if (SPMigrateEntityCallbackResult.Success == sPMigrateEntityCallbackResult && entity.IsAlreadyMigrated)
		{
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.AlreadyMigrated;
		}
		else if (SPMigrateEntityCallbackResult.Success == sPMigrateEntityCallbackResult)
		{
			if (string.IsNullOrEmpty(entity.MigratedKey))
			{
				ULS.SendTraceTag(20309009u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Couldn't find new key for entity. {1}.", LogPrefix(), entity.LogString());
				sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
			}
			else if (entity.MigratedKeyBytes == null)
			{
				ULS.SendTraceTag(20309010u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Couldn't find new key bytes for entity. {1}.", LogPrefix(), entity.LogString());
				sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
			}
			else if (!flag)
			{
				CacheEntityMigrationData(entity);
			}
		}
		return sPMigrateEntityCallbackResult;
	}

	private bool MigrateSecurityPolicies()
	{
		bool result = true;
		bool flag = false;
		bool hasChanged = false;
		foreach (KeyValuePair<int, SPPolicyCollection> securityPolicy in WebApplication.m_SecurityPolicies)
		{
			string zoneName = WebApplication.GetZoneName((SPUrlZone)securityPolicy.Key);
			if (!MigrateSecurityPolicyCollection(zoneName, securityPolicy.Value, out hasChanged))
			{
				result = false;
			}
			flag = flag || hasChanged;
		}
		if (flag)
		{
			WebApplication.Update();
		}
		return result;
	}

	private bool MigrateSecurityPolicy(string zoneName, SPPolicyCollection policyCollection, SPPolicy policy, out bool updatedPolicyCollection)
	{
		if (string.IsNullOrEmpty(zoneName))
		{
			ULS.SendTraceTag(20309011u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The zoneName is null or empty.");
			throw new ArgumentNullException("zoneName");
		}
		if (policyCollection == null)
		{
			ULS.SendTraceTag(20309012u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The policyCollection is null.");
			throw new ArgumentNullException("policyCollection");
		}
		if (policy == null)
		{
			ULS.SendTraceTag(20309013u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The policy is null.");
			throw new ArgumentNullException("policy");
		}
		ULS.SendTraceTag(20309014u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}: Starting migration of policy.", LogPrefixForSecurityPolicyMigration(zoneName, policy));
		SPMigrationEntity sPMigrationEntity = new SPMigrationEntity(policy);
		updatedPolicyCollection = false;
		SPClaimMigrationContext context = new SPClaimMigrationContext(WebApplication);
		SPMigrateEntityCallbackResult sPMigrateEntityCallbackResult = MigrateEntityForSecurityPolicy(context, sPMigrationEntity);
		if (sPMigrateEntityCallbackResult == SPMigrateEntityCallbackResult.Failure)
		{
			ULS.SendTraceTag(20309015u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Could not get migration data for entity so SKIPPING. Check migrator for further logs. {1}", LogPrefixForSecurityPolicyMigration(zoneName, policy), sPMigrationEntity.LogString());
			EventCounter.UserFailedCount++;
			return false;
		}
		if (SPMigrateEntityCallbackResult.FailureInvalidContext == sPMigrateEntityCallbackResult)
		{
			ULS.SendTraceTag(20309016u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Context for migration was marked as invalid. Check migrator for further logs. {1}", LogPrefixForSecurityPolicyMigration(zoneName, policy), sPMigrationEntity.LogString());
			EventCounter.UserFailedCount++;
			LogEntityResult(null, sPMigrationEntity, sPMigrateEntityCallbackResult);
			return false;
		}
		if (SPMigrateEntityCallbackResult.FailureCorruptEntityData == sPMigrateEntityCallbackResult)
		{
			ULS.SendTraceTag(20309017u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: User was marked as corrupt Check migrator for further logs. {1}", LogPrefixForSecurityPolicyMigration(zoneName, policy), sPMigrationEntity.LogString());
			EventCounter.UserFailedCount++;
			LogEntityResult(null, sPMigrationEntity, sPMigrateEntityCallbackResult);
			return false;
		}
		if (SPMigrateEntityCallbackResult.UnmigratedNotInSourceFormat == sPMigrateEntityCallbackResult)
		{
			ULS.SendTraceTag(20309018u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}: Entity was not in source format so can't migrate. Check migrator for further logs. {1}", LogPrefixForSecurityPolicyMigration(zoneName, policy), sPMigrationEntity.LogString());
			EventCounter.UserNotInSourceFormatCount++;
			LogEntityResult(null, sPMigrationEntity, sPMigrateEntityCallbackResult);
			return true;
		}
		if (SPMigrateEntityCallbackResult.UnmigratedUnhandledEntityData == sPMigrateEntityCallbackResult)
		{
			ULS.SendTraceTag(20309019u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}: Entity is marked unmigrated as the enity data was unhandled. {1}", LogPrefixForSecurityPolicyMigration(zoneName, policy), sPMigrationEntity.LogString());
			EventCounter.UserUnhandledCount++;
			LogEntityResult(null, sPMigrationEntity, sPMigrateEntityCallbackResult);
			return true;
		}
		if (SPMigrateEntityCallbackResult.UnmigratedIgnored == sPMigrateEntityCallbackResult)
		{
			ULS.SendTraceTag(20309020u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}: Entity is marked unmigrated as the enity data was ignored. {1}", LogPrefixForSecurityPolicyMigration(zoneName, policy), sPMigrationEntity.LogString());
			EventCounter.UserIgnoredCount++;
			LogEntityResult(null, sPMigrationEntity, sPMigrateEntityCallbackResult);
			return true;
		}
		if (SPMigrateEntityCallbackResult.Skipped == sPMigrateEntityCallbackResult)
		{
			ULS.SendTraceTag(20309021u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "{0}: Entity is marked as to be skipped so SKIPPING. {1}", LogPrefixForSecurityPolicyMigration(zoneName, policy), sPMigrationEntity.LogString());
			EventCounter.UserSkipped++;
			LogEntityResult(null, sPMigrationEntity, sPMigrateEntityCallbackResult);
			return true;
		}
		if (SPMigrateEntityCallbackResult.AlreadyMigrated == sPMigrateEntityCallbackResult)
		{
			ULS.SendTraceTag(20309022u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "{0}: Entity is already in proper state so skipping. {1}", LogPrefixForSecurityPolicyMigration(zoneName, policy), sPMigrationEntity.LogString());
			EventCounter.UserAlreadyMigrated++;
			LogEntityResult(null, sPMigrationEntity, sPMigrateEntityCallbackResult);
			return true;
		}
		if (251 < sPMigrationEntity.MigratedName.Length)
		{
			ULS.SendTraceTag(20309026u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: New name for entity is too long to use so SKIPPING. {1}", LogPrefixForSecurityPolicyMigration(zoneName, policy), sPMigrationEntity.LogString());
			EventCounter.UserFailedCount++;
			LogEntityResult(null, sPMigrationEntity, SPMigrateEntityCallbackResult.Failure);
			return false;
		}
		if (SPMigrateEntityCallbackResult.Success != sPMigrateEntityCallbackResult)
		{
			ULS.SendTraceTag(20309027u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Unknown status. {1}", LogPrefixForSecurityPolicyMigration(zoneName, policy), sPMigrationEntity.LogString());
			EventCounter.UserFailedCount++;
			LogEntityResult(null, sPMigrationEntity, sPMigrateEntityCallbackResult);
			return false;
		}
		bool result = true;
		if (policyCollection[sPMigrationEntity.MigratedName] != null)
		{
			policyCollection.Remove(sPMigrationEntity.MigratedName);
		}
		if (!policy.MigrateUser(sPMigrationEntity.MigratedName, sPMigrationEntity.MigratedKeyBytes))
		{
			ULS.SendTraceTag(20309056u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Failure to migrate policy. {1}.", LogPrefixForSecurityPolicyMigration(zoneName, policy), sPMigrationEntity.LogString());
			result = false;
		}
		else
		{
			updatedPolicyCollection = true;
		}
		ULS.SendTraceTag(20309057u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}: End migration of policy.", LogPrefixForSecurityPolicyMigration(zoneName, policy));
		return result;
	}

	private bool MigrateSecurityPolicyCollection(string zoneName, SPPolicyCollection policyCollection, out bool hasChanged)
	{
		bool result = true;
		bool updatedPolicyCollection = false;
		string value = new SecurityIdentifier(WellKnownSidType.LocalServiceSid, null).Translate(typeof(NTAccount)).Value;
		List<SPPolicy> list = new List<SPPolicy>();
		hasChanged = false;
		foreach (SPPolicy item in policyCollection)
		{
			list.Add(item);
		}
		foreach (SPPolicy item2 in list)
		{
			if (policyCollection.m_ZoneId != -1 || !string.Equals(item2.UserName, value, StringComparison.OrdinalIgnoreCase))
			{
				if (!MigrateSecurityPolicy(zoneName, policyCollection, item2, out updatedPolicyCollection))
				{
					result = false;
				}
				if (updatedPolicyCollection)
				{
					hasChanged = true;
					policyCollection.UpdateDictionaries();
				}
			}
		}
		return result;
	}

	private bool MigrateExternalSPAclStores()
	{
		bool result = true;
		try
		{
			IEnumerable<Guid> siteSubscriptionIds = null;
			if (m_AclStores == null || m_SiteSubscriptionEnumerator == null)
			{
				ULS.SendTraceTag(20829061u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "MigrateExternalSPAclStores takes no action because required components were not supplied to this migrator. Stores: '{0}', Site subscription enumerator: '{1}'.", (m_AclStores == null) ? "Null" : "Present", (m_SiteSubscriptionEnumerator == null) ? "Null" : "Present");
			}
			else if (!m_SiteSubscriptionEnumerator.TryGetSiteSubscriptionIdsToMigrate(out siteSubscriptionIds))
			{
				result = false;
				ULS.SendTraceTag(20829062u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "MigrateExternalSPAclStores failed to get tenant site subscription IDs to migrate.");
			}
			else
			{
				ULS.SendTraceTag(20829063u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Migrating external SPAcl stores. Store count: '{0}'.", m_AclStores.Count.ToString(CultureInfo.InvariantCulture));
				foreach (IMigratableSPAclStore aclStore in m_AclStores)
				{
					if (aclStore == null)
					{
						ULS.SendTraceTag(20829064u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "An SPAcl store was null. This shouldn't happen but at this point it isn't actually a failure.");
						continue;
					}
					ULS.SendTraceTag(20829065u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Migrating external SPAcl store. Name: '{0}'.", aclStore.GetStoreDisplayNameForLogging());
					ICollection<Guid> failedTenants = null;
					try
					{
						if (aclStore.MigrateTenantScopedSPAcls(siteSubscriptionIds, this, out failedTenants))
						{
							ULS.SendTraceTag(20829066u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Success migrating external SPAcl store. Name: '{0}'.", aclStore.GetStoreDisplayNameForLogging());
						}
						else
						{
							result = false;
							LogSPAclMigratorFailure(aclStore, null, failedTenants);
						}
					}
					catch (Exception migrationException)
					{
						result = false;
						LogSPAclMigratorFailure(aclStore, migrationException, failedTenants);
					}
				}
			}
		}
		catch (Exception ex)
		{
			result = false;
			ULS.SendTraceTag(20829067u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "MigrateExternalSPAclStores failed. Exception: '{0}'.", ex);
		}
		return result;
	}

	private void LogSPAclMigratorFailure(IMigratableSPAclStore store, Exception migrationException, ICollection<Guid> failedTenants)
	{
		try
		{
			if (store == null)
			{
				ULS.SendTraceTag(20829068u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "LogSPAclMigratorFailure receives a null store. Exception: '{0}'.", migrationException);
				return;
			}
			string text = string.Empty;
			if (migrationException != null)
			{
				text = migrationException.ToString();
			}
			StringBuilder stringBuilder = new StringBuilder();
			if (failedTenants != null)
			{
				foreach (Guid failedTenant in failedTenants)
				{
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0},", new object[1] { failedTenant.ToString() });
				}
			}
			string text2 = string.Format(CultureInfo.InvariantCulture, "Failure migrating external SPAcl store. Name: '{0}', Tenants: '{1}', Exception: '{2}'.", new object[3]
			{
				store.GetStoreDisplayNameForLogging(),
				stringBuilder.ToString(),
				text
			});
			ULS.SendTraceTag(20829069u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, text2);
			if (m_UserDataLogFile == null)
			{
				ULS.SendTraceTag(20829070u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "LogSPAclMigratorFailure is trying to write to user log file but the stream object is null.");
			}
			else
			{
				m_UserDataLogFile.WriteLine(text2);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20829071u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}, LogSPAclMigratorFailure failed. Exception: '{1}'.", LogPrefix(), ex);
		}
	}

	private bool MigrateThirdPartyData()
	{
		bool result = true;
		if (MigrationCache.Count != 0)
		{
			try
			{
				ULS.SendTraceTag(20309058u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}: Starting call to third party migrators.", LogPrefix());
				SPFarm.ThirdPartyMigrate(MigrationCache.Values, enforceSidHistoryIfPossible: false);
				ULS.SendTraceTag(20309059u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}: Ended call to third party migrators.", LogPrefix());
			}
			catch (Exception ex)
			{
				result = false;
				string text = SPUtility.ExceptionTraceString(ex, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected);
				ULS.SendTraceTag(20309060u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Calling third party migrators failed. Exception: '{1}' at '{2}'.", LogPrefix(), ex, text);
			}
		}
		return result;
	}

	private bool Cleanup()
	{
		bool result = true;
		if (MigrationInputParameters != null && null != MigrationInputParameters.Account && MigrationInputParameters.RemoveAccountPermissionsAfter)
		{
			try
			{
				ULS.SendTraceTag(20309061u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "{0}: Removing user 'Full Control' rights.", LogPrefix());
				m_Policy.PolicyRoleBindings.RemoveById(m_PolicyRole.Id);
				if (m_Policy.PolicyRoleBindings.Count == 0)
				{
					WebApplication.Policies.Remove(m_Policy.UserName);
				}
				WebApplication.Update();
				ULS.SendTraceTag(20309062u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "{0}: User has had 'Full Control' rights removed.", LogPrefix());
			}
			catch (Exception)
			{
				result = false;
				if (MigrationInputParameters.RemoveAccountPermissionsAfter)
				{
					ULS.SendTraceTag(20309063u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: User has been granted 'Full Control' rights which should have been removed but have not. Please corect this.", LogPrefix());
					MigrationFailures.Add(SPWebApplicationMigrationFailure.PermissionRemoveException);
				}
				throw;
			}
		}
		if (m_UserDataLogFile != null)
		{
			m_UserDataLogFile.Flush();
			m_UserDataLogFile.BaseStream.Dispose();
		}
		return result;
	}

	private void WriteEndOfMigrationLogs(bool topLevelMigrationResult)
	{
		try
		{
			ULSTraceLevel level = ULSTraceLevel.High;
			string text = string.Empty;
			if (!topLevelMigrationResult)
			{
				level = ULSTraceLevel.Unexpected;
				text = " and errors were reported. Please see log for specifics";
			}
			ULS.SendTraceTag(20309064u, ULSCat.msoulscat_WSS_Migrate, level, "{0}: Ended migration of web application{1}. Statistics: ContentDatabases '{2}', Site Collections '{3}', Users Succeeded '{4}', Users AlreadyMigrated '{5}', Users Failed '{6}', Users Not In Source Format: '{7}', Users Not Handled: '{8}', Users Skipped: '{9}', Users Ignored: '{10}'.", LogPrefix(), text, EventCounter.ContentDatabaseCount, EventCounter.SPSiteCount, EventCounter.UserSucceededCount, EventCounter.UserAlreadyMigrated, EventCounter.UserFailedCount, EventCounter.UserNotInSourceFormatCount, EventCounter.UserUnhandledCount, EventCounter.UserSkipped, EventCounter.UserIgnoredCount);
			ULS.SendTraceTag(20309065u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "{0}: Site statistics. Total SPSites: '{1}', Successfully migrated: '{2}', Skipped by design: '{3}', Not in content DB: '{4}', Failed: '{5}', Could not unlock (included in failure count): '{6}'.", LogPrefix(), EventCounter.SPSiteCount.ToString(CultureInfo.InvariantCulture), EventCounter.SPSiteSuccess.ToString(CultureInfo.InvariantCulture), EventCounter.SPSitesSkipped.ToString(CultureInfo.InvariantCulture), EventCounter.SPSitesNotInContentDb.ToString(CultureInfo.InvariantCulture), EventCounter.SPSitesMigrationError.ToString(CultureInfo.InvariantCulture), EventCounter.SPSitesCouldNotUnlock.ToString(CultureInfo.InvariantCulture));
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20309067u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "WriteEndOfMigrationLogs failed. Exception: '{0}'.", ex);
		}
	}

	private void CacheEntityMigrationData(SPMigrationEntity entity)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20309068u), ULSCat.msoulscat_WSS_Migrate, "entity", entity);
		SPMigrationRecord sPMigrationRecord = null;
		if (!entity.IsReadyToMigrate)
		{
			ULS.SendTraceTag(20309069u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Trying to cache data for entity that is not ready to migrate. {1}", LogPrefix(), entity.LogString());
		}
		else if (!entity.IncludesKey)
		{
			ULS.SendTraceTag(20309070u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Trying to cache data for entity that is not ready to migrate. {1}", LogPrefix(), entity.LogString());
		}
		else if (!MigrationCache.ContainsKey(entity.Key))
		{
			ULS.SendTraceTag(20309071u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "{0}: Caching entity data. {1}", LogPrefix(), entity.LogString());
			sPMigrationRecord = new SPMigrationRecord(entity);
			MigrationCache.Add(entity.Key, sPMigrationRecord);
		}
		else if ((sPMigrationRecord = MigrationCache[entity.Key]) == null)
		{
			ULS.SendTraceTag(20309072u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "{0}: Caching entity data. {1}", LogPrefix(), entity.LogString());
			sPMigrationRecord = new SPMigrationRecord(entity);
			MigrationCache[entity.Key] = sPMigrationRecord;
		}
		else
		{
			ULS.SendTraceTag(20309073u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "{0}: Entity is already cached so no operation. {1}", LogPrefix(), entity.LogString());
		}
	}

	private bool ExecuteSqlRequest()
	{
		bool result = false;
		try
		{
			ULS.SendTraceTag(20309074u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "{0}: Executing SQL update query.", LogPrefix());
			m_Site.ContentDatabase.SqlSession.ExecuteNonQuery(SqlBatchCommand);
			EventCounter.UserSucceededCount += EventCounter.UserPendingCount;
			EventCounter.UserPendingCount = 0;
			ULS.SendTraceTag(20309075u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "{0}: Successfully executed SQL update query.", LogPrefix());
			result = true;
		}
		catch (Exception ex)
		{
			string text = SPUtility.ExceptionTraceString(ex, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected);
			ULS.SendTraceTag(20309076u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "{0}: Execution of SQL update query failed. Exception: '{1}' at '{2}'.", LogPrefix(), ex, text);
			EventCounter.UserFailedCount += EventCounter.UserPendingCount;
			EventCounter.UserPendingCount = 0;
			m_MigrationFailures.Add(SPWebApplicationMigrationFailure.SqlException);
			result = false;
		}
		finally
		{
			SqlBatchCommand.Dispose();
			SqlBatchCommand = new SqlCommand();
		}
		return result;
	}

	private string LogPrefix()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (null != WebApplication)
		{
			stringBuilder.AppendFormat("SPWebApplication '{0}'", WebApplication.Id);
		}
		if (null != ContentDatabase)
		{
			stringBuilder.AppendFormat(", SPContentDatabase '{0}'", ContentDatabase.Id);
		}
		if (Site != null)
		{
			stringBuilder.AppendFormat(", SPSite '{0}'", Site.ID);
		}
		return stringBuilder.ToString();
	}

	private void LogEntityResult(SPClaimMigrationContext context, SPMigrationEntity entity, SPMigrateEntityCallbackResult migrationResult)
	{
		if (m_UserDataLogFile == null)
		{
			return;
		}
		string empty = string.Empty;
		empty = migrationResult switch
		{
			SPMigrateEntityCallbackResult.Failure => "Failure", 
			SPMigrateEntityCallbackResult.FailureInvalidContext => "InvalidContext", 
			SPMigrateEntityCallbackResult.FailureCorruptEntityData => "CorruptEntity", 
			_ => string.Empty, 
		};
		if (!string.IsNullOrEmpty(empty))
		{
			string text = WebApplication.ToString();
			if (context != null && context.Site != null)
			{
				text = context.Site.ID.ToString();
			}
			m_UserDataLogFile.WriteLine("{0},{1},{2},{3}", text, entity.Name, entity.Key, empty);
		}
	}
}
