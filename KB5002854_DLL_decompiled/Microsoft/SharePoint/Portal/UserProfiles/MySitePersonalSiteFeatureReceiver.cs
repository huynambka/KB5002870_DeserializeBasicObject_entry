using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class MySitePersonalSiteFeatureReceiver : SPFeatureReceiver
{
	private SPLog m_log;

	private SPLog Log
	{
		get
		{
			if (m_log == null)
			{
				m_log = SPLog.GetInstance(((object)this).GetType());
			}
			return m_log;
		}
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Invalid comparison between Unknown and I4
		Log.InfoTag(2454997u, "Activating MySitePersonalSite Feature");
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		if (val == null)
		{
			throw new InvalidOperationException("Feature has no parent.");
		}
		SPFeatureActivationPhase effectiveFeatureActivationPhase = SPFeatureActivationContext.Current.GetEffectiveFeatureActivationPhase(properties.Feature.DefinitionId);
		if ((int)effectiveFeatureActivationPhase != 2)
		{
			SPWeb rootWeb = val.RootWeb;
			rootWeb.AllProperties["SRCH_TRAGET_RESULTS_PAGE"] = UrlUtility.EnsureTrailingSlash(SPUtility.GetLayoutsFolder(val)) + "OSSSearchResults.aspx";
			rootWeb.Update();
		}
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		Log.InfoTag(2454998u, "Deactivating MySitePersonalSite Feature");
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
	}
}
