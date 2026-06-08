using System;
using System.Collections.Specialized;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.SharePoint.PowerShell;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Publishing.Cmdlet;

[Cmdlet("Get", "SPSiteSubscriptionEdiscoverySearchScope", SupportsShouldProcess = true)]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class SPCmdletGetSiteSubscriptionEdiscoverySearchScope : SPCmdlet
{
	private SPSiteSubscriptionPipeBind identityPipeBind;

	private SPSiteSubscription claw;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public SPSiteSubscriptionPipeBind Identity
	{
		get
		{
			return identityPipeBind;
		}
		set
		{
			identityPipeBind = value;
		}
	}

	protected override bool RequireUserFarmAdmin()
	{
		return true;
	}

	protected override void InternalValidate()
	{
		claw = Identity.Read();
		if (claw == null)
		{
			((SPCmdlet)this).WriteError((Exception)new ArgumentException(Resources.GetString("CmdletParameterInvalidSiteSubscriptionObject")), (ErrorCategory)5, (object)this);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		if (((SPBaseCollection)claw.Sites).Count <= 0)
		{
			((SPCmdlet)this).WriteError((Exception)new ArgumentException(Resources.GetString("CmdletParameterNoSitesInSiteSubscription")), (ErrorCategory)5, (object)this);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	protected override void InternalProcessRecord()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_0042: Expected O, but got Unknown
		Guid empty = Guid.Empty;
		SPSite val = null;
		string text = string.Empty;
		SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(claw);
		if (settings != null)
		{
			settings.TryGetProperty("eDiscovery_SiteSubscription_Hub", ref empty);
			if (empty != Guid.Empty)
			{
				SPSite val2 = new SPSite(empty);
				val = val2;
				SPSite val3 = val2;
				try
				{
					text = ((StringDictionary)(object)val.RootWeb.Properties)["eDiscovery_SiteSubscription_SearchScope"];
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
		}
		((SPCmdlet)this).WriteResult((object)text);
	}
}
