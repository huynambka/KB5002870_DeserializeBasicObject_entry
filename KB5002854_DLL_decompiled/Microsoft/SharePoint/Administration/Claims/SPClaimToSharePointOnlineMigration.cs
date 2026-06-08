using System;
using System.Security.Principal;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Claims;

public sealed class SPClaimToSharePointOnlineMigration : SPFormsClaimMigration
{
	private const string AllUsersRolePrefix = "SPO-GRID-ALL-USERS";

	private const string AllExternalUsersRolePrefix = "SPO-GRID-ALL-EXTERNAL-USERS";

	private const string s_TenantClaimProviderIssuer = "Tenant";

	private static readonly Guid AuthZenMigrationSkipEveryoneClaim = new Guid("606bd1c6-5ddb-4d3f-b959-e788c72ffbbc");

	private static readonly Guid AuthZenMigrationAllowObjectIdMigration = new Guid("38808DD9-E62A-46FB-9F69-5C15007BD28B");

	private new SPClaimToSharePointOnlineMigrationConfiguration Configuration => base.Configuration as SPClaimToSharePointOnlineMigrationConfiguration;

	protected override bool UseUserKey => true;

	public SPClaimToSharePointOnlineMigration(SPClaimToSharePointOnlineMigrationConfiguration configuration)
		: base(configuration)
	{
	}

