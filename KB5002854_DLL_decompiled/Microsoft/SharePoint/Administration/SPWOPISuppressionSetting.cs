using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("6202ECE3-51CB-4890-B3F7-854FAF3BA9D6")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPWOPISuppressionSetting : SPPersistedUpgradableObject
{
	[Persisted]
	private string m_ExtOrProgId;

	[Persisted]
	private string m_Action;

	private bool ChangeEventHandlerInitialized;

	private bool WopiRedirRefreshedForCreate;

	private bool WopiRedirRefreshedForDelete;

	private object RefreshWopiRedirLock = new object();

	private SPConfigurationChangeEventHandler m_DeleteHandler;

	internal string ExtOrProgId => m_ExtOrProgId;

	internal string Action => m_Action;

	public SPWOPISuppressionSetting()
	{
		RegistChangeEventHandler();
	}

	public SPWOPISuppressionSetting(string extOrProgId, string action, SPFileUrlRedirectManager manager)
		: base(GetWOPISuppressionSettingKey(extOrProgId, action), manager)
	{
		if (extOrProgId.StartsWith(".", StringComparison.OrdinalIgnoreCase))
		{
			extOrProgId = extOrProgId.Substring(1);
		}
		m_ExtOrProgId = extOrProgId.ToUpper(CultureInfo.InvariantCulture);
		m_Action = action.ToUpper(CultureInfo.InvariantCulture);
		RegistChangeEventHandler();
	}

	internal static string GetWOPISuppressionSettingKey(string extOrProgId, string wopiAction)
	{
		if (extOrProgId.StartsWith(".", StringComparison.OrdinalIgnoreCase))
		{
			extOrProgId = extOrProgId.Substring(1);
		}
		extOrProgId = extOrProgId.ToUpper(CultureInfo.InvariantCulture);
		wopiAction = wopiAction.ToUpper(CultureInfo.InvariantCulture);
		return extOrProgId + '_' + wopiAction;
	}

	private void RegistChangeEventHandler()
	{
		if (!ChangeEventHandlerInitialized)
		{
			m_DeleteHandler = OnConfigurationChanged;
			SPFarm.ObjectDeleted += m_DeleteHandler;
			ChangeEventHandlerInitialized = true;
		}
	}

	private void UnregistChangeEventHandler()
	{
		if (ChangeEventHandlerInitialized)
		{
			if (m_DeleteHandler != null)
			{
				SPFarm.ObjectDeleted -= m_DeleteHandler;
			}
			ChangeEventHandlerInitialized = false;
		}
	}

	private void OnConfigurationChanged(object sender, SPConfigurationChangeEventArgs eventArgs)
	{
		if (eventArgs != null && !(null == eventArgs.Farm) && eventArgs.ObjectId == base.Id && SPPersistedObjectChangeEvent.Delete == eventArgs.ChangeEvent)
		{
			RefreshWopiDefaultClickCache(isCreate: false);
			UnregistChangeEventHandler();
		}
	}

	internal void RefreshWopiDefaultClickCache(bool isCreate)
	{
		if (!SPWOPIHost.AttemptedGetWopiRedirectXml)
		{
			return;
		}
		if (isCreate)
		{
			if (WopiRedirRefreshedForCreate)
			{
				return;
			}
		}
		else if (WopiRedirRefreshedForDelete)
		{
			return;
		}
		lock (RefreshWopiRedirLock)
		{
			using (SPRequest sPRequest = SPFarm.RequestNoAuth)
			{
				ULS.SendTraceTag(2475796u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Refresh default-click cache for WOPI, because WOPI suppression settings for '{0} {1}' have been {2}.", ExtOrProgId, Action, isCreate ? "created" : "deleted");
				sPRequest.RefreshWOPIRedir();
			}
			if (isCreate)
			{
				WopiRedirRefreshedForCreate = true;
			}
			else
			{
				WopiRedirRefreshedForDelete = true;
			}
		}
	}
}
