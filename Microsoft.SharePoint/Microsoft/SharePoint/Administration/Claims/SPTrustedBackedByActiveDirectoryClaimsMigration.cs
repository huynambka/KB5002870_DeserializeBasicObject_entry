using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B2C RID: 6956
	public abstract class SPTrustedBackedByActiveDirectoryClaimsMigration : SPClaimsMigration
	{
		// Token: 0x060114A8 RID: 70824 RVA: 0x006B87E0 File Offset: 0x006B69E0
		protected internal SPTrustedBackedByActiveDirectoryClaimsMigration(SPTrustedClaimsMigrationConfiguration configuration)
			: base(configuration)
		{
			if ((this.m_ClaimProvider = configuration.TrustedLoginProvider.ClaimProvider as SPTrustedBackedByActiveDirectoryClaimProvider) == null)
			{
				ULS.SendTraceTag(5326025U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Trusted login provider has claim provider that isn't SPTrustedBackedByActiveDirectoryClaimProvider. TrustedLoginProvider: '{0}'.", new object[] { configuration.TrustedLoginProvider.Name });
				throw new ArgumentException(null, "configuration");
			}
		}

		// Token: 0x1700547B RID: 21627
		// (get) Token: 0x060114A9 RID: 70825 RVA: 0x006B8847 File Offset: 0x006B6A47
		protected new SPTrustedClaimsMigrationConfiguration Configuration
		{
			get
			{
				return base.Configuration as SPTrustedClaimsMigrationConfiguration;
			}
		}

		// Token: 0x1700547C RID: 21628
		// (get) Token: 0x060114AA RID: 70826 RVA: 0x006B8854 File Offset: 0x006B6A54
		protected SPTrustedBackedByActiveDirectoryClaimProvider ClaimProvider
		{
			get
			{
				return this.m_ClaimProvider;
			}
		}

		// Token: 0x1700547D RID: 21629
		// (get) Token: 0x060114AB RID: 70827 RVA: 0x006B885C File Offset: 0x006B6A5C
		protected SPTrustedBackedByActiveDirectoryIdentityType IdentityType
		{
			get
			{
				return this.m_ClaimProvider.IdentityType;
			}
		}

		// Token: 0x060114AC RID: 70828 RVA: 0x006B886C File Offset: 0x006B6A6C
		public override bool IntializaForWebApplication(SPWebApplication webApplication)
		{
			bool flag = false;
			if (!base.IntializaForWebApplication(webApplication))
			{
				ULS.SendTraceTag(5326026U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Migrator initialization failed. WebApplication: '{0}'.", new object[] { webApplication.Id });
			}
			else if (!this.Configuration.IntializaForWebApplication(webApplication))
			{
				ULS.SendTraceTag(5326027U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Migrator configuration failed. WebApplication: '{0}'.", new object[] { webApplication.Id });
			}
			else if (!SPTrustedBackedByActiveDirectoryClaimProvider.IsValidLoginProvider(this.Configuration.TrustedLoginProvider))
			{
				ULS.SendTraceTag(5326028U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Trusted login provider is not a valid configuration for migrator. WebApplication: '{0}', TrustedLoginProvider: '{1}'.", new object[]
				{
					webApplication.Id,
					this.Configuration.TrustedLoginProvider.Name
				});
			}
			else
			{
				ULS.SendTraceTag(5326029U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "Successfully intialized for migration of web applicaiton. WebApplication: '{0}', TrustedLoginProvider: '{1}'.", new object[]
				{
					webApplication.Id,
					this.Configuration.TrustedLoginProvider.Name
				});
				base.WebApplication = webApplication;
				flag = true;
			}
			return flag;
		}

		// Token: 0x060114AD RID: 70829 RVA: 0x006B8994 File Offset: 0x006B6B94
		protected bool IsTrustedClaimsUser(string originalIssuer, SPMigrationEntity entity)
		{
			if (string.IsNullOrEmpty(originalIssuer))
			{
				ULS.SendTraceTag(6943889U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The originalIssuer is null or empty.");
				throw new ArgumentNullException("originalIssuer");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(6943890U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			bool flag = entity.NameClaim != null && SPClaimTypes.Equals(this.ClaimProvider.UserClaimType, entity.NameClaim.ClaimType) && SPClaimTypes.Equals(SPTrustedBackedByActiveDirectoryClaimProvider.UserClaimValueType, entity.NameClaim.ValueType) && SPOriginalIssuers.Equals(originalIssuer, entity.NameClaim.OriginalIssuer);
			if (!flag)
			{
				ULS.SendTraceTag(5895430U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity is not trusted user. '{0}'.", new object[] { entity.LogString() });
			}
			else if (!entity.IncludesKey)
			{
				ULS.SendTraceTag(5326030U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity does not have key so test name only for trusted user status. Value: '{0}', '{1}'.", new object[]
				{
					flag,
					entity.LogString()
				});
			}
			else if (entity.KeyClaim == null)
			{
				ULS.SendTraceTag(5326031U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Trusted user name is claim but key is not. '{0}'.", new object[] { entity.LogString() });
				flag = false;
			}
			else
			{
				flag = SPClaimTypes.Equals(SPTrustedBackedByActiveDirectoryClaimProvider.UserKeyClaimType, entity.KeyClaim.ClaimType) && SPClaimTypes.Equals(SPTrustedBackedByActiveDirectoryClaimProvider.UserKeyClaimValueType, entity.KeyClaim.ValueType) && SPOriginalIssuers.Equals(originalIssuer, entity.KeyClaim.OriginalIssuer);
				ULS.SendTraceTag(5895431U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity has both user name and user key so tested both for trusted user status. Value: '{0}', '{1}'.", new object[]
				{
					flag,
					entity.LogString()
				});
			}
			return flag;
		}

		// Token: 0x060114AE RID: 70830 RVA: 0x006B8B60 File Offset: 0x006B6D60
		protected bool IsTrustedClaimsSecurityGroup(string originalIssuer, SPMigrationEntity entity)
		{
			if (string.IsNullOrEmpty(originalIssuer))
			{
				ULS.SendTraceTag(6943891U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The originalIssuer is null or empty.");
				throw new ArgumentNullException("originalIssuer");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(6943892U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			bool flag = entity.NameClaim != null && SPClaimTypes.Equals(SPActiveDirectoryClaimProvider.SecurityGroupClaimType, entity.NameClaim.ClaimType) && SPClaimTypes.Equals(SPActiveDirectoryClaimProvider.SecurityGroupClaimValueType, entity.NameClaim.ValueType) && SPOriginalIssuers.Equals(originalIssuer, entity.NameClaim.OriginalIssuer);
			if (!flag)
			{
				ULS.SendTraceTag(5895432U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity is not trusted security group. '{0}'.", new object[] { entity.LogString() });
			}
			else if (!entity.IncludesKey)
			{
				ULS.SendTraceTag(5326032U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity does not have key so test name only for trusted security group status. Value: '{0}', '{1}'.", new object[]
				{
					flag,
					entity.LogString()
				});
			}
			else if (entity.KeyClaim == null)
			{
				ULS.SendTraceTag(5326033U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Trusted security group name is claim but key is not. '{0}'.", new object[] { entity.LogString() });
				flag = false;
			}
			else if (!string.Equals(entity.Name, entity.Key, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(5326034U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Trusted security group name and key inconsistent. '{0}'.", new object[] { entity.LogString() });
				flag = false;
			}
			else
			{
				flag = SPClaimTypes.Equals(SPActiveDirectoryClaimProvider.SecurityGroupClaimType, entity.KeyClaim.ClaimType) && SPClaimTypes.Equals(SPActiveDirectoryClaimProvider.SecurityGroupClaimValueType, entity.KeyClaim.ValueType) && SPOriginalIssuers.Equals(originalIssuer, entity.KeyClaim.OriginalIssuer);
				ULS.SendTraceTag(5895433U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity has both name and key so tested both for trusted security group status. Value: '{0}', '{1}'.", new object[]
				{
					flag,
					entity.LogString()
				});
			}
			return flag;
		}

		// Token: 0x060114AF RID: 70831 RVA: 0x006B8D6C File Offset: 0x006B6F6C
		protected bool IsTrustedClaimsEntity(string originalIssuer, SPMigrationEntity entity)
		{
			if (string.IsNullOrEmpty(originalIssuer))
			{
				ULS.SendTraceTag(6943893U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The originalIssuer is null or empty.");
				throw new ArgumentNullException("originalIssuer");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(6943894U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			bool flag = false;
			if (this.IsTrustedClaimsUser(originalIssuer, entity) || this.IsTrustedClaimsSecurityGroup(originalIssuer, entity))
			{
				flag = true;
			}
			else
			{
				ULS.SendTraceTag(5895434U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity has is neither trusted user or trusted security group. '{0}'.", new object[] { entity.LogString() });
			}
			return flag;
		}

		// Token: 0x0400B713 RID: 46867
		private SPTrustedBackedByActiveDirectoryClaimProvider m_ClaimProvider;
	}
}