	public override bool IntializaForWebApplication(SPWebApplication webApplication)
	{
		if (null == webApplication)
		{
			ULS.SendTraceTag(6943873u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The webApplication is null.");
			throw new ArgumentNullException("webApplication");
		}
		bool flag = true;
		if (!webApplication.UseClaimsAuthentication)
		{
			ULS.SendTraceTag(5325982u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "WebApplication is not in claims mode. SPWebApplicaiton: '{0}'.", webApplication.Id);
			flag = false;
		}
		else
		{
			ULS.SendTraceTag(5325983u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Successfully intialized for migration of web applicaiton. WebApplication: '{0}'.", webApplication.Id);
			flag = true;
			base.WebApplication = webApplication;
		}
		return flag;
	}

	protected override bool IsAlreadyMigrated(SPClaimMigrationContext context, SPMigrationEntity entity)
	{
		if (context == null)
		{
			ULS.SendTraceTag(6943874u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
			throw new ArgumentNullException("context");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(6943875u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		bool flag = false;
		if (IsFormsClaimsUser(context, entity) || IsFormsClaimsRole(context, entity))
		{
			flag = true;
			ULS.SendTraceTag(8951115u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Entity is already migrated. {0}, AlreadyMigrated: '{1}'.", entity.LogString(), flag);
		}
		else
		{
			flag = false;
			ULS.SendTraceTag(8951116u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity is NOT already migrated. {0}, AlreadyMigrated: '{1}'.", entity.LogString(), flag);
		}
		return flag;
	}

	protected override bool IsEntitySupportedForMigration(SPClaimMigrationContext context, SPMigrationEntity entity)
	{
		if (context == null)
		{
			ULS.SendTraceTag(6943876u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
			throw new ArgumentNullException("context");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(6943877u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		return false;
	}

	private bool IsMappedEntityV1(SPClaimMigrationContext context, SPMigrationEntity entity)
	{
		if (context == null)
		{
			ULS.SendTraceTag(6943878u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
			throw new ArgumentNullException("context");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(6943879u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		bool flag = false;
		if (!IsWindowsClaimsEntity(entity))
		{
			return false;
		}
		return base.IsMappedEntity(context, entity);
	}

	protected override bool IsMappedEntity(SPClaimMigrationContext context, SPMigrationEntity entity)
	{
		bool flag = false;
		if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenEnhancedMigrationForOnline))
		{
			return IsMappedEntityV1(context, entity);
		}
		return IsMappedEntityV2(context, entity);
	}

	protected override bool IsEntityAllUserClaim(SPClaimMigrationContext context, SPMigrationEntity entity)
	{
		bool flag = false;
		if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenEnhancedMigrationForOnline))
		{
			return base.IsEntityAllUserClaim(context, entity);
		}
		return IsEntityAllUserClaimV2(context, entity);
	}

	protected override SPMigrateEntityCallbackResult ConvertSupportedEntity(SPClaimMigrationContext context, SPMigrationEntity entity)
	{
		SPMigrateEntityCallbackResult result = SPMigrateEntityCallbackResult.Failure;
		ULS.SendTraceTag(5895395u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Called ConvertSupportedEntity which isn't supported for online migration. {0}.", entity.LogString());
		return result;
	}

	private SPMigrateEntityCallbackResult ConvertWindowsUserToMappedValue(SPClaimMigrationContext context, SPMigrationMappingData mappedValues, SPMigrationEntity entity)
	{
		if (context == null)
		{
			ULS.SendTraceTag(6943880u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
			throw new ArgumentNullException("context");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(6943881u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		if (mappedValues == null)
		{
			throw new ArgumentNullException("mappedValues");
		}
		if (!IsWindowsClaimsUser(entity))
		{
			throw new ArgumentException(null, "entity");
		}
		SPMigrateEntityCallbackResult sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
		if (entity.NameClaim == null)
		{
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
			ULS.SendTraceTag(5895424u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Cannot decode entity name claim so failing. {0}.", entity.LogString());
		}
		else if (entity.IncludesKey && entity.KeyClaim == null)
		{
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
			ULS.SendTraceTag(5895425u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Cannot decode entity key claim so failing. {0}.", entity.LogString());
		}
		else
		{
			SPClaim sPClaim = new SPClaim(SPFormsClaimProvider.FormsUserClaimType, mappedValues.MigratedName, SPFormsClaimProvider.FormsUserClaimValueType, FormsUserOriginalIssuer);
			entity.MigratedName = sPClaim.ToEncodedString();
			if (entity.IncludesKey)
			{
				SPClaim sPClaim2 = new SPClaim(SPClaimTypes.ProviderUserKey, mappedValues.MigratedKey, SPClaimValueTypes.String, FormsUserOriginalIssuer);
				string user = SPClaimEncodingManager.EncodeClaimIntoFormsSuffix(sPClaim2.ClaimType, sPClaim2.Value, sPClaim2.ValueType, sPClaim2.OriginalIssuer);
				entity.MigratedKey = SPUtility.FormatAccountName("i", user);
			}
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
			ULS.SendTraceTag(5325984u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Successfully migrated windows claim user to sharepoint online user. {0}, {1}.", entity.LogString(), mappedValues.LogString());
		}
		return sPMigrateEntityCallbackResult;
	}

	private SPMigrateEntityCallbackResult ConvertWindowsSecurityGroupToMappedValue(SPClaimMigrationContext context, SPMigrationMappingData mappedValues, SPMigrationEntity entity)
	{
		if (context == null)
		{
			ULS.SendTraceTag(6943882u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
			throw new ArgumentNullException("context");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(6943883u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		if (mappedValues == null)
		{
			ULS.SendTraceTag(8951117u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The mappedValues is null.");
			throw new ArgumentNullException("mappedValues");
		}
		if (!IsWindowsClaimsSecurityGroup(entity))
		{
			ULS.SendTraceTag(8951118u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is not a windows security group.");
			throw new ArgumentException(null, "entity");
		}
		SPMigrateEntityCallbackResult result = SPMigrateEntityCallbackResult.Failure;
		if (entity.NameClaim == null)
		{
			result = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
			ULS.SendTraceTag(5895426u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Cannot decode entity name claim so failing. {0}.", entity.LogString());
		}
		else if (entity.IncludesKey && entity.KeyClaim == null)
		{
			result = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
			ULS.SendTraceTag(5895427u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Cannot decode entity key claim so failing. {0}.", entity.LogString());
		}
		else if (SPKillSwitch.IsActivated(AuthZenMigrationAllowObjectIdMigration, "5/5/2018", "Auth migration to object id.") || (!SPKillSwitch.IsActivated(AuthZenMigrationAllowObjectIdMigration, "5/5/2018", "Auth migration to object id.") && !Configuration.ObjectIdMode))
		{
			bool flag = true;
			try
			{
				new SecurityIdentifier(mappedValues.MigratedName);
				if (mappedValues.IncludesKey)
				{
					new SecurityIdentifier(mappedValues.MigratedKey);
				}
			}
			catch (Exception)
			{
				ULS.SendTraceTag(5325985u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Migration data for security group does not appear to be a valid SID. {0}, {1}.", entity.LogString(), mappedValues.LogString());
				flag = false;
				result = SPMigrateEntityCallbackResult.Failure;
			}
			if (flag)
			{
				SPClaim sPClaim = new SPClaim(SPFormsClaimProvider.FormsRoleClaimType, mappedValues.MigratedName, SPFormsClaimProvider.FormsRoleClaimValueType, FormsRoleOriginalIssuer);
				entity.MigratedName = sPClaim.ToEncodedString();
				if (entity.IncludesKey)
				{
					SPClaim sPClaim2 = new SPClaim(SPFormsClaimProvider.FormsRoleClaimType, mappedValues.MigratedKey, SPFormsClaimProvider.FormsRoleClaimValueType, FormsRoleOriginalIssuer);
					entity.MigratedKey = sPClaim2.ToEncodedString();
				}
				result = SPMigrateEntityCallbackResult.Success;
				ULS.SendTraceTag(5325986u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Successfully migrated windows claim security group to sharepoint online role claim. {0}, {1}.", entity.LogString(), mappedValues.LogString());
			}
		}
		else
		{
			bool flag2 = true;
			Guid result2 = Guid.Empty;
			try
			{
				if (!Guid.TryParse(mappedValues.MigratedName, out result2))
				{
					flag2 = false;
				}
				if (mappedValues.IncludesKey && !Guid.TryParse(mappedValues.MigratedKey, out result2))
				{
					flag2 = false;
				}
			}
			catch (Exception)
			{
				ULS.SendTraceTag(37246535u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Migration data for security group does not appear to be a valid GUID. {0}, {1}.", entity.LogString(), mappedValues.LogString());
				flag2 = false;
				result = SPMigrateEntityCallbackResult.Failure;
			}
			if (flag2)
			{
				SPClaim sPClaim3 = new SPClaim(SPClaimTypes.GroupObjectId, mappedValues.MigratedName.ToString(), SPClaimValueTypes.String, SPOriginalIssuers.Format(SPOriginalIssuerType.ClaimProvider, "Tenant"));
				entity.MigratedName = sPClaim3.ToEncodedString();
				if (entity.IncludesKey)
				{
					SPClaim sPClaim4 = new SPClaim(SPClaimTypes.GroupObjectId, mappedValues.MigratedKey.ToString(), SPClaimValueTypes.String, SPOriginalIssuers.Format(SPOriginalIssuerType.ClaimProvider, "Tenant"));
					entity.MigratedKey = sPClaim4.ToEncodedString();
				}
				result = SPMigrateEntityCallbackResult.Success;
				ULS.SendTraceTag(37246536u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Successfully migrated windows claim security group to sharepoint online role claim. {0}, {1}.", entity.LogString(), mappedValues.LogString());
			}
		}
		return result;
	}

	protected override SPMigrateEntityCallbackResult ConvertMappedEntity(SPClaimMigrationContext context, SPMigrationEntity entity)
	{
		if (context == null)
		{
			ULS.SendTraceTag(6943884u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
			throw new ArgumentNullException("context");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(6943885u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		SPMigrateEntityCallbackResult sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
		SPMigrationMappingData mappingDataForEntity = Configuration.GetMappingDataForEntity(entity);
		string providerName = null;
		bool flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenEnhancedMigrationForOnline);
		if (mappingDataForEntity == null)
		{
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
			ULS.SendTraceTag(5325987u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Couldn't find mapping. {0}.", entity.LogString());
		}
		else if (entity.IncludesKey && entity.IncludesKey != mappingDataForEntity.IncludesKey)
		{
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
			ULS.SendTraceTag(5632028u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Entity has key data but migration data does not so can't migrate entity. {0}, {1}.", entity.LogString(), mappingDataForEntity.LogString());
		}
		else if (IsWindowsClaimsSecurityGroup(entity))
		{
			sPMigrateEntityCallbackResult = ConvertWindowsSecurityGroupToMappedValue(context, mappingDataForEntity, entity);
		}
		else if (IsWindowsClaimsUser(entity))
		{
			sPMigrateEntityCallbackResult = (flag ? ConvertUserToMappedValue(context, mappingDataForEntity, entity) : ConvertWindowsUserToMappedValue(context, mappingDataForEntity, entity));
		}
		else if (flag && IsTrustedClaimsNonUser(entity, out providerName))
		{
			sPMigrateEntityCallbackResult = ConvertTrustedNonUserToMappedValue(context, mappingDataForEntity, entity);
		}
		else if (flag && IsTrustedClaimsUser(entity, out providerName))
		{
			sPMigrateEntityCallbackResult = ConvertUserToMappedValue(context, mappingDataForEntity, entity);
		}
		else
		{
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
			ULS.SendTraceTag(5326016u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Mapped entity is of unknown type so we did not migrate it. {0}.", entity.LogString());
		}
		return sPMigrateEntityCallbackResult;
	}

	private SPMigrateEntityCallbackResult ConvertAllUserClaimV1(SPClaimMigrationContext context, SPMigrationEntity entity)
	{
		if (context == null)
		{
			ULS.SendTraceTag(6943886u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
			throw new ArgumentNullException("context");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(6943887u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		SPMigrateEntityCallbackResult sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
		SPClaim sPClaim = SPAllUserClaimProvider.CreateIdentityProviderClaim(SPIdentityProviderTypes.Windows, null);
		if (entity.IncludesKey && entity.KeyClaim == null)
		{
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
			ULS.SendTraceTag(5326017u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Cannot decode entity key claim so failing. {0}.", entity.LogString());
		}
		else if (entity.Name == null)
		{
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
			ULS.SendTraceTag(5326018u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Cannot decode entity name claim so failing. {0}.", entity.LogString());
		}
		else if (entity.IncludesKey && !entity.Name.Equals(entity.Key))
		{
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
			ULS.SendTraceTag(5326019u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Configuration is incorect as key and name don't match. {0}.", entity.LogString());
		}
		else if (SPAllUserClaimProvider.IsAuthenticatedUserClaim(entity.NameClaim))
		{
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.AlreadyMigrated;
			ULS.SendTraceTag(5326020u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "All authenticated users stays as is. {0}.", entity.LogString());
		}
		else if (sPClaim.Equals(entity.NameClaim))
		{
			string role = SPUtility.FormatAccountName(Configuration.RoleProviderName, "SPO-GRID-ALL-USERS/" + Configuration.TenantId.ToString());
			SPClaim sPClaim2 = SPFormsClaimProvider.CreateRoleClaim(role);
			string text = sPClaim2.ToEncodedString();
			SPUser byLoginNoThrow = context.Site.RootWeb.SiteUsers.GetByLoginNoThrow(text);
			if (byLoginNoThrow != null)
			{
				sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.AlreadyMigrated;
				ULS.SendTraceTag(18634442u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Entity is to be migrated to all authenticated tenant users but it already exists. {0}", entity.LogString());
			}
			else
			{
				entity.MigratedName = text;
				if (entity.IncludesKey)
				{
					entity.MigratedKey = entity.MigratedName;
				}
				sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
				ULS.SendTraceTag(5895428u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "All authenticated windows users is being migrated to all authenticated tenant users. {0}.", entity.LogString());
			}
		}
		else
		{
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
			ULS.SendTraceTag(5895429u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Unhandled all user claim. Not migrating. {0}.", entity.LogString());
		}
		return sPMigrateEntityCallbackResult;
	}

	protected override SPMigrateEntityCallbackResult ConvertAllUserClaim(SPClaimMigrationContext context, SPMigrationEntity entity)
	{
		SPMigrateEntityCallbackResult sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
		if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenEnhancedMigrationForOnline))
		{
			return ConvertAllUserClaimV1(context, entity);
		}
		return ConvertAllUserClaimV2(context, entity);
	}

	private bool ValidateClaimsEntity(uint id, SPMigrationEntity entity)
	{
		bool flag = false;
		SPMigrateEntityCallbackResult status;
		return ValidateClaimsEntity(id, entity, out status);
	}

	private bool ValidateClaimsEntity(uint id, SPMigrationEntity entity, out SPMigrateEntityCallbackResult status)
	{
		bool flag = false;
		if (entity != null && entity.AuthenticationType == SPWebApplication.AuthenticationMethod.Windows)
		{
			ULS.SendTraceTag(id, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "Entity is not a claims entity. {0}", entity.LogString());
			flag = false;
			status = SPMigrateEntityCallbackResult.UnmigratedNotInSourceFormat;
		}
		else
		{
			flag = ValidateEntity(id, entity, out status);
		}
		return flag;
	}

	private bool IsEntityAllUserClaimV2(SPClaimMigrationContext context, SPMigrationEntity entity)
	{
		if (context == null)
		{
			ULS.SendTraceTag(8951119u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
			throw new ArgumentNullException("context");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(8951120u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		bool flag = false;
		if (!ValidateClaimsEntity(TaggingUtilities.ReserveTag(8951121u), entity))
		{
			flag = false;
		}
		else if (!base.IsEntityAllUserClaim(context, entity))
		{
			flag = false;
		}
		else if (SPAllUserClaimProvider.IsAuthenticatedUserClaim(entity.NameClaim, authenticated: true))
		{
			flag = true;
			ULS.SendTraceTag(8951122u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Entity is the all authenticed uers claim. {0}, SupportedForMigration: '{1}'.", entity.LogString(), flag);
		}
		else if (Configuration.WindowsAllUserClaim.Equals(entity.NameClaim))
		{
			flag = Configuration.MigrateWindowsEntities;
			ULS.SendTraceTag(8951123u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Entity is the all windows uers claim. {0}, SupportedForMigration: '{1}'.", entity.LogString(), flag);
		}
		else if (Configuration.MigrateTrustedRegularUsers && Configuration.TrustedRegularUsersAllUserClaim.Equals(entity.NameClaim))
		{
			flag = true;
			ULS.SendTraceTag(8951124u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Entity is the all trusted regular users. {0}, SupportedForMigration: '{1}'.", entity.LogString(), flag);
		}
		else if (Configuration.MigrateTrustedExternalUsers && Configuration.TrustedExternalUsersAllUserClaim.Equals(entity.NameClaim))
		{
			flag = true;
			ULS.SendTraceTag(8951125u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Entity is the all trusted external users. {0}, SupportedForMigration: '{1}'.", entity.LogString(), flag);
		}
		else if (SPClaimTypes.Equals(SPClaimTypes.IdentityProvider, entity.NameClaim.ClaimType) && SPClaimValueTypes.Equals(SPClaimValueTypes.String, entity.NameClaim.ValueType) && SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.SecurityTokenService, entity.NameClaim.OriginalIssuer))
		{
			flag = false;
			ULS.SendTraceTag(8951126u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "Entity is an identity provider claim but not one we support migrating. {0}, SupportedForMigration: '{1}'.", entity.LogString(), flag);
		}
		else
		{
			flag = false;
			ULS.SendTraceTag(8951127u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Entity is not supported for automated migration without mapping file entry. {0}, SupportedForMigration: '{1}'.", entity.LogString(), flag);
		}
		return flag;
	}

	private bool IsMappedEntityV2(SPClaimMigrationContext context, SPMigrationEntity entity)
	{
		if (context == null)
		{
			ULS.SendTraceTag(8951128u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
			throw new ArgumentNullException("context");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(8951129u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		bool flag = false;
		string providerName = null;
		if (!ValidateClaimsEntity(TaggingUtilities.ReserveTag(8951130u), entity))
		{
			flag = false;
		}
		else if (IsWindowsClaimsEntity(entity))
		{
			if (Configuration.MigrateWindowsEntities)
			{
				flag = base.IsMappedEntity(context, entity);
				if (!flag)
				{
					ULS.SendTraceTag(8951131u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "Entity is windows claims entity but it is not mapped. {0}, IsMappedEntity: '{1}'.", entity.LogString(), flag);
				}
			}
			else
			{
				flag = false;
				ULS.SendTraceTag(8951132u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Entity is windows claims entity but we aren't migrating that data. {0}, IsMappedEntity: '{1}'.", entity.LogString(), flag);
			}
		}
		else if (IsTrustedClaimsNonUser(entity, out providerName) || IsTrustedClaimsUser(entity, out providerName))
		{
			if (!Configuration.MigrateTrustedEntities)
			{
				flag = false;
				ULS.SendTraceTag(8951133u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Entity is trusted claims entity but we aren't migrating that data. {0}, IsMappedEntity: '{1}'.", entity.LogString(), flag);
			}
			else if (Configuration.MigrateTrustedRegularUsers && string.Equals(providerName, Configuration.TrustedLoginProviderNameForRegularUsers, StringComparison.OrdinalIgnoreCase))
			{
				flag = base.IsMappedEntity(context, entity);
				if (!flag)
				{
					ULS.SendTraceTag(8951134u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "Entity is regular trusted claims entity but it is not mapped. {0}, IsMappedEntity: '{1}'.", entity.LogString(), flag);
				}
			}
			else if (Configuration.MigrateTrustedExternalUsers && string.Equals(providerName, Configuration.TrustedLoginProviderNameForExternalUsers, StringComparison.OrdinalIgnoreCase))
			{
				flag = base.IsMappedEntity(context, entity);
				if (!flag)
				{
					ULS.SendTraceTag(8951135u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "Entity is external trusted claims entity but it is not mapped. {0}, IsMappedEntity: '{1}'.", entity.LogString(), flag);
				}
			}
			else
			{
				flag = false;
				ULS.SendTraceTag(8951136u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Entity is trusted claims entity but not one we are migrating. {0}, IsMappedEntity: '{1}'.", entity.LogString(), flag);
			}
		}
		else
		{
			ULS.SendTraceTag(8951137u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity is not supported for mapping file migration. {0}, IsMappedEntity: '{1}'.", entity.LogString(), flag);
			flag = false;
		}
		return flag;
	}

	private SPMigrateEntityCallbackResult ConvertToAllTenantUsers(SPClaimMigrationContext context, SPMigrationEntity entity)
	{
		if (context == null)
		{
			ULS.SendTraceTag(8951138u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
			throw new ArgumentNullException("context");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(8951139u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		SPMigrateEntityCallbackResult status = SPMigrateEntityCallbackResult.Failure;
		if (ValidateClaimsEntity(TaggingUtilities.ReserveTag(8951168u), entity, out status))
		{
			string role = SPUtility.FormatAccountName(Configuration.RoleProviderName, "SPO-GRID-ALL-USERS/" + Configuration.TenantId.ToString());
			SPClaim sPClaim = SPFormsClaimProvider.CreateRoleClaim(role);
			string text = sPClaim.ToEncodedString();
			SPUser byLoginNoThrow = context.Site.RootWeb.SiteUsers.GetByLoginNoThrow(text);
			if (byLoginNoThrow != null)
			{
				status = SPMigrateEntityCallbackResult.AlreadyMigrated;
				ULS.SendTraceTag(18634443u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Entity is to be migrated to all authenticated tenant users but it already exists. {0}", entity.LogString());
			}
			else
			{
				entity.MigratedName = text;
				if (!SPPrincipalMigrator.AuthZenMigrationClaimsTitleUpdateKillSwitchEnabled())
				{
					if (context.Site != null && context.Site.RootWeb != null)
					{
						entity.MigratedTitle = SPResource.GetString(context.Site.RootWeb.UICulture, "AllUsersExceptExternalClaimValue");
					}
					else
					{
						entity.MigratedTitle = SPResource.GetString("AllUsersExceptExternalClaimValue");
					}
				}
				if (entity.IncludesKey)
				{
					entity.MigratedKey = entity.MigratedName;
				}
				status = SPMigrateEntityCallbackResult.Success;
				ULS.SendTraceTag(8951169u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Entity is being migrated to all authenticated tenant users. {0}", entity.LogString());
			}
		}
		return status;
	}

	private SPMigrateEntityCallbackResult ConvertAllUserClaimV2(SPClaimMigrationContext context, SPMigrationEntity entity)
	{
		if (context == null)
		{
			ULS.SendTraceTag(8951170u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
			throw new ArgumentNullException("context");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(8951171u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		SPMigrateEntityCallbackResult status = SPMigrateEntityCallbackResult.Failure;
		if (ValidateClaimsEntity(TaggingUtilities.ReserveTag(8951172u), entity, out status))
		{
			if (!SPKillSwitch.IsActivated(AuthZenMigrationSkipEveryoneClaim, "10/31/2016", "SPIN_Auth_Migration") && SPGlobal.IsSPOSingleTenant && SPAllUserClaimProvider.IsClaimEveryone(entity.NameClaim))
			{
				ULS.SendTraceTag(19800129u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Do NOT migrate Everyone claim, skipping, Entity: '{0}'.", entity.LogString());
				status = SPMigrateEntityCallbackResult.Skipped;
			}
			else if (SPAllUserClaimProvider.IsAuthenticatedUserClaim(entity.NameClaim, authenticated: true))
			{
				status = ConvertToAllTenantUsers(context, entity);
			}
			else if (Configuration.MigrateWindowsEntities && Configuration.WindowsAllUserClaim.Equals(entity.NameClaim))
			{
				status = ConvertToAllTenantUsers(context, entity);
			}
			else if (Configuration.MigrateTrustedRegularUsers && Configuration.TrustedRegularUsersAllUserClaim.Equals(entity.NameClaim))
			{
				status = ConvertToAllTenantUsers(context, entity);
			}
			else if (Configuration.MigrateTrustedExternalUsers && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenEnhancedMigrationForOnlineSupportsAllExternalUsers) && Configuration.TrustedExternalUsersAllUserClaim.Equals(entity.NameClaim))
			{
				string role = SPUtility.FormatAccountName(Configuration.RoleProviderName, "SPO-GRID-ALL-EXTERNAL-USERS/" + Configuration.TenantId.ToString());
				SPClaim sPClaim = SPFormsClaimProvider.CreateRoleClaim(role);
				entity.MigratedName = sPClaim.ToEncodedString();
				if (entity.IncludesKey)
				{
					entity.MigratedKey = entity.MigratedName;
				}
				status = SPMigrateEntityCallbackResult.Success;
				ULS.SendTraceTag(8951173u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "All authenticated windows users is being migrated to all authenticated tenant users. {0}", entity.LogString());
			}
			else
			{
				status = SPMigrateEntityCallbackResult.Failure;
				ULS.SendTraceTag(8951174u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Called ConvertSupportedEntity with entity that isn't supported for online migration. {0}", entity.LogString());
			}
		}
		return status;
	}

	private SPMigrateEntityCallbackResult ConvertUserToMappedValue(SPClaimMigrationContext context, SPMigrationMappingData mappedValues, SPMigrationEntity entity)
	{
		if (context == null)
		{
			ULS.SendTraceTag(8951175u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
			throw new ArgumentNullException("context");
		}
		if (mappedValues == null)
		{
			ULS.SendTraceTag(8951176u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The mappedValues is null.");
			throw new ArgumentNullException("mappedValues");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(8951177u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		SPMigrateEntityCallbackResult status = SPMigrateEntityCallbackResult.Failure;
		if (ValidateClaimsEntity(TaggingUtilities.ReserveTag(8951178u), entity, out status))
		{
			SPClaim sPClaim = new SPClaim(SPFormsClaimProvider.FormsUserClaimType, mappedValues.MigratedName, SPFormsClaimProvider.FormsUserClaimValueType, FormsUserOriginalIssuer);
			entity.MigratedName = sPClaim.ToEncodedString();
			if (entity.IncludesKey)
			{
				SPClaim sPClaim2 = new SPClaim(SPClaimTypes.ProviderUserKey, mappedValues.MigratedKey, SPClaimValueTypes.String, FormsUserOriginalIssuer);
				string user = SPClaimEncodingManager.EncodeClaimIntoFormsSuffix(sPClaim2.ClaimType, sPClaim2.Value, sPClaim2.ValueType, sPClaim2.OriginalIssuer);
				entity.MigratedKey = SPUtility.FormatAccountName("i", user);
			}
			status = SPMigrateEntityCallbackResult.Success;
			ULS.SendTraceTag(8951179u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Successfully migrated claim user to sharepoint online user. {0} {1}", entity.LogString(), mappedValues.LogString());
		}
		return status;
	}

	private SPMigrateEntityCallbackResult ConvertTrustedNonUserToMappedValue(SPClaimMigrationContext context, SPMigrationMappingData mappedValues, SPMigrationEntity entity)
	{
		if (context == null)
		{
			ULS.SendTraceTag(8951180u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
			throw new ArgumentNullException("context");
		}
		if (mappedValues == null)
		{
			ULS.SendTraceTag(8951181u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The mappedValues is null.");
			throw new ArgumentNullException("mappedValues");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(8951182u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		SPMigrateEntityCallbackResult status = SPMigrateEntityCallbackResult.Failure;
		if (ValidateClaimsEntity(TaggingUtilities.ReserveTag(8951183u), entity, out status))
		{
			SPClaim sPClaim = new SPClaim(SPFormsClaimProvider.FormsRoleClaimType, mappedValues.MigratedName, SPFormsClaimProvider.FormsRoleClaimValueType, FormsRoleOriginalIssuer);
			entity.MigratedName = sPClaim.ToEncodedString();
			if (entity.IncludesKey)
			{
				SPClaim sPClaim2 = new SPClaim(SPFormsClaimProvider.FormsRoleClaimType, mappedValues.MigratedKey, SPFormsClaimProvider.FormsRoleClaimValueType, FormsRoleOriginalIssuer);
				entity.MigratedKey = sPClaim2.ToEncodedString();
			}
			status = SPMigrateEntityCallbackResult.Success;
			ULS.SendTraceTag(8951184u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Successfully migrated trusted claims non-use to sharepoint online role claim. {0}, {1}", entity.LogString(), mappedValues.LogString());
		}
		return status;
	}
}
