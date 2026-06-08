using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B2E RID: 6958
	public sealed class SPTrustedBackedByActiveDirectoryToWindowsMigration : SPTrustedBackedByActiveDirectoryClaimsMigration
	{
		// Token: 0x060114BB RID: 70843 RVA: 0x006B9B3B File Offset: 0x006B7D3B
		public SPTrustedBackedByActiveDirectoryToWindowsMigration(SPTrustedClaimsMigrationConfiguration configuration)
			: base(configuration)
		{
		}

		// Token: 0x060114BC RID: 70844 RVA: 0x006B9B44 File Offset: 0x006B7D44
		private SPMigrateEntityCallbackResult ConvertUserEntityName(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			if (context == null)
			{
				ULS.SendTraceTag(6943944U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
				throw new ArgumentNullException("context");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(6943945U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			SPMigrateEntityCallbackResult spmigrateEntityCallbackResult;
			if (entity.NameClaim == null)
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
				ULS.SendTraceTag(5326083U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Cannot decode entity name claim so failing. Type: 'User', {0}", new object[] { entity.LogString() });
			}
			else if (SPTrustedBackedByActiveDirectoryIdentityType.WindowsAccountName == base.IdentityType)
			{
				SPClaim spclaim = SPActiveDirectoryClaimProvider.CreateUserClaim(entity.NameClaim.Value);
				entity.MigratedName = spclaim.ToEncodedString();
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
				ULS.SendTraceTag(5895445U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Migrating entity name claim. Type: 'User', {0}", new object[] { entity.LogString() });
			}
			else
			{
				SPPrincipalInfo spprincipalInfo = SPUtility.ResolveWindowsPrincipal((context.Site != null) ? context.Site.RootWeb : null, (context.Site != null) ? context.Site.WebApplication : ((null != context.WebApplication) ? context.WebApplication : null), entity.NameClaim.Value, SPPrincipalType.User, SPTrustedBackedByActiveDirectoryIdentityType.Email == base.IdentityType, SPTrustedBackedByActiveDirectoryIdentityType.UserPrincipalName == base.IdentityType);
				SPClaim spclaim2;
				if (spprincipalInfo == null)
				{
					spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
					ULS.SendTraceTag(5895446U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Couldn't find a user in AD to perform migration. Type: 'User', {0}", new object[] { entity.LogString() });
				}
				else if ((spclaim2 = SPActiveDirectoryClaimProvider.CreateUserClaim(spprincipalInfo.LoginName)) == null)
				{
					spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
					ULS.SendTraceTag(5895447U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Couldn't build a claim for user to perform migration. Type: 'User', {0}.", new object[] { entity.LogString() });
				}
				else
				{
					entity.MigratedName = spclaim2.ToEncodedString();
					spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
					ULS.SendTraceTag(5895448U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Migrating entity name claim. Type: 'User', {0}", new object[] { entity.LogString() });
				}
			}
			return spmigrateEntityCallbackResult;
		}

		// Token: 0x060114BD RID: 70845 RVA: 0x006B9D3C File Offset: 0x006B7F3C
		private SPMigrateEntityCallbackResult ConvertUserEntity(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			if (context == null)
			{
				ULS.SendTraceTag(6943946U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
				throw new ArgumentNullException("context");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(6943947U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			ULS.SendTraceTag(5326085U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Starting to migrate windows claim user to trusted claims user. Type: 'User', {0}.", new object[] { entity.LogString() });
			SPMigrateEntityCallbackResult spmigrateEntityCallbackResult = this.ConvertUserEntityName(context, entity);
			if (!entity.IncludesKey)
			{
				ULS.SendTraceTag(5326086U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity is does not have key data. Type: 'User', {0}.", new object[] { entity.LogString() });
			}
			else if (entity.KeyClaim == null)
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
				ULS.SendTraceTag(5326087U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Cannot decode entity key claim so failing. Type: 'User', {0}", new object[] { entity.LogString() });
			}
			else if (SPMigrateEntityCallbackResult.Success == spmigrateEntityCallbackResult)
			{
				SPClaim spclaim = SPActiveDirectoryClaimProvider.CreateUserKeyClaim(entity.KeyClaim.Value);
				string text = SPClaimEncodingManager.EncodeClaimIntoFormsSuffix(spclaim.ClaimType, spclaim.Value, spclaim.ValueType, spclaim.OriginalIssuer);
				entity.MigratedKey = SPUtility.FormatAccountName("i", text);
				ULS.SendTraceTag(5895449U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Successfully migrated trusted claim user to window claims user. Type: 'User', {0}.", new object[] { entity.LogString() });
			}
			return spmigrateEntityCallbackResult;
		}

		// Token: 0x060114BE RID: 70846 RVA: 0x006B9EA4 File Offset: 0x006B80A4
		private SPMigrateEntityCallbackResult ConvertGroupEntity(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			if (context == null)
			{
				ULS.SendTraceTag(6943948U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
				throw new ArgumentNullException("context");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(6943949U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			ULS.SendTraceTag(5326088U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Starting to migrate windows claim security group to trusted claims security group. Type: 'Group', {0}.", new object[] { entity.LogString() });
			SPMigrateEntityCallbackResult spmigrateEntityCallbackResult;
			if (entity.IncludesKey || entity.KeyClaim == null)
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
				ULS.SendTraceTag(5326089U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Cannot decode entity key claim so failing. Type: 'Group', {0}", new object[] { entity.LogString() });
			}
			else if (entity.NameClaim == null)
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
				ULS.SendTraceTag(5326090U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Cannot decode entity name claim so failing. Type: 'Group', {0}", new object[] { entity.LogString() });
			}
			else if (entity.IncludesKey && !entity.NameClaim.Equals(entity.KeyClaim))
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
				ULS.SendTraceTag(5326091U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Entity name and key are inconsistent so failing. Type: 'Group', {0}", new object[] { entity.LogString() });
			}
			else
			{
				SPClaim spclaim = SPActiveDirectoryClaimProvider.CreateSecurityGroupClaim(entity.NameClaim.Value);
				entity.MigratedName = spclaim.ToEncodedString();
				if (entity.IncludesKey)
				{
					entity.MigratedKey = entity.MigratedName;
				}
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
				ULS.SendTraceTag(5895450U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Successfully migrated trusted claim security group to windows claims security group. Type: 'Group', {0}.", new object[] { entity.LogString() });
			}
			return spmigrateEntityCallbackResult;
		}

		// Token: 0x060114BF RID: 70847 RVA: 0x006BA048 File Offset: 0x006B8248
		protected override bool IsAlreadyMigrated(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			if (context == null)
			{
				ULS.SendTraceTag(6943950U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
				throw new ArgumentNullException("context");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(6943951U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			return this.IsWindowsClaimsEntity(entity);
		}

		// Token: 0x060114C0 RID: 70848 RVA: 0x006BA0A8 File Offset: 0x006B82A8
		protected override bool IsEntitySupportedForMigration(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			if (context == null)
			{
				ULS.SendTraceTag(6943952U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
				throw new ArgumentNullException("context");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(6943953U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			string trustedLoginProviderOriginalIssuer = base.Configuration.TrustedLoginProviderOriginalIssuer;
			return base.IsTrustedClaimsEntity(trustedLoginProviderOriginalIssuer, entity);
		}

		// Token: 0x060114C1 RID: 70849 RVA: 0x006BA118 File Offset: 0x006B8318
		protected override bool IsMappedEntity(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			if (context == null)
			{
				ULS.SendTraceTag(6943954U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
				throw new ArgumentNullException("context");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(6943955U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			return this.IsEntitySupportedForMigration(context, entity) && base.IsMappedEntity(context, entity);
		}

		// Token: 0x060114C2 RID: 70850 RVA: 0x006BA188 File Offset: 0x006B8388
		protected override bool IsEntityToBeIgnored(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			bool flag = base.IsEntityToBeIgnored(context, entity);
			if (!flag)
			{
				if (SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.Forms, entity.NameClaim.OriginalIssuer))
				{
					ULS.SendTraceTag(5895451U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Forms claim so ignoring it. {0}", new object[] { entity.LogString() });
					flag = true;
				}
				else if (SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.TrustedProvider, entity.NameClaim.OriginalIssuer) && !this.IsEntitySupportedForMigration(context, entity))
				{
					ULS.SendTraceTag(5895452U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Trusted claims entity but not of type we are migrating. {0}", new object[] { entity.LogString() });
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x060114C3 RID: 70851 RVA: 0x006BA22C File Offset: 0x006B842C
		protected override SPMigrateEntityCallbackResult ConvertSupportedEntity(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			if (context == null)
			{
				ULS.SendTraceTag(6943956U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
				throw new ArgumentNullException("context");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(6943957U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			string trustedLoginProviderOriginalIssuer = base.Configuration.TrustedLoginProviderOriginalIssuer;
			SPMigrateEntityCallbackResult spmigrateEntityCallbackResult;
			if (base.IsTrustedClaimsUser(trustedLoginProviderOriginalIssuer, entity))
			{
				spmigrateEntityCallbackResult = this.ConvertUserEntity(context, entity);
			}
			else if (base.IsTrustedClaimsSecurityGroup(trustedLoginProviderOriginalIssuer, entity))
			{
				spmigrateEntityCallbackResult = this.ConvertGroupEntity(context, entity);
			}
			else
			{
				ULS.SendTraceTag(5326092U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Entity is not supported. {0}.", new object[] { entity.LogString() });
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
			}
			return spmigrateEntityCallbackResult;
		}

		// Token: 0x060114C4 RID: 70852 RVA: 0x006BA2E4 File Offset: 0x006B84E4
		protected override SPMigrateEntityCallbackResult ConvertAllUserClaim(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			if (context == null)
			{
				ULS.SendTraceTag(6943958U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
				throw new ArgumentNullException("context");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(6943959U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			SPClaim spclaim = SPAllUserClaimProvider.CreateIdentityProviderClaim(SPIdentityProviderTypes.Windows, null);
			SPClaim spclaim2 = SPAllUserClaimProvider.CreateIdentityProviderClaim(SPIdentityProviderTypes.Trusted, base.Configuration.TrustedLoginProviderName);
			SPMigrateEntityCallbackResult spmigrateEntityCallbackResult;
			if (entity.IncludesKey && entity.KeyClaim == null)
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
				ULS.SendTraceTag(5326093U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Cannot decode entity key claim so failing. {0}", new object[] { entity.LogString() });
			}
			else if (entity.NameClaim == null)
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
				ULS.SendTraceTag(5326094U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Cannot decode entity name claim so failing. {0}", new object[] { entity.LogString() });
			}
			else if (entity.IncludesKey && !entity.NameClaim.Equals(entity.KeyClaim))
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.FailureCorruptEntityData;
				ULS.SendTraceTag(5326095U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Entity name and key are inconsistent so failing. {0}", new object[] { entity.LogString() });
			}
			else if (SPAllUserClaimProvider.IsAuthenticatedUserClaim(entity.NameClaim) || entity.NameClaim.Equals(spclaim))
			{
				entity.IsAlreadyMigrated = true;
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.AlreadyMigrated;
				ULS.SendTraceTag(5895453U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Entity is already in format that is valid. {0}", new object[] { entity.LogString() });
			}
			else if (entity.NameClaim.Equals(spclaim2))
			{
				entity.MigratedName = spclaim.ToEncodedString();
				if (entity.IncludesKey)
				{
					entity.MigratedKey = entity.MigratedName;
				}
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
				ULS.SendTraceTag(5895454U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Migrating all authenticated trusted users to all authenticated windows users. {0}", new object[] { entity.LogString() });
			}
			else if (SPClaimTypes.Equals(SPClaimTypes.IdentityProvider, entity.NameClaim.ClaimType) && SPClaimValueTypes.Equals(SPClaimValueTypes.String, entity.NameClaim.ValueType) && SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.SecurityTokenService, entity.NameClaim.OriginalIssuer))
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.UnmigratedIgnored;
				ULS.SendTraceTag(5895455U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "All uthenitcated users not for authentication modes we are migrating so ignoring. {0}", new object[] { entity.LogString() });
			}
			else
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
			}
			return spmigrateEntityCallbackResult;
		}

		// Token: 0x060114C5 RID: 70853 RVA: 0x006BA544 File Offset: 0x006B8744
		protected override SPMigrateEntityCallbackResult ConvertMappedEntity(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			if (context == null)
			{
				ULS.SendTraceTag(6943960U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
				throw new ArgumentNullException("context");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(6943961U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			SPMigrationMappingData mappingDataForEntity = base.Configuration.GetMappingDataForEntity(entity);
			string trustedLoginProviderOriginalIssuer = base.Configuration.TrustedLoginProviderOriginalIssuer;
			SPMigrateEntityCallbackResult spmigrateEntityCallbackResult;
			if (mappingDataForEntity == null)
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
				ULS.SendTraceTag(5326096U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Couldn't find mapping. {0}", new object[] { entity.LogString() });
			}
			else if (base.IsTrustedClaimsSecurityGroup(trustedLoginProviderOriginalIssuer, entity))
			{
				SPClaim spclaim = SPActiveDirectoryClaimProvider.CreateSecurityGroupClaim(mappingDataForEntity.MigratedKey);
				entity.MigratedName = (entity.MigratedKey = spclaim.ToEncodedString());
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
				ULS.SendTraceTag(5326097U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Successfully migrated trusted security group to mapped value. {0} {1}", new object[]
				{
					entity.LogString(),
					mappingDataForEntity.LogString()
				});
			}
			else if (base.IsTrustedClaimsUser(trustedLoginProviderOriginalIssuer, entity))
			{
				SPClaim spclaim2 = SPActiveDirectoryClaimProvider.CreateUserClaim(mappingDataForEntity.MigratedName);
				entity.MigratedName = spclaim2.ToEncodedString();
				SPClaim spclaim3 = SPActiveDirectoryClaimProvider.CreateUserKeyClaim(mappingDataForEntity.MigratedKey);
				string text = SPClaimEncodingManager.EncodeClaimIntoFormsSuffix(spclaim3.ClaimType, spclaim3.Value, spclaim3.ValueType, spclaim3.OriginalIssuer);
				entity.MigratedKey = SPUtility.FormatAccountName("i", text);
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Success;
				ULS.SendTraceTag(5326098U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Successfully migrated trusted user to mapped value. {0} {1}", new object[]
				{
					entity.LogString(),
					mappingDataForEntity.LogString()
				});
			}
			else
			{
				spmigrateEntityCallbackResult = SPMigrateEntityCallbackResult.Failure;
				ULS.SendTraceTag(5326099U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Mapped entity is of unknown type so we did not migrate it. {0}", new object[] { entity.LogString() });
			}
			return spmigrateEntityCallbackResult;
		}
	}
}
