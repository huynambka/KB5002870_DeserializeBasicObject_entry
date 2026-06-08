using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class MySiteDocumentLibraryItemEventReceiver : SPItemEventReceiver
{
	private static Guid IsMyDocumentsFieldGuid = new Guid("8100A343-029A-470A-AE87-27E8D038D781");

	public static bool AreEventReceiversRegistered(SPList list, Type type, int count)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		int num = 0;
		foreach (SPEventReceiverDefinition item in (SPBaseCollection)list.EventReceivers)
		{
			SPEventReceiverDefinition val = item;
			if (val.Class == type.FullName)
			{
				num = checked(num + 1);
				if (num == count)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool AreSharingHintEventReceiversRegistered(SPList myDocLib)
	{
		return AreEventReceiversRegistered(myDocLib, typeof(MySiteDocumentLibraryItemEventReceiver), 1);
	}

	public static void RegisterEventReceivers(SPList myDocLib)
	{
		try
		{
			ULS.SendTraceTag(1680923u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Verbose, "Register My Site Document Library Feature List Item Event Receivers");
			if (!AreSharingHintEventReceiversRegistered(myDocLib))
			{
				RegisterEventReceiver(myDocLib, (SPEventReceiverType)1, (SPEventReceiverSynchronization)1);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1680924u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "{0}:{1}", "MySiteDocLib:MySiteDocumentLibraryItemEventReceiver.RegisterEventReceivers:Exception", ex.ToString());
			throw;
		}
	}

	public static void RegisterEventReceiver(SPList myDocLib, SPEventReceiverType eventReceiverType, SPEventReceiverSynchronization eventReceiverSynchronization)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		SPEventReceiverDefinition val = myDocLib.EventReceivers.Add();
		Type typeFromHandle = typeof(MySiteDocumentLibraryItemEventReceiver);
		val.Type = eventReceiverType;
		val.Assembly = typeFromHandle.Assembly.FullName;
		val.Class = typeFromHandle.FullName;
		val.Synchronization = eventReceiverSynchronization;
		val.Update();
	}

	public static void UnregisterEventReceivers(SPList myDocLib)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		try
		{
			ULS.SendTraceTag(1680925u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Verbose, "Unregister My Site Document Library Feature List Item Event Receivers");
			List<SPEventReceiverDefinition> list = new List<SPEventReceiverDefinition>();
			foreach (SPEventReceiverDefinition item in (SPBaseCollection)myDocLib.EventReceivers)
			{
				SPEventReceiverDefinition val = item;
				if (val.Class == typeof(MySiteDocumentLibraryItemEventReceiver).FullName)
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
			ULS.SendTraceTag(1680926u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "{0}:{1}", "MySiteDocLib:MySiteDocumentLibraryItemEventReceiver.UnregisterEventReceivers:Exception", ex.ToString());
			throw;
		}
	}

	public override void ItemAdding(SPItemEventProperties properties)
	{
		try
		{
			InitializeIsMyDocumentsField(properties);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1680927u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "{0}:{1}", "MySiteDocLib:MySiteDocumentLibraryItemEventReceiver.ItemAdding:Exception", ex.ToString());
			throw;
		}
	}

	private static void InitializeIsMyDocumentsField(SPItemEventProperties properties)
	{
		properties.AfterProperties["IsMyDocuments"] = 1;
	}
}
