using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Design;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class HtmlDesignEventReceiver : SPItemEventReceiver
{
	private const string StrHtmlDesignEventReceiverName = "Html Design";

	private static Hashtable eventslocks;

	internal static Hashtable EventsLocks
	{
		get
		{
			if (eventslocks == null)
			{
				eventslocks = new Hashtable();
			}
			return eventslocks;
		}
	}

	private static SPEventReceiverDefinitionCollection GetMasterPageEventHandlers(SPWeb rootWeb)
	{
		SPList catalog = rootWeb.GetCatalog((SPListTemplateType)116);
		SPDocumentLibrary val = (SPDocumentLibrary)(object)((catalog is SPDocumentLibrary) ? catalog : null);
		if (val == null)
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
		return ((SPList)val).EventReceivers;
	}

	internal static void Register(SPWeb rootWeb)
	{
		SPEventReceiverDefinitionCollection masterPageEventHandlers = GetMasterPageEventHandlers(rootWeb);
		Type typeFromHandle = typeof(HtmlDesignEventReceiver);
		string fullName = typeFromHandle.Assembly.FullName;
		string fullName2 = typeFromHandle.FullName;
		CommonUtilities.AddEventHandler(masterPageEventHandlers, "Html Design", fullName, fullName2, (SPEventReceiverType)10001, 100, (SPEventReceiverSynchronization)1);
		CommonUtilities.AddEventHandler(masterPageEventHandlers, "Html Design", fullName, fullName2, (SPEventReceiverType)10002, 101, (SPEventReceiverSynchronization)1);
		CommonUtilities.AddEventHandler(masterPageEventHandlers, "Html Design", fullName, fullName2, (SPEventReceiverType)2, 102, (SPEventReceiverSynchronization)1);
		CommonUtilities.AddEventHandler(masterPageEventHandlers, "Html Design", fullName, fullName2, (SPEventReceiverType)3, 103, (SPEventReceiverSynchronization)1);
		CommonUtilities.AddEventHandler(masterPageEventHandlers, "Html Design", fullName, fullName2, (SPEventReceiverType)10004, 105, (SPEventReceiverSynchronization)1);
		CommonUtilities.AddEventHandler(masterPageEventHandlers, "Html Design", fullName, fullName2, (SPEventReceiverType)5, 106, (SPEventReceiverSynchronization)1);
		CommonUtilities.AddEventHandler(masterPageEventHandlers, "Html Design", fullName, fullName2, (SPEventReceiverType)6, 107, (SPEventReceiverSynchronization)1);
		CommonUtilities.AddEventHandler(masterPageEventHandlers, "Html Design", fullName, fullName2, (SPEventReceiverType)9, 108, (SPEventReceiverSynchronization)1);
		CommonUtilities.AddEventHandler(masterPageEventHandlers, "Html Design", fullName, fullName2, (SPEventReceiverType)1, 109, (SPEventReceiverSynchronization)1);
	}

	internal static void UnRegister(SPWeb rootWeb)
	{
		SPEventReceiverDefinitionCollection masterPageEventHandlers = GetMasterPageEventHandlers(rootWeb);
		CommonUtilities.RemoveEventHandler(masterPageEventHandlers, "Html Design", (SPEventReceiverType)10001);
		CommonUtilities.RemoveEventHandler(masterPageEventHandlers, "Html Design", (SPEventReceiverType)10002);
		CommonUtilities.RemoveEventHandler(masterPageEventHandlers, "Html Design", (SPEventReceiverType)2);
		CommonUtilities.RemoveEventHandler(masterPageEventHandlers, "Html Design", (SPEventReceiverType)3);
		CommonUtilities.RemoveEventHandler(masterPageEventHandlers, "Html Design", (SPEventReceiverType)10004);
		CommonUtilities.RemoveEventHandler(masterPageEventHandlers, "Html Design", (SPEventReceiverType)5);
		CommonUtilities.RemoveEventHandler(masterPageEventHandlers, "Html Design", (SPEventReceiverType)6);
		CommonUtilities.RemoveEventHandler(masterPageEventHandlers, "Html Design", (SPEventReceiverType)9);
		CommonUtilities.RemoveEventHandler(masterPageEventHandlers, "Html Design", (SPEventReceiverType)1);
	}

	internal static bool ShouldProcessCurrentEventAndAcquireLock(string key)
	{
		key = key.ToUpperInvariant();
		lock (EventsLocks)
		{
			object obj = EventsLocks[key];
			if (obj == null)
			{
				EventsLocks[key] = true;
				return true;
			}
		}
		return false;
	}

	internal static void ReleaseDesignHtmlEventLock(string key)
	{
		key = key.ToUpperInvariant();
		lock (EventsLocks)
		{
			EventsLocks[key] = null;
		}
	}

	internal static void RunOnlyIfFirstEvent(SPItemEventProperties properties, Action<SPItemEventProperties, FileWithStatus> action)
	{
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		string eventKey = DesignUtilities.GetEventKey(properties);
		if (string.IsNullOrEmpty(eventKey))
		{
			ULS.SendTraceTag(894795u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "HtmlDesign: Could not determine key, skipping");
			return;
		}
		bool flag = ShouldProcessCurrentEventAndAcquireLock(eventKey);
		ULS.SendTraceTag(659584u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "HtmlDesign:[{3}:{1}] for key[{0}] EventAfterUrl:{2}", eventKey, ((object)((SPEventPropertiesBase)properties).EventType).ToString(), properties.AfterUrl, flag ? "RUNNING" : "SKIPPING");
		if (!flag)
		{
			return;
		}
		try
		{
			if ((properties.AfterUrl == null || !properties.AfterUrl.EndsWith("__DeviceChannelMappings.aspx", StringComparison.OrdinalIgnoreCase)) && properties.ListItem != null)
			{
				FileWithStatus fileWithStatus = DesignUtilities.GetFileWithStatus(properties.Web, properties.ListItem);
				action(properties, fileWithStatus);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2451424u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "HtmlDesign:[Unexpected exception:{1}] for key[{0}] EventAfterUrl:{2} with exception message: {3}", eventKey, ((object)((SPEventPropertiesBase)properties).EventType).ToString(), properties.AfterUrl, ex);
		}
		finally
		{
			ULS.SendTraceTag(659585u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "HtmlDesign:[FINISHED:{1}] for key[{0}] EventAfterUrl:{2}", eventKey, ((object)((SPEventPropertiesBase)properties).EventType).ToString(), properties.AfterUrl);
			ReleaseDesignHtmlEventLock(eventKey);
		}
	}

	public override void ItemAdding(SPItemEventProperties eventProperties)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("HtmlDesign: Item Adding", 1000u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			RunOnlyIfFirstEvent(eventProperties, delegate(SPItemEventProperties properties, FileWithStatus fileWithStatus)
			{
				fileWithStatus.OnItemAdding(properties);
			});
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public override void ItemAdded(SPItemEventProperties eventProperties)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("HtmlDesign: Item Added", 1000u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			RunOnlyIfFirstEvent(eventProperties, delegate(SPItemEventProperties properties, FileWithStatus fileWithStatus)
			{
				fileWithStatus.OnItemAdded(properties);
			});
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public override void ItemUpdating(SPItemEventProperties eventProperties)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("HtmlDesign: Item Updating", 1000u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			RunOnlyIfFirstEvent(eventProperties, delegate(SPItemEventProperties properties, FileWithStatus fileWithStatus)
			{
				fileWithStatus.OnItemUpdating(properties);
			});
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public override void ItemDeleting(SPItemEventProperties eventProperties)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("HtmlDesign: Item Deleting", 500u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			RunOnlyIfFirstEvent(eventProperties, delegate(SPItemEventProperties properties, FileWithStatus fileWithStatus)
			{
				fileWithStatus.OnItemDeleting(properties);
			});
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public override void ItemCheckedIn(SPItemEventProperties eventProperties)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("HtmlDesign: Item Checked In", 500u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			RunOnlyIfFirstEvent(eventProperties, delegate(SPItemEventProperties properties, FileWithStatus fileWithStatus)
			{
				fileWithStatus.OnItemCheckedIn(properties);
			});
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public override void ItemCheckingOut(SPItemEventProperties eventProperties)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("HtmlDesign: Item Checking Out", 500u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			RunOnlyIfFirstEvent(eventProperties, delegate(SPItemEventProperties properties, FileWithStatus fileWithStatus)
			{
				fileWithStatus.OnItemCheckingOut(properties);
			});
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public override void ItemUncheckingOut(SPItemEventProperties eventProperties)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("HtmlDesign: Item Unchecking Out", 500u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			RunOnlyIfFirstEvent(eventProperties, delegate(SPItemEventProperties properties, FileWithStatus fileWithStatus)
			{
				fileWithStatus.OnItemUncheckingOut(properties);
			});
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public override void ItemFileMoving(SPItemEventProperties eventProperties)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("HtmlDesign: Item File Moving", 500u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			RunOnlyIfFirstEvent(eventProperties, delegate(SPItemEventProperties properties, FileWithStatus fileWithStatus)
			{
				fileWithStatus.OnItemFileMoving(properties);
			});
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public override void ItemUpdated(SPItemEventProperties eventProperties)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("HtmlDesign: Item Updated", 1000u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter(1) });
		try
		{
			RunOnlyIfFirstEvent(eventProperties, delegate(SPItemEventProperties properties, FileWithStatus fileWithStatus)
			{
				fileWithStatus.OnItemUpdated(properties);
			});
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
