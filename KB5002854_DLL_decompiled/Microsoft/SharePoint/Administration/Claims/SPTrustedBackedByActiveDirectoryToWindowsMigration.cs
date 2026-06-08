using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Claims;

public sealed class SPTrustedBackedByActiveDirectoryToWindowsMigration : SPTrustedBackedByActiveDirectoryClaimsMigration
{
	public SPTrustedBackedByActiveDirectoryToWindowsMigration(SPTrustedClaimsMigrationConfiguration configuration)
		: base(configuration)
	{
	}

	private SPMigrateEntityCallbackResult ConvertUserEntityName(SPClaimMigrationContext context, SPMigrationEntity entity)
	{
		if (context == null)
		{
			ULS.SendTraceTag(6943944u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
			throw new ArgumentNullException("context");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(6943945u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		SPMigrateEntityCallbackResult sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
		if (entity.NameClaim == null)
		{
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
			ULS.SendTraceTag(5326083u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Cannot decode entity name claim so failing. Type: 'User', {0}", entity.LogString());
		}
		else if (SPTrustedBackedByActiveDirectoryIdentityType.WindowsAccountName == base.IdentityType)
		{
			SPClaim sPClaim = SPActiveDirectoryClaimProvider.CreateUserClaim(entity.NameClaim.Value);
			entity.MigratedName = sPClaim.ToEncodedString();
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
			ULS.SendTraceTag(5895445u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Migrating entity name claim. Type: 'User', {0}", entity.LogString());
		}
		else
		{
			SPPrincipalInfo sPPrincipalInfo = SPUtility.ResolveWindowsPrincipal((context.Site != null) ? context.Site.RootWeb : null, (context.Site != null) ? context.Site.WebApplication : ((null != context.WebApplication) ? context.WebApplication : null), entity.NameClaim.Value, SPPrincipalType.User, SPTrustedBackedByActiveDirectoryIdentityType.Email == base.IdentityType, SPTrustedBackedByActiveDirectoryIdentityType.UserPrincipalName == base.IdentityType);
			SPClaim sPClaim2 = null;
			if (sPPrincipalInfo == null)
			{
				sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
				ULS.SendTraceTag(5895446u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Couldn't find a user in AD to perform migration. Type: 'User', {0}", entity.LogString());
			}
			else if ((sPClaim2 = SPActiveDirectoryClaimProvider.CreateUserClaim(sPPrincipalInfo.LoginName)) == null)
			{
				sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
				ULS.SendTraceTag(5895447u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Couldn't build a claim for user to perform migration. Type: 'User', {0}.", entity.LogString());
			}
			else
			{
				entity.MigratedName = sPClaim2.ToEncodedString();
				sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
				ULS.SendTraceTag(5895448u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Migrating entity name claim. Type: 'User', {0}", entity.LogString());
			}
		}
		return sPMigrateEntityCallbackResult;
	}

	private SPMigrateEntityCallbackResult ConvertUserEntity(SPClaimMigrationContext context, SPMigrationEntity entity)
	{
		if (context == null)
		{
			ULS.SendTraceTag(6943946u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
			throw new ArgumentNullException("context");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(6943947u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		ULS.SendTraceTag(5326085u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Starting to migrate windows claim user to trusted claims user. Type: 'User', {0}.", entity.LogString());
		SPMigrateEntityCallbackResult sPMigrateEntityCallbackResult = ConvertUserEntityName(context, entity);
		if (!entity.IncludesKey)
		{
			ULS.SendTraceTag(5326086u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity is does not have key data. Type: 'User', {0}.", entity.LogString());
		}
		else if (entity.KeyClaim == null)
		{
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
			ULS.SendTraceTag(5326087u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Cannot decode entity key claim so failing. Type: 'User', {0}", entity.LogString());
		}
		else if (SPMigrateEntityCallbackResult.Success == sPMigrateEntityCallbackResult)
		{
			SPClaim sPClaim = SPActiveDirectoryClaimProvider.CreateUserKeyClaim(entity.KeyClaim.Value);
			string user = SPClaimEncodingManager.EncodeClaimIntoFormsSuffix(sPClaim.ClaimType, sPClaim.Value, sPClaim.ValueType, sPClaim.OriginalIssuer);
			entity.MigratedKey = SPUtility.FormatAccountName("i", user);
			ULS.SendTraceTag(5895449u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Successfully migrated trusted claim user to window claims user. Type: 'User', {0}.", entity.LogString());
		}
		return sPMigrateEntityCallbackResult;
	}

	private SPMigrateEntityCallbackResult ConvertGroupEntity(SPClaimMigrationContext context, SPMigrationEntity entity)
	{
		if (context == null)
		{
			ULS.SendTraceTag(6943948u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
			throw new ArgumentNullException("context");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(6943949u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		ULS.SendTraceTag(5326088u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Starting to migrate windows claim security group to trusted claims security group. Type: 'Group', {0}.", entity.LogString());
		SPMigrateEntityCallbackResult sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
		if (entity.IncludesKey || entity.KeyClaim == null)
		{
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
			ULS.SendTraceTag(5326089u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Cannot decode entity key claim so failing. Type: 'Group', {0}", entity.LogString());
		}
		else if (entity.NameClaim == null)
		{
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
			ULS.SendTraceTag(5326090u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Cannot decode entity name claim so failing. Type: 'Group', {0}", entity.LogString());
		}
		else if (entity.IncludesKey && !entity.NameClaim.Equals(entity.KeyClaim))
		{
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
			ULS.SendTraceTag(5326091u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Entity name and key are inconsistent so failing. Type: 'Group', {0}", entity.LogString());
		}
		else
		{
			SPClaim sPClaim = SPActiveDirectoryClaimProvider.CreateSecurityGroupClaim(entity.NameClaim.Value);
			entity.MigratedName = sPClaim.ToEncodedString();
			if (entity.IncludesKey)
			{
				entity.MigratedKey = entity.MigratedName;
			}
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
			ULS.SendTraceTag(5895450u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Successfully migrated trusted claim security group to windows claims security group. Type: 'Group', {0}.", entity.LogString());
		}
		return sPMigrateEntityCallbackResult;
	}

	protected override bool IsAlreadyMigrated(SPClaimMigrationContext context, SPMigrationEntity entity)
	{
		if (context == null)
		{
			ULS.SendTraceTag(6943950u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
			throw new ArgumentNullException("context");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(6943951u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		bool flag = false;
		return IsWindowsClaimsEntity(entity);
	}

	protected override bool IsEntitySupportedForMigration(SPClaimMigrationContext context, SPMigrationEntity entity)
	{
		if (context == null)
		{
			ULS.SendTraceTag(6943952u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
			throw new ArgumentNullException("context");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(6943953u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		bool flag = false;
		string trustedLoginProviderOriginalIssuer = base.Configuration.TrustedLoginProviderOriginalIssuer;
		return IsTrustedClaimsEntity(trustedLoginProviderOriginalIssuer, entity);
	}

	protected override bool IsMappedEntity(SPClaimMigrationContext context, SPMigrationEntity entity)
	{
		if (context == null)
		{
			ULS.SendTraceTag(6943954u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
			throw new ArgumentNullException("context");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(6943955u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		bool flag = false;
		if (!IsEntitySupportedForMigration(context, entity))
		{
			return false;
		}
		return base.IsMappedEntity(context, entity);
	}

	protected override bool IsEntityToBeIgnored(SPClaimMigrationContext context, SPMigrationEntity entity)
	{
		bool flag = base.IsEntityToBeIgnored(context, entity);
		if (!flag)
		{
			if (SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.Forms, entity.NameClaim.OriginalIssuer))
			{
				ULS.SendTraceTag(5895451u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Forms claim so ignoring it. {0}", entity.LogString());
				flag = true;
			}
			else if (SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.TrustedProvider, entity.NameClaim.OriginalIssuer) && !IsEntitySupportedForMigration(context, entity))
			{
				ULS.SendTraceTag(5895452u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Trusted claims entity but not of type we are migrating. {0}", entity.LogString());
				flag = true;
			}
		}
		return flag;
	}

	protected override SPMigrateEntityCallbackResult ConvertSupportedEntity(SPClaimMigrationContext context, SPMigrationEntity entity)
	{
		if (context == null)
		{
			ULS.SendTraceTag(6943956u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
			throw new ArgumentNullException("context");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(6943957u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		SPMigrateEntityCallbackResult sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
		string trustedLoginProviderOriginalIssuer = base.Configuration.TrustedLoginProviderOriginalIssuer;
		if (IsTrustedClaimsUser(trustedLoginProviderOriginalIssuer, entity))
		{
			return ConvertUserEntity(context, entity);
		}
		if (IsTrustedClaimsSecurityGroup(trustedLoginProviderOriginalIssuer, entity))
		{
			return ConvertGroupEntity(context, entity);
		}
		ULS.SendTraceTag(5326092u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Entity is not supported. {0}.", entity.LogString());
		return SPMigrateEntityCallbackResult.Failure;
	}

	protected override SPMigrateEntityCallbackResult ConvertAllUserClaim(SPClaimMigrationContext context, SPMigrationEntity entity)
	{
		if (context == null)
		{
			ULS.SendTraceTag(6943958u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
			throw new ArgumentNullException("context");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(6943959u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		SPMigrateEntityCallbackResult sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
		SPClaim sPClaim = SPAllUserClaimProvider.CreateIdentityProviderClaim(SPIdentityProviderTypes.Windows, null);
		SPClaim obj = SPAllUserClaimProvider.CreateIdentityProviderClaim(SPIdentityProviderTypes.Trusted, base.Configuration.TrustedLoginProviderName);
		if (entity.IncludesKey && entity.KeyClaim == null)
		{
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
			ULS.SendTraceTag(5326093u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Cannot decode entity key claim so failing. {0}", entity.LogString());
		}
		else if (entity.NameClaim == null)
		{
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
			ULS.SendTraceTag(5326094u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Cannot decode entity name claim so failing. {0}", entity.LogString());
		}
		else if (entity.IncludesKey && !entity.NameClaim.Equals(entity.KeyClaim))
		{
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
			ULS.SendTraceTag(5326095u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Entity name and key are inconsistent so failing. {0}", entity.LogString());
		}
		else if (SPAllUserClaimProvider.IsAuthenticatedUserClaim(entity.NameClaim) || entity.NameClaim.Equals(sPClaim))
		{
			entity.IsAlreadyMigrated = true;
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.AlreadyMigrated;
			ULS.SendTraceTag(5895453u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Entity is already in format that is valid. {0}", entity.LogString());
		}
		else if (entity.NameClaim.Equals(obj))
		{
			entity.MigratedName = sPClaim.ToEncodedString();
			if (entity.IncludesKey)
			{
				entity.MigratedKey = entity.MigratedName;
			}
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
			ULS.SendTraceTag(5895454u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Migrating all authenticated trusted users to all authenticated windows users. {0}", entity.LogString());
		}
		else if (SPClaimTypes.Equals(SPClaimTypes.IdentityProvider, entity.NameClaim.ClaimType) && SPClaimValueTypes.Equals(SPClaimValueTypes.String, entity.NameClaim.ValueType) && SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.SecurityTokenService, entity.NameClaim.OriginalIssuer))
		{
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.UnmigratedIgnored;
			ULS.SendTraceTag(5895455u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "All uthenitcated users not for authentication modes we are migrating so ignoring. {0}", entity.LogString());
		}
		else
		{
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
		}
		return sPMigrateEntityCallbackResult;
	}

	protected override SPMigrateEntityCallbackResult ConvertMappedEntity(SPClaimMigrationContext context, SPMigrationEntity entity)
	{
		if (context == null)
		{
			ULS.SendTraceTag(6943960u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
			throw new ArgumentNullException("context");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(6943961u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		SPMigrateEntityCallbackResult sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
		SPMigrationMappingData mappingDataForEntity = base.Configuration.GetMappingDataForEntity(entity);
		string trustedLoginProviderOriginalIssuer = base.Configuration.TrustedLoginProviderOriginalIssuer;
		if (mappingDataForEntity == null)
		{
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
			ULS.SendTraceTag(5326096u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Couldn't find mapping. {0}", entity.LogString());
		}
		else if (IsTrustedClaimsSecurityGroup(trustedLoginProviderOriginalIssuer, entity))
		{
			SPClaim sPClaim = SPActiveDirectoryClaimProvider.CreateSecurityGroupClaim(mappingDataForEntity.MigratedKey);
			string migratedName = (entity.MigratedKey = sPClaim.ToEncodedString());
			entity.MigratedName = migratedName;
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
			ULS.SendTraceTag(5326097u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Successfully migrated trusted security group to mapped value. {0} {1}", entity.LogString(), mappingDataForEntity.LogString());
		}
		else if (IsTrustedClaimsUser(trustedLoginProviderOriginalIssuer, entity))
		{
			SPClaim sPClaim2 = SPActiveDirectoryClaimProvider.CreateUserClaim(mappingDataForEntity.MigratedName);
			entity.MigratedName = sPClaim2.ToEncodedString();
			SPClaim sPClaim3 = SPActiveDirectoryClaimProvider.CreateUserKeyClaim(mappingDataForEntity.MigratedKey);
			string user = SPClaimEncodingManager.EncodeClaimIntoFormsSuffix(sPClaim3.ClaimType, sPClaim3.Value, sPClaim3.ValueType, sPClaim3.OriginalIssuer);
			entity.MigratedKey = SPUtility.FormatAccountName("i", user);
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
			ULS.SendTraceTag(5326098u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Successfully migrated trusted user to mapped value. {0} {1}", entity.LogString(), mappingDataForEntity.LogString());
		}
		else
		{
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
			ULS.SendTraceTag(5326099u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Mapped entity is of unknown type so we did not migrate it. {0}", entity.LogString());
		}
		return sPMigrateEntityCallbackResult;
	}
}
