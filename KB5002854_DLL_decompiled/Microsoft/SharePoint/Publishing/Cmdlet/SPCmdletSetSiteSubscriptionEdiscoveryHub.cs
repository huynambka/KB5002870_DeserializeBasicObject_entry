using System;
using System.Collections.Specialized;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.SharePoint.PowerShell;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Publishing.Cmdlet;

[Cmdlet("Set", "SPSiteSubscriptionEdiscoveryHub", SupportsShouldProcess = true)]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class SPCmdletSetSiteSubscriptionEdiscoveryHub : SPCmdlet
{
	private SPSitePipeBind hubSiteCollectionPipeBind;

	private string clawSearchScope;

	private SPSite hubSiteCollection;

	private SPSiteSubscription claw;

	private SPSiteSubscriptionSettingsManager settingsManager;

	[Parameter(Mandatory = true, ValueFromPipeline = true)]
	public SPSitePipeBind Site
	{
		get
		{
			return hubSiteCollectionPipeBind;
		}
		set
		{
			hubSiteCollectionPipeBind = value;
		}
	}

	[Parameter(Mandatory = false, ValueFromPipelineByPropertyName = true)]
	public string SearchScope
	{
		get
		{
			return clawSearchScope;
		}
		set
		{
			clawSearchScope = value;
		}
	}

	protected override bool RequireUserFarmAdmin()
	{
		return true;
	}

	protected override void InternalValidate()
	{
		hubSiteCollection = ((SPCmdletPipeBind<SPSite>)(object)hubSiteCollectionPipeBind).Read();
		if (hubSiteCollection == null)
		{
			((SPCmdlet)this).WriteError((Exception)new ArgumentException(Resources.GetString("CmdletParameterInvalidSiteObject")), (ErrorCategory)5, (object)this);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		if (hubSiteCollection.RootWeb.Features[FeatureIds.Holds] == null)
		{
			((SPCmdlet)this).WriteError((Exception)new ArgumentException(Resources.GetString("CmdletParameterHubSiteHoldsNotEnabled")), (ErrorCategory)5, (object)this);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		claw = hubSiteCollection.SiteSubscription;
		if (claw == null)
		{
			((SPCmdlet)this).WriteError((Exception)new ArgumentException(Resources.GetString("CmdletParameterHubSiteNoSubscription")), (ErrorCategory)5, (object)this);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		settingsManager = SPSiteSubscriptionSettingsManager.Local;
		if (settingsManager == null)
		{
			((SPCmdlet)this).WriteError((Exception)new ArgumentException(Resources.GetString("CmdletParameterNoSubscriptionSettingsManager")), (ErrorCategory)5, (object)this);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		if (string.IsNullOrEmpty(clawSearchScope))
		{
			clawSearchScope = string.Empty;
			((SPCmdlet)this).WriteError((Exception)new ArgumentException(Resources.GetString("CmdletParameterEdiscoveryNoSearchScopes")), (ErrorCategory)5, (object)this);
		}
	}

	protected override void InternalProcessRecord()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		SPServiceContext context = SPServiceContext.GetContext(hubSiteCollection);
		SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(context);
		Guid guid = default(Guid);
		if (settings.TryGetProperty("eDiscovery_SiteSubscription_Hub", ref guid) && guid != hubSiteCollection.ID)
		{
			SPSite val = new SPSite(guid);
			try
			{
				val.RootWeb.AllowUnsafeUpdates = true;
				((StringDictionary)(object)val.RootWeb.Properties)["Is_eDiscovery_SiteSubscription_Hub"] = bool.FalseString;
				val.RootWeb.Properties.Update();
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		SPSiteSubscriptionPropertyCollection properties = settingsManager.GetProperties(claw);
		properties.SetValue("eDiscovery_SiteSubscription_Hub", hubSiteCollection.ID);
		((SPSiteSubscriptionSettingsObject)properties).Update();
		hubSiteCollection.RootWeb.AllowUnsafeUpdates = true;
		((StringDictionary)(object)hubSiteCollection.RootWeb.Properties)["Is_eDiscovery_SiteSubscription_Hub"] = bool.TrueString;
		((StringDictionary)(object)hubSiteCollection.RootWeb.Properties)["eDiscovery_SiteSubscription_SearchScope"] = clawSearchScope;
		hubSiteCollection.RootWeb.Properties.Update();
	}
}
