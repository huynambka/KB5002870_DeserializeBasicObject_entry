using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.SearchSubscriptionSettings;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration.SearchSubscriptionSettings;

[Guid("79F70B11-CF00-4BBC-8806-64D619FC273F")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class LocalSubscriptionSettingsServiceApplication : SPSubscriptionSettingsSimpleAdminService
{
	private const string ObjectName = "LocalSubscriptionSettingsServiceApplication";

	private static readonly object initializationMutex = new object();

	public LocalSubscriptionSettingsServiceApplication()
	{
	}

	public LocalSubscriptionSettingsServiceApplication(string name, SPPersistedObject parent)
		: base(name, parent)
	{
	}

	public override SPSubscriptionSettingsPropertySetResult GetSubscriptionPropertySet(Guid subscriptionId, Guid typeId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		SPSubscriptionSettingsPropertySetResult result = null;
		SearchSubscriptionSettingsStore val = new SearchSubscriptionSettingsStore();
		IDictionary<string, object> settings = val.GetSettings(subscriptionId);
		if (settings != null && settings.Count > 0)
		{
			Dictionary<string, object> dictionary = (settings as Dictionary<string, object>) ?? new Dictionary<string, object>(settings);
			string text = SPSiteSubscriptionPropertyCollection.XmlFromProperties(dictionary);
			result = new SPSubscriptionSettingsPropertySetResult(true, SPSiteSubscriptionSettingsObjectType.AdminProperties, 0L, text);
		}
		return result;
	}

	public static void Ensure()
	{
		SPSubscriptionSettingsServiceApplicationProxy local = SPSubscriptionSettingsServiceApplicationProxy.Local;
		if (!((SPPersistedObject)(object)local != (SPPersistedObject)null) || !((SPPersistedObject)(object)local.LocalAdminApplication == (SPPersistedObject)null))
		{
			return;
		}
		lock (initializationMutex)
		{
			if ((SPPersistedObject)(object)local.LocalAdminApplication == (SPPersistedObject)null)
			{
				LocalSubscriptionSettingsServiceApplication child = ((SPPersistedObject)local).GetChild<LocalSubscriptionSettingsServiceApplication>("LocalSubscriptionSettingsServiceApplication");
				if ((SPPersistedObject)(object)child != (SPPersistedObject)null)
				{
					((SPPersistedObject)child).Delete();
				}
				LocalSubscriptionSettingsServiceApplication localSubscriptionSettingsServiceApplication = new LocalSubscriptionSettingsServiceApplication("LocalSubscriptionSettingsServiceApplication", (SPPersistedObject)(object)local);
				((SPPersistedObject)localSubscriptionSettingsServiceApplication).Update();
				local.LocalAdminApplication = (SPSubscriptionSettingsSimpleAdminService)(object)localSubscriptionSettingsServiceApplication;
				((SPPersistedObject)local).Update();
			}
		}
	}
}
