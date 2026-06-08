using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Portal.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class MySiteQuickLaunchFeatureReceiver : SPFeatureReceiver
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
		Log.InfoTag(2454999u, "Activating My Site QuickLaunch Feature");
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		object parent = properties.Feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val != null)
		{
			val.AllProperties["AllowSubwebsOnQuickLaunch"] = true.ToString();
			val.Update();
		}
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		Log.InfoTag(2455000u, "Deactivating My Site QuickLaunch Feature");
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		object parent = properties.Feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val != null && val.AllProperties.ContainsKey("AllowSubwebsOnQuickLaunch"))
		{
			val.AllProperties.Remove("AllowSubwebsOnQuickLaunch");
			val.Update();
		}
	}
}
