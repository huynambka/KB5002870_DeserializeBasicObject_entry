using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Portal.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class MySiteDocumentLibraryAsyncSettingsUpgrader : MySiteUpgraderBase
{
	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (properties == null)
			{
				throw new ArgumentNullException("properties");
			}
			SPFeature feature = properties.Feature;
			object parent = feature.Parent;
			SPSite val = (SPSite)((parent is SPSite) ? parent : null);
			if (val == null)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "FeatureIsNotSiteScope", new object[0]));
			}
			base.Log.InfoTag(20309603u, "Begin Do" + upgradeActionName + "() [SPWeb Url=" + val.RootWeb.Url + "]");
			string text;
			if ((text = upgradeActionName) != null)
			{
				_ = text == "MySiteDocumentLibrary_EnsureOneNoteItemEventReceiver";
			}
			base.Log.InfoTag(20309632u, "End Do" + upgradeActionName + "() [SPWeb Url=" + val.RootWeb.Url + "]");
		}
		catch (Exception ex)
		{
			base.Log.InfoTag(20309633u, "MySiteDocLib:MySiteDocumentLibraryAsyncSettingsUpgrader.FeatureUpgrading:Exception:" + ex.ToString());
			throw;
		}
	}

	internal static void DoMySiteDocumentLibrary_EnsureOneNoteItemEventReceiver(SPSite site, SPLog log)
	{
	}
}
