using System;
using System.Collections.Generic;
using System.Security.Principal;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Claims;

public abstract class SPClaimsMigration : IMigrateEntityForWebApplicationCallback, IMigrateEntityCallback
{
	private SPClaimsMigrationConfiguration m_Configuration;

	private SPWebApplication m_WebApplication;

	private Dictionary<string, SPMigrationRecord> m_MigrationCacheByKey;

	private Dictionary<string, SPMigrationRecord> m_MigrationCacheByName;

	private static readonly object s_EnforceMigrationConsistencyLockObject = new object();

	private static bool? s_EnforceMigrationConsistencyValue;

	internal static bool EnforceMigrationConsistency
	{
		get
		{
			bool result = false;
			try
			{
				if (!s_EnforceMigrationConsistencyValue.HasValue)
				{
					lock (s_EnforceMigrationConsistencyLockObject)
					{
						if (s_EnforceMigrationConsistencyValue.HasValue)
						{
							result = s_EnforceMigrationConsistencyValue.Value;
						}
						else
						{
							s_EnforceMigrationConsistencyValue = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.EnforceMigrationConsistency);
							result = s_EnforceMigrationConsistencyValue.Value;
						}
					}
				}
				else
				{
					result = s_EnforceMigrationConsistencyValue.Value;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6961247u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Exception calculating update on feature EnforceMigrationConsistency. Exception: '{0}'.", ex);
				result = false;
			}
			return result;
		}
	}

	protected SPClaimsMigrationConfiguration Configuration => m_Configuration;

