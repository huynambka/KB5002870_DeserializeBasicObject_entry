using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.AccessControl;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.SecureStoreService.Server.Upgrade;

[TargetSchemaVersion("14.0.1.0")]
internal sealed class AddDefaultACLs : SecureStoreServiceApplicationAction
{
	public override string Description => "Setting default ACL's for Secure Store Service Application";

	public override void Upgrade()
	{
		try
		{
			((SPAction)this).Log.Info("Upgrading Secure Store Service Application '{0}'", new object[1] { ((SPPersistedObject)base.SecureStoreServiceApplication).Name });
			SPIisWebServiceApplicationSecurity accessControl = ((SPIisWebServiceApplication)base.SecureStoreServiceApplication).GetAccessControl();
			SPClaim val = SPSystemClaimProvider.CreateFarmClaim(((SPPersistedObject)((SPPersistedObject)base.SecureStoreServiceApplication).Farm).Id);
			if (!FindRuleForClaim(accessControl, val))
			{
				SPAclAccessRule<SPIisWebServiceApplicationRights> accessRule = new SPAclAccessRule<SPIisWebServiceApplicationRights>(val, (SPIisWebServiceApplicationRights)(-1));
				((SPAclSecurity<SPIisWebServiceApplicationRights>)(object)accessControl).SetAccessRule(accessRule);
				((SPAction)this).Log.Info("Setting access control for Secure Store Service Application '{0}'", new object[1] { ((SPPersistedObject)base.SecureStoreServiceApplication).Name });
				((SPIisWebServiceApplication)base.SecureStoreServiceApplication).SetAccessControl(accessControl);
			}
			else
			{
				((SPAction)this).Log.Info("Skipping Secure Store Service Application '{0}' upgrade, it already has an ACE for the farm.", new object[1] { ((SPPersistedObject)base.SecureStoreServiceApplication).Name });
			}
			((SPAction)this).Log.Info("Finished upgrading Secure Store Service Application '{0}'", new object[1] { ((SPPersistedObject)base.SecureStoreServiceApplication).Name });
		}
		catch (Exception ex)
		{
			((SPAction)this).Log.Error("Failed to upgrade Secure Store Service Application '{0}'. Exception details: ", ex, new object[1] { ((SPPersistedObject)base.SecureStoreServiceApplication).Name });
		}
	}

	private static bool FindRuleForClaim(SPIisWebServiceApplicationSecurity security, SPClaim claim)
	{
		string value = SPClaimProviderManager.Local.EncodeClaim(claim);
		foreach (SPAce<SPIisWebServiceApplicationRights> item in ((SPAclSecurity<SPIisWebServiceApplicationRights>)(object)security).ToAcl())
		{
			if (item.PrincipalName.Equals(value, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}
}
