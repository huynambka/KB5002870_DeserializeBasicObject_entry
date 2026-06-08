using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.Claims;

public abstract class SPFormsClaimMigration : SPClaimsMigration
{
	protected new SPFormsClaimMigrationConfiguration Configuration => base.Configuration as SPFormsClaimMigrationConfiguration;

	protected virtual bool UseUserKey => SPMembershipUserKeyType.ProviderUserKey == SPWebService.ContentService.MembershipUserKeyType;

	protected virtual string FormsUserOriginalIssuer => SPOriginalIssuers.Format(SPOriginalIssuerType.Forms, Configuration.MembershipProviderName);

	protected virtual string FormsRoleOriginalIssuer
	{
		get
		{
			string result = null;
			if (Configuration.RoleProviderName != null)
			{
				result = SPOriginalIssuers.Format(SPOriginalIssuerType.Forms, Configuration.RoleProviderName);
			}
			return result;
		}
	}

	protected SPFormsClaimMigration(SPFormsClaimMigrationConfiguration configuration)
		: base(configuration)
	{
	}

	public override bool IntializaForWebApplication(SPWebApplication webApplication)
	{
		if (null == webApplication)
		{
			ULS.SendTraceTag(6943840u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The webApplication is null.");
			throw new ArgumentNullException("webApplication");
		}
		bool flag = false;
		if (!base.IntializaForWebApplication(webApplication))
		{
			return false;
		}
		if (!Configuration.IntializaForWebApplication(webApplication))
		{
			ULS.SendTraceTag(5325976u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "WebApplication is not compatible with migrator configuration. SPWebApplicaiton: '{0}'.", webApplication.Id);
			return false;
		}
		ULS.SendTraceTag(5895388u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "WebApplication is compatible with migrator configuration. SPWebApplicaiton: '{0}'.", webApplication.Id);
		return true;
	}

	protected bool IsFormsClaimsUser(SPClaimMigrationContext context, SPMigrationEntity entity)
	{
		if (context == null)
		{
			ULS.SendTraceTag(6943841u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
			throw new ArgumentNullException("context");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(6943842u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		bool flag = entity.NameClaim != null && SPClaimTypes.Equals(SPFormsClaimProvider.FormsUserClaimType, entity.NameClaim.ClaimType) && SPClaimTypes.Equals(SPFormsClaimProvider.FormsUserClaimValueType, entity.NameClaim.ValueType) && SPOriginalIssuers.Equals(FormsUserOriginalIssuer, entity.NameClaim.OriginalIssuer);
		if (!flag)
		{
			ULS.SendTraceTag(5895389u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity is not forms user. '{0}'.", entity.LogString());
		}
		else if (!entity.IncludesKey)
		{
			ULS.SendTraceTag(5325977u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity does not have key so test name only for forms user status. '{0}'.", entity.LogString());
		}
		else if (entity.KeyClaim == null)
		{
			ULS.SendTraceTag(5325978u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Forms user name is claim but key is not. '{0}'.", entity.LogString());
			flag = false;
		}
		else if (!UseUserKey)
		{
			flag = string.Equals(entity.Name, entity.Key, StringComparison.OrdinalIgnoreCase);
			ULS.SendTraceTag(5895390u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity been tested both for forms user status. Value: '{0}', '{1}'.", flag, entity.LogString());
		}
		else
		{
			flag = SPClaimTypes.Equals(SPClaimTypes.ProviderUserKey, entity.KeyClaim.ClaimType) && SPClaimTypes.Equals(SPClaimValueTypes.String, entity.KeyClaim.ValueType) && SPOriginalIssuers.Equals(FormsUserOriginalIssuer, entity.KeyClaim.OriginalIssuer);
			ULS.SendTraceTag(5895391u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity been tested both for forms user status. Value: '{0}', '{1}'.", flag, entity.LogString());
		}
		return flag;
	}

	protected bool IsFormsClaimsRole(SPClaimMigrationContext context, SPMigrationEntity entity)
	{
		if (context == null)
		{
			ULS.SendTraceTag(6943843u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The context is null.");
			throw new ArgumentNullException("context");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(6943872u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		bool flag = entity.NameClaim != null && SPClaimTypes.Equals(SPFormsClaimProvider.FormsRoleClaimType, entity.NameClaim.ClaimType) && SPClaimTypes.Equals(SPFormsClaimProvider.FormsRoleClaimValueType, entity.NameClaim.ValueType);
		if (!flag)
		{
			ULS.SendTraceTag(5895392u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity is not forms role. '{0}'.", entity.LogString());
		}
		else if (!entity.IncludesKey)
		{
			ULS.SendTraceTag(5325979u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity does not have key so test name only for forms role status. '{0}'.", entity.LogString());
		}
		else if (entity.KeyClaim == null)
		{
			ULS.SendTraceTag(5325980u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Forms role name is claim but key is not. '{0}'.", entity.LogString());
			flag = false;
		}
		else if (!string.Equals(entity.Name, entity.Key, StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(5325981u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Forms role name and key inconsistent. '{0}'.", entity.LogString());
			flag = false;
		}
		else if (FormsRoleOriginalIssuer == null)
		{
			ULS.SendTraceTag(5895393u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Can't get forms role original issuere. '{0}'.", entity.LogString());
			flag = false;
		}
		else
		{
			flag = SPOriginalIssuers.Equals(FormsRoleOriginalIssuer, entity.NameClaim.OriginalIssuer);
			ULS.SendTraceTag(5895394u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity been tested both for forms role status. Value: '{0}', '{1}'.", flag, entity.LogString());
		}
		return flag;
	}
}
