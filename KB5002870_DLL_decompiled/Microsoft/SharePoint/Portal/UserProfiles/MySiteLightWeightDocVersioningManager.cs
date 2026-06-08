using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class MySiteLightWeightDocVersioningManager : SPItemEventReceiver
{
	public static void RegisterEventReceivers(SPList myDocLib)
	{
		try
		{
			ULS.SendTraceTag(1680975u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Verbose, "Register My Site Document Library Light Weight Doc Versioning Manager List Item Event Receivers");
			if (!AreLWEventReceiversRegistered(myDocLib))
			{
				MySiteLightWeightDocVersioningItemEventReceiver.RegisterEventReceiver(myDocLib, (SPEventReceiverType)2, (SPEventReceiverSynchronization)1);
				MySiteLightWeightDocVersioningItemEventReceiver.RegisterEventReceiver(myDocLib, (SPEventReceiverType)10002, (SPEventReceiverSynchronization)2);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1680976u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "{0}:{1}", "MySiteDocLib:MySiteLightWeightDocVersioningManager.RegisterEventReceivers:Exception", ex.ToString());
			throw;
		}
	}

	public static void UnregisterEventReceivers(SPList myDocLib)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		try
		{
			ULS.SendTraceTag(1680977u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Verbose, "Unregister My Site Document Library Light Weight Doc Versioning Manager List Item Event Receivers");
			List<SPEventReceiverDefinition> list = new List<SPEventReceiverDefinition>();
			foreach (SPEventReceiverDefinition item in (SPBaseCollection)myDocLib.EventReceivers)
			{
				SPEventReceiverDefinition val = item;
				if (val.Class == typeof(MySiteLightWeightDocVersioningItemEventReceiver).FullName)
				{
					list.Add(val);
				}
			}
			foreach (SPEventReceiverDefinition item2 in list)
			{
				item2.Delete();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1680978u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "{0}:{1}", "MySiteDocLib:MySiteLightWeightDocVersioningManager.UnregisterEventReceivers:Exception", ex.ToString());
			throw;
		}
	}

	public static bool AreLWEventReceiversRegistered(SPList myDocLib)
	{
		return MySiteDocumentLibraryItemEventReceiver.AreEventReceiversRegistered(myDocLib, typeof(MySiteLightWeightDocVersioningItemEventReceiver), 2);
	}
}
