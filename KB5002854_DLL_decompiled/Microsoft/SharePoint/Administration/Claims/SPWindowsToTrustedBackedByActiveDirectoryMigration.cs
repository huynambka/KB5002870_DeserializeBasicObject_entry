using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Claims;

public sealed class SPWindowsToTrustedBackedByActiveDirectoryMigration : SPTrustedBackedByActiveDirectoryClaimsMigration
{
	public SPWindowsToTrustedBackedByActiveDirectoryMigration(SPTrustedClaimsMigrationConfiguration configuration)
		: base(configuration)
	{
	}

	private SPMigrateEntityCallbackResult ConvertUserEntityName(SPClaimMigrationContext context, string originalIssuer, SPMigrationEntity entity)
	{
		if (context == null)
		{
			ULS.SendTraceTag(6943895u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
			throw new ArgumentNullException("context");
		}
		if (string.IsNullOrEmpty(originalIssuer))
		{
			ULS.SendTraceTag(6943896u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The originalIssuer is null or empty.");
			throw new ArgumentNullException("originalIssuer");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(6943897u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		SPMigrateEntityCallbackResult sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
		if (entity.NameClaim == null)
		{
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
			ULS.SendTraceTag(5326035u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Cannot decode entity name claim so failing. Type: 'User', {0}", entity.LogString());
		}
		else if (SPTrustedBackedByActiveDirectoryIdentityType.WindowsAccountName == base.IdentityType)
		{
			SPClaim sPClaim = new SPClaim(base.ClaimProvider.UserClaimType, entity.NameClaim.Value, SPTrustedBackedByActiveDirectoryClaimProvider.UserClaimValueType, originalIssuer);
			entity.MigratedName = sPClaim.ToEncodedString();
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
			ULS.SendTraceTag(5895435u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Migrating entity name claim. Type: 'User', {0}", entity.LogString());
		}
		else
		{
			SPPrincipalInfo sPPrincipalInfo = SPUtility.ResolveWindowsPrincipal((context.Site != null) ? context.Site.RootWeb : null, (context.Site != null) ? context.Site.WebApplication : ((null != context.WebApplication) ? context.WebApplication : null), entity.NameClaim.Value, SPPrincipalType.User, inputIsEmailOnly: false);
			SPClaim sPClaim2 = null;
			if (sPPrincipalInfo == null)
			{
				sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
				ULS.SendTraceTag(5326036u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Couldn't find a user in AD to perform migration. Type: 'User', {0}.", entity.LogString());
			}
			else if ((sPClaim2 = base.ClaimProvider.CreateUserClaim(sPPrincipalInfo)) != null)
			{
				entity.MigratedName = sPClaim2.ToEncodedString();
				sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
				ULS.SendTraceTag(5895436u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Migrating entity name claim. {0}", entity.LogString());
			}
			else if (SPTrustedBackedByActiveDirectoryIdentityType.UserPrincipalName == base.IdentityType)
			{
				sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
				ULS.SendTraceTag(5895437u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Couldn't build a claim for user to perform migration because user likely does not have UPN set in AD. Type: 'User', {0}.", entity.LogString());
			}
			else if (base.IdentityType == SPTrustedBackedByActiveDirectoryIdentityType.Email)
			{
				sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
				ULS.SendTraceTag(5895438u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Couldn't build a claim for user to perform migration because user likely does not have Email set in AD. Type: 'User', {0}.", entity.LogString());
			}
			else
			{
				sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
				ULS.SendTraceTag(5326037u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Couldn't build a claim for user to perform migration. Type: 'User', {0}.", entity.LogString());
			}
		}
		return sPMigrateEntityCallbackResult;
	}

	private SPMigrateEntityCallbackResult ConvertUserEntity(SPClaimMigrationContext context, string originalIssuer, SPMigrationEntity entity)
	{
		if (context == null)
		{
			ULS.SendTraceTag(6943898u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
			throw new ArgumentNullException("context");
		}
		if (string.IsNullOrEmpty(originalIssuer))
		{
			ULS.SendTraceTag(6943899u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The originalIssuer is null or empty.");
			throw new ArgumentNullException("originalIssuer");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(6943900u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		ULS.SendTraceTag(5326038u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Starting to migrate windows claim user to trusted claims user. Type: 'User', {0}.", entity.LogString());
		SPMigrateEntityCallbackResult sPMigrateEntityCallbackResult = ConvertUserEntityName(context, originalIssuer, entity);
		if (!entity.IncludesKey)
		{
			ULS.SendTraceTag(5326039u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity is does not have key data. Type: 'User', {0}.", entity.LogString());
		}
		else if (entity.KeyClaim == null)
		{
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
			ULS.SendTraceTag(5326040u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Cannot decode entity key claim so failing. Type: 'User', {0}", entity.LogString());
		}
		else if (SPMigrateEntityCallbackResult.Success == sPMigrateEntityCallbackResult)
		{
			SPClaim sPClaim = new SPClaim(SPTrustedBackedByActiveDirectoryClaimProvider.UserKeyClaimType, entity.KeyClaim.Value, SPTrustedBackedByActiveDirectoryClaimProvider.UserKeyClaimValueType, originalIssuer);
			string user = SPClaimEncodingManager.EncodeClaimIntoFormsSuffix(sPClaim.ClaimType, sPClaim.Value, sPClaim.ValueType, sPClaim.OriginalIssuer);
			entity.MigratedKey = SPUtility.FormatAccountName("i", user);
			ULS.SendTraceTag(5326041u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Successfully migrated windows claim user to trusted claims user. Type: 'User', {0}.", entity.LogString());
		}
		return sPMigrateEntityCallbackResult;
	}

	private SPMigrateEntityCallbackResult ConvertGroupEntity(SPClaimMigrationContext context, string originalIssuer, SPMigrationEntity entity)
	{
		if (context == null)
		{
			ULS.SendTraceTag(6943901u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
			throw new ArgumentNullException("context");
		}
		if (string.IsNullOrEmpty(originalIssuer))
		{
			ULS.SendTraceTag(6943902u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The originalIssuer is null or empty.");
			throw new ArgumentNullException("originalIssuer");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(6943903u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		ULS.SendTraceTag(5326042u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Starting to migrate windows claim security group to trusted claims security group. Type: 'Group', {0}.", entity.LogString());
		SPMigrateEntityCallbackResult sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
		if (entity.IncludesKey && entity.KeyClaim == null)
		{
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
			ULS.SendTraceTag(5326043u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Cannot decode entity key claim so failing. Type: 'Group', {0}", entity.LogString());
		}
		else if (entity.NameClaim == null)
		{
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
			ULS.SendTraceTag(5326044u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Cannot decode entity claim so failing. Type: 'Group', {0}", entity.LogString());
		}
		else if (entity.IncludesKey && !string.Equals(entity.Name, entity.Key, StringComparison.OrdinalIgnoreCase))
		{
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
			ULS.SendTraceTag(5326045u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Entity name and key are inconsistent so failing. Type: 'Group', {0}", entity.LogString());
		}
		else
		{
			SPClaim sPClaim = new SPClaim(SPActiveDirectoryClaimProvider.SecurityGroupClaimType, entity.NameClaim.Value, SPActiveDirectoryClaimProvider.SecurityGroupClaimValueType, originalIssuer);
			entity.MigratedName = sPClaim.ToEncodedString();
			if (entity.IncludesKey)
			{
				entity.MigratedKey = entity.MigratedName;
			}
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
			ULS.SendTraceTag(5326046u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Successfully migrated windows claim security group to trusted claims security group. Type: 'Group', {0}.", entity.LogString());
		}
		return sPMigrateEntityCallbackResult;
	}

	protected override bool IsAlreadyMigrated(SPClaimMigrationContext context, SPMigrationEntity entity)
	{
		if (context == null)
		{
			ULS.SendTraceTag(6943904u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
			throw new ArgumentNullException("context");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(6943905u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		bool flag = false;
		string trustedLoginProviderOriginalIssuer = base.Configuration.TrustedLoginProviderOriginalIssuer;
		return IsTrustedClaimsEntity(trustedLoginProviderOriginalIssuer, entity);
	}

	protected override bool IsEntitySupportedForMigration(SPClaimMigrationContext context, SPMigrationEntity entity)
	{
		if (context == null)
		{
			ULS.SendTraceTag(6943906u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
			throw new ArgumentNullException("context");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(6943907u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		bool flag = false;
		return IsWindowsClaimsEntity(entity);
	}

	protected override bool IsMappedEntity(SPClaimMigrationContext context, SPMigrationEntity entity)
	{
		if (context == null)
		{
			ULS.SendTraceTag(6943936u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
			throw new ArgumentNullException("context");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(6943937u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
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
				ULS.SendTraceTag(5895439u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Forms claim entity which we are not migrating so ignoring it. {0}", entity.LogString());
				flag = true;
			}
			else if (SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.TrustedProvider, entity.NameClaim.OriginalIssuer) && !IsEntitySupportedForMigration(context, entity))
			{
				ULS.SendTraceTag(5895440u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Trusted claims entity but not of type we are migrating so ignoring it. {0}", entity.LogString());
				flag = true;
			}
		}
		return flag;
	}

	protected override SPMigrateEntityCallbackResult ConvertSupportedEntity(SPClaimMigrationContext context, SPMigrationEntity entity)
	{
		if (context == null)
		{
			ULS.SendTraceTag(6943938u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
			throw new ArgumentNullException("context");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(6943939u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		SPMigrateEntityCallbackResult sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
		string trustedLoginProviderOriginalIssuer = base.Configuration.TrustedLoginProviderOriginalIssuer;
		if (IsWindowsClaimsUser(entity))
		{
			return ConvertUserEntity(context, trustedLoginProviderOriginalIssuer, entity);
		}
		if (IsWindowsClaimsSecurityGroup(entity))
		{
			return ConvertGroupEntity(context, trustedLoginProviderOriginalIssuer, entity);
		}
		ULS.SendTraceTag(5326047u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Entity is not supported. {0}.", entity.LogString());
		return SPMigrateEntityCallbackResult.Failure;
	}

	protected override SPMigrateEntityCallbackResult ConvertAllUserClaim(SPClaimMigrationContext context, SPMigrationEntity entity)
	{
		if (context == null)
		{
			ULS.SendTraceTag(6943940u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
			throw new ArgumentNullException("context");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(6943941u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		SPMigrateEntityCallbackResult sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
		SPClaim obj = SPAllUserClaimProvider.CreateIdentityProviderClaim(SPIdentityProviderTypes.Windows, null);
		SPClaim sPClaim = SPAllUserClaimProvider.CreateIdentityProviderClaim(SPIdentityProviderTypes.Trusted, base.Configuration.TrustedLoginProviderName);
		if (entity.IncludesKey && entity.KeyClaim == null)
		{
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
			ULS.SendTraceTag(5326048u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Cannot decode entity key claim so failing. {0}", entity.LogString());
		}
		else if (entity.NameClaim == null)
		{
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
			ULS.SendTraceTag(5326049u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Cannot decode entity claim so failing. {0}", entity.LogString());
		}
		else if (entity.IncludesKey && !entity.NameClaim.Equals(entity.KeyClaim))
		{
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
			ULS.SendTraceTag(5326050u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Entity name and key are inconsistent so failing. {0}", entity.LogString());
		}
		else if (SPAllUserClaimProvider.IsAuthenticatedUserClaim(entity.NameClaim) || entity.NameClaim.Equals(sPClaim))
		{
			entity.IsAlreadyMigrated = true;
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.AlreadyMigrated;
			ULS.SendTraceTag(5895441u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Entity is already in format that is valid. {0}", entity.LogString());
		}
		else if (entity.NameClaim.Equals(obj))
		{
			string migratedName = (entity.MigratedKey = sPClaim.ToEncodedString());
			entity.MigratedName = migratedName;
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
			ULS.SendTraceTag(5895442u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Migrating all authenticated windows users to all authenticated trusted users. {0}", entity.LogString());
		}
		else if (SPClaimTypes.Equals(SPClaimTypes.IdentityProvider, entity.NameClaim.ClaimType) && SPClaimValueTypes.Equals(SPClaimValueTypes.String, entity.NameClaim.ValueType) && SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.SecurityTokenService, entity.NameClaim.OriginalIssuer))
		{
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.UnmigratedIgnored;
			ULS.SendTraceTag(5895443u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "All uthenitcated users not for authentication modes we are migrating so ignoring. {0}", entity.LogString());
		}
		else
		{
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
			ULS.SendTraceTag(5895444u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Can't migrate all user claim. {0}", entity.LogString());
		}
		return sPMigrateEntityCallbackResult;
	}

	protected override SPMigrateEntityCallbackResult ConvertMappedEntity(SPClaimMigrationContext context, SPMigrationEntity entity)
	{
		if (context == null)
		{
			ULS.SendTraceTag(6943942u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
			throw new ArgumentNullException("context");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(6943943u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		SPMigrateEntityCallbackResult sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
		string trustedLoginProviderOriginalIssuer = base.Configuration.TrustedLoginProviderOriginalIssuer;
		SPMigrationMappingData mappingDataForEntity = base.Configuration.GetMappingDataForEntity(entity);
		if (mappingDataForEntity == null)
		{
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
			ULS.SendTraceTag(5326051u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Couldn't find mapping. {0}", entity.LogString());
		}
		else if (IsWindowsClaimsSecurityGroup(entity))
		{
			SPClaim sPClaim = new SPClaim(SPActiveDirectoryClaimProvider.SecurityGroupClaimType, mappingDataForEntity.MigratedKey, SPActiveDirectoryClaimProvider.SecurityGroupClaimValueType, trustedLoginProviderOriginalIssuer);
			string migratedName = (entity.MigratedKey = sPClaim.ToEncodedString());
			entity.MigratedName = migratedName;
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
			ULS.SendTraceTag(5326080u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Successfully migrated windows security group to mapped value. {0} {1}", entity.LogString(), mappingDataForEntity.LogString());
		}
		else if (IsWindowsClaimsUser(entity))
		{
			SPClaim sPClaim2 = new SPClaim(base.ClaimProvider.UserClaimType, mappingDataForEntity.MigratedName, SPTrustedBackedByActiveDirectoryClaimProvider.UserClaimValueType, trustedLoginProviderOriginalIssuer);
			entity.MigratedName = sPClaim2.ToEncodedString();
			SPClaim sPClaim3 = new SPClaim(SPTrustedBackedByActiveDirectoryClaimProvider.UserKeyClaimType, mappingDataForEntity.MigratedKey, SPTrustedBackedByActiveDirectoryClaimProvider.UserKeyClaimValueType, trustedLoginProviderOriginalIssuer);
			string user = SPClaimEncodingManager.EncodeClaimIntoFormsSuffix(sPClaim3.ClaimType, sPClaim3.Value, sPClaim3.ValueType, sPClaim3.OriginalIssuer);
			entity.MigratedKey = SPUtility.FormatAccountName("i", user);
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
			ULS.SendTraceTag(5326081u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Successfully migrated windows claim user to mapped value. {0} {1}", entity.LogString(), mappingDataForEntity.LogString());
		}
		else
		{
			sPMigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
			ULS.SendTraceTag(5326082u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Mapped entity is of unknown type so we did not migrate it. {0}", entity.LogString());
		}
		return sPMigrateEntityCallbackResult;
	}
}
