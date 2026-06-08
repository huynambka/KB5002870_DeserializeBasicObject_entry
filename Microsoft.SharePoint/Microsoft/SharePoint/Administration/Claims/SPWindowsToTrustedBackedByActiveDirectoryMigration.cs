using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B2D RID: 6957
	public sealed class SPWindowsToTrustedBackedByActiveDirectoryMigration : SPTrustedBackedByActiveDirectoryClaimsMigration
	{
		// Token: 0x060114B0 RID: 70832 RVA: 0x006B8E0B File Offset: 0x006B700B
		public SPWindowsToTrustedBackedByActiveDirectoryMigration(SPTrustedClaimsMigrationConfiguration configuration)
			: base(configuration)
		{
		}

		// Token: 0x060114B1 RID: 70833 RVA: 0x006B8E14 File Offset: 0x006B7014
		private SPMigrateEntityCallbackResult ConvertUserEntityName(SPClaimMigrationContext context, string originalIssuer, SPMigrationEntity entity)
		{
			if (context == null)
			{
				ULS.SendTraceTag(6943895U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
				throw new ArgumentNullException("context");
			}
			if (string.IsNullOrEmpty(originalIssuer))
			{
				ULS.SendTraceTag(6943896U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The originalIssuer is null or empty.");
				throw new ArgumentNullException("originalIssuer");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(6943897U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			SPMigrateEntityCallbackResult spmigrateEntityCallbackResult;
			if (entity.NameClaim == null)
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
				ULS.SendTraceTag(5326035U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Cannot decode entity name claim so failing. Type: 'User', {0}", new object[] { entity.LogString() });
			}
			else if (SPTrustedBackedByActiveDirectoryIdentityType.WindowsAccountName == base.IdentityType)
			{
				SPClaim spclaim = new SPClaim(base.ClaimProvider.UserClaimType, entity.NameClaim.Value, SPTrustedBackedByActiveDirectoryClaimProvider.UserClaimValueType, originalIssuer);
				entity.MigratedName = spclaim.ToEncodedString();
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
				ULS.SendTraceTag(5895435U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Migrating entity name claim. Type: 'User', {0}", new object[] { entity.LogString() });
			}
			else
			{
				SPPrincipalInfo spprincipalInfo = SPUtility.ResolveWindowsPrincipal((context.Site != null) ? context.Site.RootWeb : null, (context.Site != null) ? context.Site.WebApplication : ((null != context.WebApplication) ? context.WebApplication : null), entity.NameClaim.Value, SPPrincipalType.User, false);
				SPClaim spclaim2;
				if (spprincipalInfo == null)
				{
					spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
					ULS.SendTraceTag(5326036U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Couldn't find a user in AD to perform migration. Type: 'User', {0}.", new object[] { entity.LogString() });
				}
				else if ((spclaim2 = base.ClaimProvider.CreateUserClaim(spprincipalInfo)) != null)
				{
					entity.MigratedName = spclaim2.ToEncodedString();
					spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
					ULS.SendTraceTag(5895436U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Migrating entity name claim. {0}", new object[] { entity.LogString() });
				}
				else if (SPTrustedBackedByActiveDirectoryIdentityType.UserPrincipalName == base.IdentityType)
				{
					spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
					ULS.SendTraceTag(5895437U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Couldn't build a claim for user to perform migration because user likely does not have UPN set in AD. Type: 'User', {0}.", new object[] { entity.LogString() });
				}
				else if (base.IdentityType == SPTrustedBackedByActiveDirectoryIdentityType.Email)
				{
					spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
					ULS.SendTraceTag(5895438U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Couldn't build a claim for user to perform migration because user likely does not have Email set in AD. Type: 'User', {0}.", new object[] { entity.LogString() });
				}
				else
				{
					spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
					ULS.SendTraceTag(5326037U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Couldn't build a claim for user to perform migration. Type: 'User', {0}.", new object[] { entity.LogString() });
				}
			}
			return spmigrateEntityCallbackResult;
		}

		// Token: 0x060114B2 RID: 70834 RVA: 0x006B90A8 File Offset: 0x006B72A8
		private SPMigrateEntityCallbackResult ConvertUserEntity(SPClaimMigrationContext context, string originalIssuer, SPMigrationEntity entity)
		{
			if (context == null)
			{
				ULS.SendTraceTag(6943898U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
				throw new ArgumentNullException("context");
			}
			if (string.IsNullOrEmpty(originalIssuer))
			{
				ULS.SendTraceTag(6943899U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The originalIssuer is null or empty.");
				throw new ArgumentNullException("originalIssuer");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(6943900U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			ULS.SendTraceTag(5326038U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Starting to migrate windows claim user to trusted claims user. Type: 'User', {0}.", new object[] { entity.LogString() });
			SPMigrateEntityCallbackResult spmigrateEntityCallbackResult = this.ConvertUserEntityName(context, originalIssuer, entity);
			if (!entity.IncludesKey)
			{
				ULS.SendTraceTag(5326039U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity is does not have key data. Type: 'User', {0}.", new object[] { entity.LogString() });
			}
			else if (entity.KeyClaim == null)
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
				ULS.SendTraceTag(5326040U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Cannot decode entity key claim so failing. Type: 'User', {0}", new object[] { entity.LogString() });
			}
			else if (SPMigrateEntityCallbackResult.Success == spmigrateEntityCallbackResult)
			{
				SPClaim spclaim = new SPClaim(SPTrustedBackedByActiveDirectoryClaimProvider.UserKeyClaimType, entity.KeyClaim.Value, SPTrustedBackedByActiveDirectoryClaimProvider.UserKeyClaimValueType, originalIssuer);
				string text = SPClaimEncodingManager.EncodeClaimIntoFormsSuffix(spclaim.ClaimType, spclaim.Value, spclaim.ValueType, spclaim.OriginalIssuer);
				entity.MigratedKey = SPUtility.FormatAccountName("i", text);
				ULS.SendTraceTag(5326041U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Successfully migrated windows claim user to trusted claims user. Type: 'User', {0}.", new object[] { entity.LogString() });
			}
			return spmigrateEntityCallbackResult;
		}

		// Token: 0x060114B3 RID: 70835 RVA: 0x006B9244 File Offset: 0x006B7444
		private SPMigrateEntityCallbackResult ConvertGroupEntity(SPClaimMigrationContext context, string originalIssuer, SPMigrationEntity entity)
		{
			if (context == null)
			{
				ULS.SendTraceTag(6943901U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
				throw new ArgumentNullException("context");
			}
			if (string.IsNullOrEmpty(originalIssuer))
			{
				ULS.SendTraceTag(6943902U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The originalIssuer is null or empty.");
				throw new ArgumentNullException("originalIssuer");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(6943903U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			ULS.SendTraceTag(5326042U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Starting to migrate windows claim security group to trusted claims security group. Type: 'Group', {0}.", new object[] { entity.LogString() });
			SPMigrateEntityCallbackResult spmigrateEntityCallbackResult;
			if (entity.IncludesKey && entity.KeyClaim == null)
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
				ULS.SendTraceTag(5326043U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Cannot decode entity key claim so failing. Type: 'Group', {0}", new object[] { entity.LogString() });
			}
			else if (entity.NameClaim == null)
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
				ULS.SendTraceTag(5326044U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Cannot decode entity claim so failing. Type: 'Group', {0}", new object[] { entity.LogString() });
			}
			else if (entity.IncludesKey && !string.Equals(entity.Name, entity.Key, StringComparison.OrdinalIgnoreCase))
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
				ULS.SendTraceTag(5326045U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Entity name and key are inconsistent so failing. Type: 'Group', {0}", new object[] { entity.LogString() });
			}
			else
			{
				SPClaim spclaim = new SPClaim(SPActiveDirectoryClaimProvider.SecurityGroupClaimType, entity.NameClaim.Value, SPActiveDirectoryClaimProvider.SecurityGroupClaimValueType, originalIssuer);
				entity.MigratedName = spclaim.ToEncodedString();
				if (entity.IncludesKey)
				{
					entity.MigratedKey = entity.MigratedName;
				}
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
				ULS.SendTraceTag(5326046U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Successfully migrated windows claim security group to trusted claims security group. Type: 'Group', {0}.", new object[] { entity.LogString() });
			}
			return spmigrateEntityCallbackResult;
		}

		// Token: 0x060114B4 RID: 70836 RVA: 0x006B941C File Offset: 0x006B761C
		protected override bool IsAlreadyMigrated(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			if (context == null)
			{
				ULS.SendTraceTag(6943904U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
				throw new ArgumentNullException("context");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(6943905U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			string trustedLoginProviderOriginalIssuer = base.Configuration.TrustedLoginProviderOriginalIssuer;
			return base.IsTrustedClaimsEntity(trustedLoginProviderOriginalIssuer, entity);
		}

		// Token: 0x060114B5 RID: 70837 RVA: 0x006B948C File Offset: 0x006B768C
		protected override bool IsEntitySupportedForMigration(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			if (context == null)
			{
				ULS.SendTraceTag(6943906U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
				throw new ArgumentNullException("context");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(6943907U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			return this.IsWindowsClaimsEntity(entity);
		}

		// Token: 0x060114B6 RID: 70838 RVA: 0x006B94EC File Offset: 0x006B76EC
		protected override bool IsMappedEntity(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			if (context == null)
			{
				ULS.SendTraceTag(6943936U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
				throw new ArgumentNullException("context");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(6943937U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			return this.IsEntitySupportedForMigration(context, entity) && base.IsMappedEntity(context, entity);
		}

		// Token: 0x060114B7 RID: 70839 RVA: 0x006B955C File Offset: 0x006B775C
		protected override bool IsEntityToBeIgnored(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			bool flag = base.IsEntityToBeIgnored(context, entity);
			if (!flag)
			{
				if (SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.Forms, entity.NameClaim.OriginalIssuer))
				{
					ULS.SendTraceTag(5895439U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Forms claim entity which we are not migrating so ignoring it. {0}", new object[] { entity.LogString() });
					flag = true;
				}
				else if (SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.TrustedProvider, entity.NameClaim.OriginalIssuer) && !this.IsEntitySupportedForMigration(context, entity))
				{
					ULS.SendTraceTag(5895440U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Trusted claims entity but not of type we are migrating so ignoring it. {0}", new object[] { entity.LogString() });
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x060114B8 RID: 70840 RVA: 0x006B9600 File Offset: 0x006B7800
		protected override SPMigrateEntityCallbackResult ConvertSupportedEntity(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			if (context == null)
			{
				ULS.SendTraceTag(6943938U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
				throw new ArgumentNullException("context");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(6943939U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			string trustedLoginProviderOriginalIssuer = base.Configuration.TrustedLoginProviderOriginalIssuer;
			SPMigrateEntityCallbackResult spmigrateEntityCallbackResult;
			if (this.IsWindowsClaimsUser(entity))
			{
				spmigrateEntityCallbackResult = this.ConvertUserEntity(context, trustedLoginProviderOriginalIssuer, entity);
			}
			else if (this.IsWindowsClaimsSecurityGroup(entity))
			{
				spmigrateEntityCallbackResult = this.ConvertGroupEntity(context, trustedLoginProviderOriginalIssuer, entity);
			}
			else
			{
				ULS.SendTraceTag(5326047U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Entity is not supported. {0}.", new object[] { entity.LogString() });
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
			}
			return spmigrateEntityCallbackResult;
		}

		// Token: 0x060114B9 RID: 70841 RVA: 0x006B96B8 File Offset: 0x006B78B8
		protected override SPMigrateEntityCallbackResult ConvertAllUserClaim(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			if (context == null)
			{
				ULS.SendTraceTag(6943940U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
				throw new ArgumentNullException("context");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(6943941U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			SPClaim spclaim = SPAllUserClaimProvider.CreateIdentityProviderClaim(SPIdentityProviderTypes.Windows, null);
			SPClaim spclaim2 = SPAllUserClaimProvider.CreateIdentityProviderClaim(SPIdentityProviderTypes.Trusted, base.Configuration.TrustedLoginProviderName);
			SPMigrateEntityCallbackResult spmigrateEntityCallbackResult;
			if (entity.IncludesKey && entity.KeyClaim == null)
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
				ULS.SendTraceTag(5326048U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Cannot decode entity key claim so failing. {0}", new object[] { entity.LogString() });
			}
			else if (entity.NameClaim == null)
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
				ULS.SendTraceTag(5326049U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Cannot decode entity claim so failing. {0}", new object[] { entity.LogString() });
			}
			else if (entity.IncludesKey && !entity.NameClaim.Equals(entity.KeyClaim))
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
				ULS.SendTraceTag(5326050U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Entity name and key are inconsistent so failing. {0}", new object[] { entity.LogString() });
			}
			else if (SPAllUserClaimProvider.IsAuthenticatedUserClaim(entity.NameClaim) || entity.NameClaim.Equals(spclaim2))
			{
				entity.IsAlreadyMigrated = true;
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.AlreadyMigrated;
				ULS.SendTraceTag(5895441U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Entity is already in format that is valid. {0}", new object[] { entity.LogString() });
			}
			else if (entity.NameClaim.Equals(spclaim))
			{
				entity.MigratedName = (entity.MigratedKey = spclaim2.ToEncodedString());
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
				ULS.SendTraceTag(5895442U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Migrating all authenticated windows users to all authenticated trusted users. {0}", new object[] { entity.LogString() });
			}
			else if (SPClaimTypes.Equals(SPClaimTypes.IdentityProvider, entity.NameClaim.ClaimType) && SPClaimValueTypes.Equals(SPClaimValueTypes.String, entity.NameClaim.ValueType) && SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.SecurityTokenService, entity.NameClaim.OriginalIssuer))
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.UnmigratedIgnored;
				ULS.SendTraceTag(5895443U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "All uthenitcated users not for authentication modes we are migrating so ignoring. {0}", new object[] { entity.LogString() });
			}
			else
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
				ULS.SendTraceTag(5895444U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Can't migrate all user claim. {0}", new object[] { entity.LogString() });
			}
			return spmigrateEntityCallbackResult;
		}

		// Token: 0x060114BA RID: 70842 RVA: 0x006B993C File Offset: 0x006B7B3C
		protected override SPMigrateEntityCallbackResult ConvertMappedEntity(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			if (context == null)
			{
				ULS.SendTraceTag(6943942U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
				throw new ArgumentNullException("context");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(6943943U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			string trustedLoginProviderOriginalIssuer = base.Configuration.TrustedLoginProviderOriginalIssuer;
			SPMigrationMappingData mappingDataForEntity = base.Configuration.GetMappingDataForEntity(entity);
			SPMigrateEntityCallbackResult spmigrateEntityCallbackResult;
			if (mappingDataForEntity == null)
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
				ULS.SendTraceTag(5326051U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Couldn't find mapping. {0}", new object[] { entity.LogString() });
			}
			else if (this.IsWindowsClaimsSecurityGroup(entity))
			{
				SPClaim spclaim = new SPClaim(SPActiveDirectoryClaimProvider.SecurityGroupClaimType, mappingDataForEntity.MigratedKey, SPActiveDirectoryClaimProvider.SecurityGroupClaimValueType, trustedLoginProviderOriginalIssuer);
				entity.MigratedName = (entity.MigratedKey = spclaim.ToEncodedString());
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
				ULS.SendTraceTag(5326080U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Successfully migrated windows security group to mapped value. {0} {1}", new object[]
				{
					entity.LogString(),
					mappingDataForEntity.LogString()
				});
			}
			else if (this.IsWindowsClaimsUser(entity))
			{
				SPClaim spclaim2 = new SPClaim(base.ClaimProvider.UserClaimType, mappingDataForEntity.MigratedName, SPTrustedBackedByActiveDirectoryClaimProvider.UserClaimValueType, trustedLoginProviderOriginalIssuer);
				entity.MigratedName = spclaim2.ToEncodedString();
				SPClaim spclaim3 = new SPClaim(SPTrustedBackedByActiveDirectoryClaimProvider.UserKeyClaimType, mappingDataForEntity.MigratedKey, SPTrustedBackedByActiveDirectoryClaimProvider.UserKeyClaimValueType, trustedLoginProviderOriginalIssuer);
				string text = SPClaimEncodingManager.EncodeClaimIntoFormsSuffix(spclaim3.ClaimType, spclaim3.Value, spclaim3.ValueType, spclaim3.OriginalIssuer);
				entity.MigratedKey = SPUtility.FormatAccountName("i", text);
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
				ULS.SendTraceTag(5326081U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Successfully migrated windows claim user to mapped value. {0} {1}", new object[]
				{
					entity.LogString(),
					mappingDataForEntity.LogString()
				});
			}
			else
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
				ULS.SendTraceTag(5326082U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Mapped entity is of unknown type so we did not migrate it. {0}", new object[] { entity.LogString() });
			}
			return spmigrateEntityCallbackResult;
		}
	}
}
