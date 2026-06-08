using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B26 RID: 6950
	public abstract class SPFormsClaimMigration : SPClaimsMigration
	{
		// Token: 0x0601145F RID: 70751 RVA: 0x006B558C File Offset: 0x006B378C
		protected SPFormsClaimMigration(SPFormsClaimMigrationConfiguration configuration)
			: base(configuration)
		{
		}

		// Token: 0x17005466 RID: 21606
		// (get) Token: 0x06011460 RID: 70752 RVA: 0x006B5595 File Offset: 0x006B3795
		protected new SPFormsClaimMigrationConfiguration Configuration
		{
			get
			{
				return base.Configuration as SPFormsClaimMigrationConfiguration;
			}
		}

		// Token: 0x17005467 RID: 21607
		// (get) Token: 0x06011461 RID: 70753 RVA: 0x006B55A2 File Offset: 0x006B37A2
		protected virtual bool UseUserKey
		{
			get
			{
				return SPMembershipUserKeyType.ProviderUserKey == SPWebService.ContentService.MembershipUserKeyType;
			}
		}

		// Token: 0x17005468 RID: 21608
		// (get) Token: 0x06011462 RID: 70754 RVA: 0x006B55B1 File Offset: 0x006B37B1
		protected virtual string FormsUserOriginalIssuer
		{
			get
			{
				return SPOriginalIssuers.Format(SPOriginalIssuerType.Forms, this.Configuration.MembershipProviderName);
			}
		}

		// Token: 0x17005469 RID: 21609
		// (get) Token: 0x06011463 RID: 70755 RVA: 0x006B55C8 File Offset: 0x006B37C8
		protected virtual string FormsRoleOriginalIssuer
		{
			get
			{
				string text = null;
				if (this.Configuration.RoleProviderName != null)
				{
					text = SPOriginalIssuers.Format(SPOriginalIssuerType.Forms, this.Configuration.RoleProviderName);
				}
				return text;
			}
		}

		// Token: 0x06011464 RID: 70756 RVA: 0x006B55F8 File Offset: 0x006B37F8
		public override bool IntializaForWebApplication(SPWebApplication webApplication)
		{
			if (null == webApplication)
			{
				ULS.SendTraceTag(6943840U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The webApplication is null.");
				throw new ArgumentNullException("webApplication");
			}
			bool flag;
			if (!base.IntializaForWebApplication(webApplication))
			{
				flag = false;
			}
			else if (!this.Configuration.IntializaForWebApplication(webApplication))
			{
				ULS.SendTraceTag(5325976U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "WebApplication is not compatible with migrator configuration. SPWebApplicaiton: '{0}'.", new object[] { webApplication.Id });
				flag = false;
			}
			else
			{
				ULS.SendTraceTag(5895388U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "WebApplication is compatible with migrator configuration. SPWebApplicaiton: '{0}'.", new object[] { webApplication.Id });
				flag = true;
			}
			return flag;
		}

		// Token: 0x06011465 RID: 70757 RVA: 0x006B56AC File Offset: 0x006B38AC
		protected bool IsFormsClaimsUser(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			if (context == null)
			{
				ULS.SendTraceTag(6943841U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
				throw new ArgumentNullException("context");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(6943842U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			bool flag = entity.NameClaim != null && SPClaimTypes.Equals(SPFormsClaimProvider.FormsUserClaimType, entity.NameClaim.ClaimType) && SPClaimTypes.Equals(SPFormsClaimProvider.FormsUserClaimValueType, entity.NameClaim.ValueType) && SPOriginalIssuers.Equals(this.FormsUserOriginalIssuer, entity.NameClaim.OriginalIssuer);
			if (!flag)
			{
				ULS.SendTraceTag(5895389U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity is not forms user. '{0}'.", new object[] { entity.LogString() });
			}
			else if (!entity.IncludesKey)
			{
				ULS.SendTraceTag(5325977U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity does not have key so test name only for forms user status. '{0}'.", new object[] { entity.LogString() });
			}
			else if (entity.KeyClaim == null)
			{
				ULS.SendTraceTag(5325978U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Forms user name is claim but key is not. '{0}'.", new object[] { entity.LogString() });
				flag = false;
			}
			else if (!this.UseUserKey)
			{
				flag = string.Equals(entity.Name, entity.Key, StringComparison.OrdinalIgnoreCase);
				ULS.SendTraceTag(5895390U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity been tested both for forms user status. Value: '{0}', '{1}'.", new object[]
				{
					flag,
					entity.LogString()
				});
			}
			else
			{
				flag = SPClaimTypes.Equals(SPClaimTypes.ProviderUserKey, entity.KeyClaim.ClaimType) && SPClaimTypes.Equals(SPClaimValueTypes.String, entity.KeyClaim.ValueType) && SPOriginalIssuers.Equals(this.FormsUserOriginalIssuer, entity.KeyClaim.OriginalIssuer);
				ULS.SendTraceTag(5895391U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity been tested both for forms user status. Value: '{0}', '{1}'.", new object[]
				{
					flag,
					entity.LogString()
				});
			}
			return flag;
		}

		// Token: 0x06011466 RID: 70758 RVA: 0x006B58C4 File Offset: 0x006B3AC4
		protected bool IsFormsClaimsRole(SPClaimMigrationContext context, SPMigrationEntity entity)
		{
			if (context == null)
			{
				ULS.SendTraceTag(6943843U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
				throw new ArgumentNullException("context");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(6943872U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			bool flag = entity.NameClaim != null && SPClaimTypes.Equals(SPFormsClaimProvider.FormsRoleClaimType, entity.NameClaim.ClaimType) && SPClaimTypes.Equals(SPFormsClaimProvider.FormsRoleClaimValueType, entity.NameClaim.ValueType);
			if (!flag)
			{
				ULS.SendTraceTag(5895392U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity is not forms role. '{0}'.", new object[] { entity.LogString() });
			}
			else if (!entity.IncludesKey)
			{
				ULS.SendTraceTag(5325979U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity does not have key so test name only for forms role status. '{0}'.", new object[] { entity.LogString() });
			}
			else if (entity.KeyClaim == null)
			{
				ULS.SendTraceTag(5325980U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Forms role name is claim but key is not. '{0}'.", new object[] { entity.LogString() });
				flag = false;
			}
			else if (!string.Equals(entity.Name, entity.Key, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(5325981U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Forms role name and key inconsistent. '{0}'.", new object[] { entity.LogString() });
				flag = false;
			}
			else if (this.FormsRoleOriginalIssuer == null)
			{
				ULS.SendTraceTag(5895393U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Can't get forms role original issuere. '{0}'.", new object[] { entity.LogString() });
				flag = false;
			}
			else
			{
				flag = SPOriginalIssuers.Equals(this.FormsRoleOriginalIssuer, entity.NameClaim.OriginalIssuer);
				ULS.SendTraceTag(5895394U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity been tested both for forms role status. Value: '{0}', '{1}'.", new object[]
				{
					flag,
					entity.LogString()
				});
			}
			return flag;
		}
	}
}