	protected SPWebApplication WebApplication
	{
		get
		{
			return m_WebApplication;
		}
		set
		{
			if (null == value)
			{
				ULS.SendTraceTag(6943820u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The value is null.");
				throw new ArgumentNullException("value");
			}
			m_WebApplication = value;
		}
	}

	internal Dictionary<string, SPMigrationRecord> KeyMigrationCache => m_MigrationCacheByKey;

	protected SPClaimsMigration(SPClaimsMigrationConfiguration configuration)
	{
		if (configuration == null)
		{
			ULS.SendTraceTag(6943819u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The configuration is null.");
			throw new ArgumentNullException("configuration");
		}
		m_Configuration = configuration;
		m_MigrationCacheByName = new Dictionary<string, SPMigrationRecord>(StringComparer.OrdinalIgnoreCase);
		m_MigrationCacheByKey = new Dictionary<string, SPMigrationRecord>(StringComparer.OrdinalIgnoreCase);
	}

	protected virtual bool ValidateContext(SPClaimMigrationContext context)
	{
		if (context == null)
		{
			ULS.SendTraceTag(6943821u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
			throw new ArgumentNullException("context");
		}
		bool flag = false;
		if (null != context.WebApplication)
		{
			if (null == m_WebApplication)
			{
				ULS.SendTraceTag(5895368u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Context includes web application but migrator isn't intialized for web application work. Context Web App: '{0}'.", context.WebApplication.Id);
				return false;
			}
			if (m_WebApplication.Id == context.WebApplication.Id)
			{
				ULS.SendTraceTag(5895369u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Context web application does matched web applicaiton migrator is initialized for. Context Web App: '{0}', Migrator Web App: '{1}'.", context.WebApplication.Id, m_WebApplication.Id);
				return true;
			}
			ULS.SendTraceTag(5895370u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Context web application does not match web applicaiton migrator is initialized for. Context Web App: '{0}', Migrator Web App: '{1}'.", context.WebApplication.Id, m_WebApplication.Id);
			return false;
		}
		if (null != context.Service)
		{
			if (null == m_WebApplication)
			{
				ULS.SendTraceTag(5895371u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Context is asking for service work and migrator ready for it.");
				return true;
			}
			ULS.SendTraceTag(5895372u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Context is asking for service work but migrator is intialized for web application work. Migrator Web App: '{0}'.", m_WebApplication.Id);
			return false;
		}
		ULS.SendTraceTag(5895373u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Unknown state for context.");
		return false;
	}

	protected virtual bool ValidateEntity(SPMigrationEntity entity, out SPMigrateEntityCallbackResult status)
	{
		return ValidateEntity(TaggingUtilities.ReserveTag(6961248u), entity, out status);
	}

	protected virtual bool ValidateEntity(uint id, SPMigrationEntity entity, out SPMigrateEntityCallbackResult status)
	{
		if (entity == null)
		{
			ULS.SendTraceTag(id, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		bool result = false;
		status = SPMigrateEntityCallbackResult.Failure;
		if (entity.AuthenticationType == SPWebApplication.AuthenticationMethod.Windows && IsValidWindowsLegacyAccount(entity))
		{
			ULS.SendTraceTag(id, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Entity is a windows legacy account that needs to remain for SharePoint functionality. {0}", entity.LogString());
			entity.IsAlreadyMigrated = true;
			status = SPMigrateEntityCallbackResult.AlreadyMigrated;
		}
		else if (SPWebApplication.AuthenticationMethod.Claims != entity.AuthenticationType)
		{
			ULS.SendTraceTag(id, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "Entity is not a claims user. {0}", entity.LogString());
			status = SPMigrateEntityCallbackResult.UnmigratedNotInSourceFormat;
		}
		else if (entity.NameClaim == null)
		{
			ULS.SendTraceTag(id, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Cannot decode entity name claim so failing. {0}", entity.LogString());
			status = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
		}
		else if (entity.IncludesKey && entity.KeyClaim == null)
		{
			ULS.SendTraceTag(id, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Cannot decode entity key claim so failing. {0}", entity.LogString());
			status = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
		}
		else if (entity.IsGroup && !string.Equals(entity.Name, entity.Key, StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(id, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Entity is declared as group but name and key don't match. {0}", entity.LogString());
			status = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
		}
		else
		{
			result = true;
		}
		return result;
	}

	private bool ValidateMigratedEntity(SPMigrationEntity entity)
	{
		if (entity == null)
		{
			ULS.SendTraceTag(6961250u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		return entity.IsValidForMigration;
	}

	protected virtual bool IsValidWindowsLegacyAccount(SPMigrationEntity entity)
	{
		if (entity == null)
		{
			ULS.SendTraceTag(6943822u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		bool flag = false;
		if (entity.Name == null)
		{
			ULS.SendTraceTag(5325907u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Windows user name is missing. '{0}'.", entity.LogString());
		}
		else if (!entity.IncludesKey)
		{
			flag = string.Equals("SHAREPOINT\\system", entity.Name, StringComparison.OrdinalIgnoreCase);
			if (!flag)
			{
				ULS.SendTraceTag(5895374u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Can't check for local service sid account as this entity doesn't include the key data. '{0}'.", entity.LogString());
			}
		}
		else if (entity.Key == null)
		{
			ULS.SendTraceTag(5325908u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Windows user key is missing. '{0}'.", entity.LogString());
			flag = false;
		}
		else
		{
			SecurityIdentifier securityIdentifier = new SecurityIdentifier(WellKnownSidType.LocalServiceSid, null);
			if (string.Equals(entity.Key, "S-1-0-0", StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(5895375u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Found Sharepint System Account. '{0}'.", entity.LogString());
				flag = true;
			}
			else if (string.Equals(entity.Key, securityIdentifier.Value, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(5895376u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Found LocalServiceSid Account. '{0}'.", entity.LogString());
				flag = true;
			}
		}
		return flag;
	}

	protected virtual bool IsWindowsClaimsUser(SPMigrationEntity entity)
	{
		if (entity == null)
		{
			ULS.SendTraceTag(6943823u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		bool flag = entity.NameClaim != null && SPActiveDirectoryClaimProvider.IsUserClaim(entity.NameClaim);
		if (flag)
		{
			if (!entity.IncludesKey)
			{
				ULS.SendTraceTag(5325909u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity does not have key so test name only for windows user status. '{0}'.", entity.LogString());
			}
			else if (entity.KeyClaim == null)
			{
				ULS.SendTraceTag(5325910u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Windows user name is claim but key is not. '{0}'.", entity.LogString());
				flag = false;
			}
			else if (!SPActiveDirectoryClaimProvider.IsUserKeyClaim(entity.KeyClaim))
			{
				ULS.SendTraceTag(5895377u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "User name claim is for windows user but key claim is not. '{0}'.", entity.LogString());
				flag = false;
			}
			else
			{
				ULS.SendTraceTag(5895378u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "User name claim and user key claim are for windows user. '{0}'.", entity.LogString());
				flag = true;
			}
		}
		return flag;
	}

	protected virtual bool IsWindowsClaimsSecurityGroup(SPMigrationEntity entity)
	{
		if (entity == null)
		{
			ULS.SendTraceTag(6943824u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		bool flag = entity.NameClaim != null && SPActiveDirectoryClaimProvider.IsSecurityGroupClaim(entity.NameClaim);
		if (flag)
		{
			if (!entity.IncludesKey)
			{
				ULS.SendTraceTag(5325911u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity does not have key so test name only for windows security group status. '{0}'.", entity.LogString());
			}
			else if (entity.KeyClaim == null)
			{
				ULS.SendTraceTag(5325912u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Security group name is claim but key is not. '{0}'.", entity.LogString());
				flag = false;
			}
			else if (!string.Equals(entity.Name, entity.Key, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(5325913u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Security group name and key inconsistent. '{0}'.", entity.LogString());
				flag = false;
			}
			else if (!SPActiveDirectoryClaimProvider.IsSecurityGroupClaim(entity.KeyClaim))
			{
				ULS.SendTraceTag(5895379u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Group name claim is for security group but key claim is not. '{0}'.", entity.LogString());
				flag = false;
			}
			else
			{
				ULS.SendTraceTag(5895380u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Group name claim and key claim are for security group. '{0}'.", entity.LogString());
				flag = true;
			}
		}
		return flag;
	}

	protected virtual bool IsWindowsClaimsEntity(SPMigrationEntity entity)
	{
		if (entity == null)
		{
			ULS.SendTraceTag(6943825u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		bool result = false;
		if (IsWindowsClaimsUser(entity) || IsWindowsClaimsSecurityGroup(entity))
		{
			result = true;
		}
		return result;
	}

	protected virtual bool IsTrustedClaimsUser(SPMigrationEntity entity, out string providerName)
	{
		if (entity == null)
		{
			ULS.SendTraceTag(8951057u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		bool flag = false;
		providerName = null;
		if (string.IsNullOrEmpty(entity.Name))
		{
			ULS.SendTraceTag(8951058u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Entity name is missing. '{0}'.", entity.LogString());
			return false;
		}
		if (entity.NameClaim == null)
		{
			ULS.SendTraceTag(8951059u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Entity is missing name claim. '{0}'.", entity.LogString());
			return false;
		}
		if (entity.IncludesKey && entity.KeyClaim == null)
		{
			ULS.SendTraceTag(8951060u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Entity is missing key claim. '{0}'.", entity.LogString());
			return false;
		}
		string providerName2 = SPUtility.GetProviderName(entity.Name);
		SPOriginalIssuerType issuerType = SPOriginalIssuers.GetIssuerType(entity.NameClaim.OriginalIssuer);
		providerName = SPOriginalIssuers.GetIssuerIdentifier(entity.NameClaim.OriginalIssuer);
		if (string.IsNullOrEmpty(providerName2))
		{
			ULS.SendTraceTag(8951061u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Entity name is not claim. '{0}'.", entity.LogString());
			return false;
		}
		if (!string.Equals(providerName2, "i", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(8951062u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity is not a trusted claims user. '{0}'.", entity.LogString());
			return false;
		}
		if (SPOriginalIssuerType.TrustedProvider != issuerType)
		{
			ULS.SendTraceTag(8951063u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity is not a trusted claims user. '{0}'.", entity.LogString());
			return false;
		}
		ULS.SendTraceTag(8951064u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Entity is trusted claims user. '{0}', TrustedProviderName: '{1}'.", entity.LogString(), providerName);
		return true;
	}

	protected virtual bool IsTrustedClaimsNonUser(SPMigrationEntity entity, out string providerName)
	{
		if (entity == null)
		{
			ULS.SendTraceTag(8951065u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		bool flag = false;
		providerName = null;
		if (string.IsNullOrEmpty(entity.Name))
		{
			ULS.SendTraceTag(8951066u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Entity name is missing. '{0}'.", entity.LogString());
			return false;
		}
		if (entity.NameClaim == null)
		{
			ULS.SendTraceTag(8951067u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Entity is missing name claim. '{0}'.", entity.LogString());
			return false;
		}
		if (entity.IncludesKey && entity.KeyClaim == null)
		{
			ULS.SendTraceTag(8951068u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Entity is missing key claim. '{0}'.", entity.LogString());
			return false;
		}
		string providerName2 = SPUtility.GetProviderName(entity.Name);
		SPOriginalIssuerType issuerType = SPOriginalIssuers.GetIssuerType(entity.NameClaim.OriginalIssuer);
		providerName = SPOriginalIssuers.GetIssuerIdentifier(entity.NameClaim.OriginalIssuer);
		if (string.IsNullOrEmpty(providerName2))
		{
			ULS.SendTraceTag(8951069u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Entity name is not claim. '{0}'.", entity.LogString());
			return false;
		}
		if (!string.Equals(providerName2, "c", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(8951070u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity is not a trusted claims non-user. '{0}'.", entity.LogString());
			return false;
		}
		if (SPOriginalIssuerType.TrustedProvider != issuerType)
		{
			ULS.SendTraceTag(8951071u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity is not a trusted claims non-user. '{0}'.", entity.LogString());
			return false;
		}
		ULS.SendTraceTag(8951072u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Entity is trusted claims non-user. '{0}', TrustedProviderName: '{1}'.", entity.LogString(), providerName);
		return true;
	}

	protected virtual bool IsEntityOnSourceSkipMigrationList(SPClaimMigrationContext context, SPMigrationEntity entity, ref SPMigrateEntityCallbackResult skipValue)
	{
		if (context == null)
		{
			ULS.SendTraceTag(6943826u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
			throw new ArgumentNullException("context");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(6943827u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		bool flag = false;
		if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenEnhancedMigrationForOnline))
		{
			return false;
		}
		return Configuration.IsEntityOnSourceSkipMigrationList(entity, ref skipValue);
	}

	protected virtual bool IsEntityOnSourceSkipMigrationList(SPClaimMigrationContext context, SPMigrationEntity entity)
	{
		if (context == null)
		{
			ULS.SendTraceTag(17690655u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
			throw new ArgumentNullException("context");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(17690656u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		bool flag = false;
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenEnhancedMigrationForOnline))
		{
			return false;
		}
		return Configuration.IsEntityOnSourceSkipMigrationList(entity);
	}

	protected abstract bool IsAlreadyMigrated(SPClaimMigrationContext context, SPMigrationEntity entity);

	protected abstract bool IsEntitySupportedForMigration(SPClaimMigrationContext context, SPMigrationEntity entity);

	protected virtual bool IsEntityAllUserClaim(SPClaimMigrationContext context, SPMigrationEntity entity)
	{
		if (context == null)
		{
			ULS.SendTraceTag(8951073u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
			throw new ArgumentNullException("context");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(8951074u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		return SPAllUserClaimProvider.IsClaimResolvable(entity.NameClaim);
	}

	protected virtual bool IsEntityToBeIgnored(SPClaimMigrationContext context, SPMigrationEntity entity)
	{
		if (context == null)
		{
			ULS.SendTraceTag(6943828u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
			throw new ArgumentNullException("context");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(6943829u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		bool result = false;
		if (entity.NameClaim == null)
		{
			ULS.SendTraceTag(5895381u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Cannot decode entity name claim so failing. {0}", entity.LogString());
			result = false;
		}
		else if (SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.SecurityTokenService, entity.NameClaim.OriginalIssuer))
		{
			ULS.SendTraceTag(5895382u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Security token service claim so ignoring it. {0}", entity.LogString());
			result = true;
		}
		else if (SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.ClaimProvider, entity.NameClaim.OriginalIssuer))
		{
			ULS.SendTraceTag(5895383u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Claim provider claim so ignoring it. {0}", entity.LogString());
			result = true;
		}
		return result;
	}

	protected abstract SPMigrateEntityCallbackResult ConvertSupportedEntity(SPClaimMigrationContext context, SPMigrationEntity entity);

	protected virtual bool IsMappedEntity(SPClaimMigrationContext context, SPMigrationEntity entity)
	{
		if (context == null)
		{
			ULS.SendTraceTag(6943830u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
			throw new ArgumentNullException("context");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(6943831u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		bool result = false;
		SPMigrationMappingData mappingDataForEntity = Configuration.GetMappingDataForEntity(entity);
		if (mappingDataForEntity != null)
		{
			result = true;
		}
		return result;
	}

	protected abstract SPMigrateEntityCallbackResult ConvertMappedEntity(SPClaimMigrationContext context, SPMigrationEntity entity);

	protected abstract SPMigrateEntityCallbackResult ConvertAllUserClaim(SPClaimMigrationContext context, SPMigrationEntity entity);

	protected virtual SPMigrateEntityCallbackResult ConvertFarmClaim(SPClaimMigrationContext context, SPMigrationEntity entity)
	{
		if (context == null)
		{
			ULS.SendTraceTag(6943832u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
			throw new ArgumentNullException("context");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(6943833u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		SPMigrateEntityCallbackResult sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
		Guid result = Guid.Empty;
		if (entity.IncludesKey && !entity.NameClaim.Equals(entity.KeyClaim))
		{
			ULS.SendTraceTag(5325914u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Farm claim isn't consistent. Farm Id: '{0}'.", entity.NameClaim.Value);
			return SPMigrateEntityCallbackResult.FailureCorruptEntityData;
		}
		if (!Guid.TryParse(entity.NameClaim.Value, out result))
		{
			ULS.SendTraceTag(5325915u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Farm claim value doesn't seem to be Guid. Farm Id: '{0}'.", entity.NameClaim.Value);
			return SPMigrateEntityCallbackResult.FailureCorruptEntityData;
		}
		if (Configuration.FarmIdMappings.ContainsKey(result))
		{
			ULS.SendTraceTag(5895384u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Found match for farm id claim. Farm Id: '{0}', Mapped Id: '{1}'.", result, Configuration.FarmIdMappings[result]);
			SPClaim sPClaim = SPSystemClaimProvider.CreateFarmClaim(Configuration.FarmIdMappings[result]);
			string migratedName = (entity.MigratedKey = sPClaim.ToEncodedString());
			entity.MigratedName = migratedName;
			return SPMigrateEntityCallbackResult.Success;
		}
		ULS.SendTraceTag(5325916u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "We can't find a match for the farm id so we can't convert. Farm Id: '{0}'.", result);
		return SPMigrateEntityCallbackResult.Skipped;
	}

	public virtual SPMigrateEntityCallbackResult ConvertEntity(SPClaimMigrationContext context, SPMigrationEntity entity)
	{
		if (context == null)
		{
			ULS.SendTraceTag(6943834u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
			throw new ArgumentNullException("context");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(6943835u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		SPMigrateEntityCallbackResult status = SPMigrateEntityCallbackResult.Failure;
		bool flag = false;
		try
		{
			if (!ValidateContext(context))
			{
				ULS.SendTraceTag(5325917u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Context is not valid.");
				status = SPMigrateEntityCallbackResult.FailureInvalidContext;
			}
			else if (ValidateEntity(entity, out status))
			{
				if (IsEntityOnSourceSkipMigrationList(context, entity))
				{
					ULS.SendTraceTag(5325922u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Entity is on source skip list so skipping. {0}", entity.LogString());
					status = SPMigrateEntityCallbackResult.Skipped;
				}
				else if (IsEntityOnSourceSkipMigrationList(context, entity, ref status))
				{
					ULS.SendTraceTag(17690657u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Entity is on source skip list so skipping. {0}", entity.LogString());
				}
				else if (IsAlreadyMigrated(context, entity))
				{
					ULS.SendTraceTag(5325923u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Entity is already a in destination format. {0}", entity.LogString());
					entity.IsAlreadyMigrated = true;
					status = SPMigrateEntityCallbackResult.AlreadyMigrated;
				}
				else if (flag = IsCachedEntity(entity))
				{
					ULS.SendTraceTag(5325952u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Using cached value. {0}", entity.LogString());
					status = SPMigrateEntityCallbackResult.Success;
				}
				else if (IsMappedEntity(context, entity))
				{
					ULS.SendTraceTag(5325953u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Starting to get mapped entity migration data. {0}", entity.LogString());
					status = ConvertMappedEntity(context, entity);
					ULS.SendTraceTag(5325954u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Finished getting mapped entity migration data. {0}", entity.LogString());
				}
				else if (IsEntitySupportedForMigration(context, entity))
				{
					ULS.SendTraceTag(5325955u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Starting to get supported entity migration data. {0}", entity.LogString());
					status = ConvertSupportedEntity(context, entity);
					ULS.SendTraceTag(5325956u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Finished getting supported entity migration data. {0}", entity.LogString());
				}
				else if (SPSystemClaimProvider.IsFarmClaim(entity.NameClaim))
				{
					ULS.SendTraceTag(5325957u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Starting to get farm entity migration data. {0}", entity.LogString());
					status = ConvertFarmClaim(context, entity);
					ULS.SendTraceTag(5325958u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Finished getting farm entity migration data. {0}", entity.LogString());
				}
				else if (IsEntityAllUserClaim(context, entity))
				{
					ULS.SendTraceTag(5325959u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Starting to get all users entity migration data. {0}", entity.LogString());
					status = ConvertAllUserClaim(context, entity);
					ULS.SendTraceTag(5325960u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Finished getting all users entity migration data. {0}", entity.LogString());
				}
				else if (IsEntityToBeIgnored(context, entity))
				{
					ULS.SendTraceTag(5895385u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Entity is being ignored. {0}", entity.LogString());
					status = SPMigrateEntityCallbackResult.UnmigratedIgnored;
				}
				else
				{
					ULS.SendTraceTag(5895386u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "Entity not handled by any codepaths. {0}", entity.LogString());
					status = SPMigrateEntityCallbackResult.UnmigratedUnhandledEntityData;
				}
			}
			if (SPMigrateEntityCallbackResult.Success == status && EnforceMigrationConsistency && !ValidateMigratedEntity(entity))
			{
				ULS.SendTraceTag(6961251u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Cancelling migration as the entity would be migrated to an invalid state. {0}", entity.LogString());
				status = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
			}
			if (!flag && SPMigrateEntityCallbackResult.Success == status)
			{
				CacheEntity(entity);
			}
		}
		catch (Exception ex)
		{
			status = SPMigrateEntityCallbackResult.Failure;
			ULS.SendTraceTag(5325961u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Could not convert entity due to exception. {0}, Exception: '{1}'.", entity.LogString(), ex.ToString());
		}
		return status;
	}

	public virtual bool IntializaForWebApplication(SPWebApplication webApplication)
	{
		if (null == webApplication)
		{
			ULS.SendTraceTag(6943836u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The webApplication is null.");
			throw new ArgumentNullException("webApplication");
		}
		bool result = true;
		m_WebApplication = webApplication;
		return result;
	}

	protected virtual bool CacheEntity(SPMigrationEntity entity)
	{
		if (entity == null)
		{
			ULS.SendTraceTag(6943837u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		bool flag = false;
		Dictionary<string, SPMigrationRecord> dictionary = (entity.IncludesKey ? m_MigrationCacheByKey : m_MigrationCacheByName);
		string key = (entity.IncludesKey ? entity.Key : entity.Name);
		if (!entity.IsReadyToMigrate)
		{
			ULS.SendTraceTag(5325962u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Trying to cache data for entity that is not ready to migrate. {0}", entity.LogString());
			return false;
		}
		if (!dictionary.ContainsKey(key))
		{
			ULS.SendTraceTag(5325963u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Caching entity data. {0}", entity.LogString());
			SPMigrationRecord value = new SPMigrationRecord(entity);
			dictionary.Add(key, value);
			return true;
		}
		if (dictionary[key] == null)
		{
			ULS.SendTraceTag(5325964u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Caching entity data. {0}", entity.LogString());
			SPMigrationRecord value2 = new SPMigrationRecord(entity);
			dictionary[key] = value2;
			return true;
		}
		ULS.SendTraceTag(5325965u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Entity is already cached so no operation. {0}", entity.LogString());
		return true;
	}

	protected virtual bool IsCachedEntity(SPMigrationEntity entity)
	{
		if (entity == null)
		{
			ULS.SendTraceTag(6943838u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		bool result = false;
		SPMigrationRecord sPMigrationRecord = null;
		Dictionary<string, SPMigrationRecord> dictionary = (entity.IncludesKey ? m_MigrationCacheByKey : m_MigrationCacheByName);
		string key = (entity.IncludesKey ? entity.Key : entity.Name);
		if (dictionary == null)
		{
			ULS.SendTraceTag(5325966u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Missing cache data. {0}", entity.LogString());
		}
		else if (dictionary.Count == 0)
		{
			ULS.SendTraceTag(5325967u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "No cache data. {0}", entity.LogString());
		}
		else if (!dictionary.ContainsKey(key))
		{
			ULS.SendTraceTag(5325968u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "No cache data for entity. {0}", entity.LogString());
		}
		else if ((sPMigrationRecord = dictionary[key]) == null)
		{
			ULS.SendTraceTag(5325969u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Null data cached. {0}", entity.LogString());
		}
		else
		{
			entity.MigratedName = sPMigrationRecord.MigratedName;
			if (entity.IncludesKey)
			{
				entity.MigratedKey = sPMigrationRecord.MigratedKey;
			}
			result = true;
			ULS.SendTraceTag(5325970u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Found cache data. {0}", entity.LogString());
		}
		return result;
	}
}
