using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.Claims;

public abstract class SPTrustedBackedByActiveDirectoryClaimsMigration : SPClaimsMigration
{
	private SPTrustedBackedByActiveDirectoryClaimProvider m_ClaimProvider;

	protected new SPTrustedClaimsMigrationConfiguration Configuration => base.Configuration as SPTrustedClaimsMigrationConfiguration;

	protected SPTrustedBackedByActiveDirectoryClaimProvider ClaimProvider => m_ClaimProvider;

	protected SPTrustedBackedByActiveDirectoryIdentityType IdentityType => m_ClaimProvider.IdentityType;

	protected internal SPTrustedBackedByActiveDirectoryClaimsMigration(SPTrustedClaimsMigrationConfiguration configuration)
		: base(configuration)
	{
		if ((m_ClaimProvider = configuration.TrustedLoginProvider.ClaimProvider as SPTrustedBackedByActiveDirectoryClaimProvider) == null)
		{
			ULS.SendTraceTag(5326025u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Trusted login provider has claim provider that isn't SPTrustedBackedByActiveDirectoryClaimProvider. TrustedLoginProvider: '{0}'.", configuration.TrustedLoginProvider.Name);
			throw new ArgumentException(null, "configuration");
		}
	}

	public override bool IntializaForWebApplication(SPWebApplication webApplication)
	{
		bool result = false;
		if (!base.IntializaForWebApplication(webApplication))
		{
			ULS.SendTraceTag(5326026u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Migrator initialization failed. WebApplication: '{0}'.", webApplication.Id);
		}
		else if (!Configuration.IntializaForWebApplication(webApplication))
		{
			ULS.SendTraceTag(5326027u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Migrator configuration failed. WebApplication: '{0}'.", webApplication.Id);
		}
		else if (!SPTrustedBackedByActiveDirectoryClaimProvider.IsValidLoginProvider(Configuration.TrustedLoginProvider))
		{
			ULS.SendTraceTag(5326028u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Trusted login provider is not a valid configuration for migrator. WebApplication: '{0}', TrustedLoginProvider: '{1}'.", webApplication.Id, Configuration.TrustedLoginProvider.Name);
		}
		else
		{
			ULS.SendTraceTag(5326029u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "Successfully intialized for migration of web applicaiton. WebApplication: '{0}', TrustedLoginProvider: '{1}'.", webApplication.Id, Configuration.TrustedLoginProvider.Name);
			base.WebApplication = webApplication;
			result = true;
		}
		return result;
	}

	protected bool IsTrustedClaimsUser(string originalIssuer, SPMigrationEntity entity)
	{
		if (string.IsNullOrEmpty(originalIssuer))
		{
			ULS.SendTraceTag(6943889u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The originalIssuer is null or empty.");
			throw new ArgumentNullException("originalIssuer");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(6943890u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		bool flag = entity.NameClaim != null && SPClaimTypes.Equals(ClaimProvider.UserClaimType, entity.NameClaim.ClaimType) && SPClaimTypes.Equals(SPTrustedBackedByActiveDirectoryClaimProvider.UserClaimValueType, entity.NameClaim.ValueType) && SPOriginalIssuers.Equals(originalIssuer, entity.NameClaim.OriginalIssuer);
		if (!flag)
		{
			ULS.SendTraceTag(5895430u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity is not trusted user. '{0}'.", entity.LogString());
		}
		else if (!entity.IncludesKey)
		{
			ULS.SendTraceTag(5326030u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity does not have key so test name only for trusted user status. Value: '{0}', '{1}'.", flag, entity.LogString());
		}
		else if (entity.KeyClaim == null)
		{
			ULS.SendTraceTag(5326031u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Trusted user name is claim but key is not. '{0}'.", entity.LogString());
			flag = false;
		}
		else
		{
			flag = SPClaimTypes.Equals(SPTrustedBackedByActiveDirectoryClaimProvider.UserKeyClaimType, entity.KeyClaim.ClaimType) && SPClaimTypes.Equals(SPTrustedBackedByActiveDirectoryClaimProvider.UserKeyClaimValueType, entity.KeyClaim.ValueType) && SPOriginalIssuers.Equals(originalIssuer, entity.KeyClaim.OriginalIssuer);
			ULS.SendTraceTag(5895431u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity has both user name and user key so tested both for trusted user status. Value: '{0}', '{1}'.", flag, entity.LogString());
		}
		return flag;
	}

	protected bool IsTrustedClaimsSecurityGroup(string originalIssuer, SPMigrationEntity entity)
	{
		if (string.IsNullOrEmpty(originalIssuer))
		{
			ULS.SendTraceTag(6943891u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The originalIssuer is null or empty.");
			throw new ArgumentNullException("originalIssuer");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(6943892u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		bool flag = entity.NameClaim != null && SPClaimTypes.Equals(SPActiveDirectoryClaimProvider.SecurityGroupClaimType, entity.NameClaim.ClaimType) && SPClaimTypes.Equals(SPActiveDirectoryClaimProvider.SecurityGroupClaimValueType, entity.NameClaim.ValueType) && SPOriginalIssuers.Equals(originalIssuer, entity.NameClaim.OriginalIssuer);
		if (!flag)
		{
			ULS.SendTraceTag(5895432u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity is not trusted security group. '{0}'.", entity.LogString());
		}
		else if (!entity.IncludesKey)
		{
			ULS.SendTraceTag(5326032u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity does not have key so test name only for trusted security group status. Value: '{0}', '{1}'.", flag, entity.LogString());
		}
		else if (entity.KeyClaim == null)
		{
			ULS.SendTraceTag(5326033u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Trusted security group name is claim but key is not. '{0}'.", entity.LogString());
			flag = false;
		}
		else if (!string.Equals(entity.Name, entity.Key, StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(5326034u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Trusted security group name and key inconsistent. '{0}'.", entity.LogString());
			flag = false;
		}
		else
		{
			flag = SPClaimTypes.Equals(SPActiveDirectoryClaimProvider.SecurityGroupClaimType, entity.KeyClaim.ClaimType) && SPClaimTypes.Equals(SPActiveDirectoryClaimProvider.SecurityGroupClaimValueType, entity.KeyClaim.ValueType) && SPOriginalIssuers.Equals(originalIssuer, entity.KeyClaim.OriginalIssuer);
			ULS.SendTraceTag(5895433u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity has both name and key so tested both for trusted security group status. Value: '{0}', '{1}'.", flag, entity.LogString());
		}
		return flag;
	}

	protected bool IsTrustedClaimsEntity(string originalIssuer, SPMigrationEntity entity)
	{
		if (string.IsNullOrEmpty(originalIssuer))
		{
			ULS.SendTraceTag(6943893u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The originalIssuer is null or empty.");
			throw new ArgumentNullException("originalIssuer");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(6943894u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		bool result = false;
		if (IsTrustedClaimsUser(originalIssuer, entity) || IsTrustedClaimsSecurityGroup(originalIssuer, entity))
		{
			result = true;
		}
		else
		{
			ULS.SendTraceTag(5895434u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity has is neither trusted user or trusted security group. '{0}'.", entity.LogString());
		}
		return result;
	}
}
