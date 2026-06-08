using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPExternalListAlertUpdateHandler : IAlertUpdateHandler, IAlertDeleteHandler
{
	public bool PreUpdate(SPAlert a, SPWeb web, bool newAlert, string properties)
	{
		if (web.CurrentUser == null)
		{
			ULS.SendTraceTag(1454469u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "User does not have permission to perform this operation");
			throw new UnauthorizedAccessException();
		}
		if (web.CurrentUser.ID != a.User.ID)
		{
			ULS.SendTraceTag(1454470u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "Only self subscriptions are allowed. CurrentUser={0} AlertRequestedFor={1}", web.CurrentUser.LoginName, a.User.LoginName);
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentCulture, "ExternalListAlertsSelfSubscribeOnly"));
		}
		SPEventReceiverType eventReceiverType = SPExternalListSubscription.GetEventReceiverType(a.EventType);
		if (eventReceiverType == SPEventReceiverType.InvalidReceiver)
		{
			ULS.SendTraceTag(832965u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "EventType={0} is not supported for external lists. Supported Event Types = Add, Modify, Delete", a.EventType.ToString());
			return false;
		}
		if (!newAlert)
		{
			ULS.SendTraceTag(832966u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Modification of External List Alerts is not supported");
			return false;
		}
		SPEventType[] subscribedEventTypes = GetSubscribedEventTypes(a.List);
		if (subscribedEventTypes.Contains(a.EventType))
		{
			ULS.SendTraceTag(832967u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "An user can subscribe only once for an event type in External Lists.");
			return false;
		}
		return newAlert;
	}

	public bool PostUpdate(SPAlert alert, SPWeb web, bool newAlert, string properties)
	{
		if (alert.AlertType != SPAlertType.List)
		{
			ULS.SendTraceTag(1454471u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "SPExternalListAlertUpdateHandler is only applicable for External Lists");
			throw new InvalidOperationException("SPExternalListAlertUpdateHandler is only applicable for External Lists");
		}
		SPList list = alert.List;
		if (list == null || !list.HasExternalDataSource)
		{
			ULS.SendTraceTag(1454472u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "SPExternalListAlertUpdateHandler is only applicable for External Lists");
			throw new InvalidOperationException("SPExternalListAlertUpdateHandler is only applicable for External Lists");
		}
		try
		{
			SPEventReceiverType eventReceiverType = SPExternalListSubscription.GetEventReceiverType(alert.EventType);
			SPExternalListSubscription.Subscribe(list, alert.ID, SPExternalListSubscriberType.Alert, eventReceiverType);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(832968u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "External List Subscribe failed with exception" + ex.ToString());
			SPTenantLogUtility.WriteLogEntry(1001, 1, ex.Message);
			throw new SPAlertUpdateException(SPResource.GetString("ExternalListAlertsSubscribeFailed"), ex);
		}
		return true;
	}

	public bool PreDelete(SPAlert alert, SPWeb web)
	{
		if (alert.AlertType != SPAlertType.List)
		{
			ULS.SendTraceTag(1454473u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "SPExternalListAlertUpdateHandler is only applicable for External Lists");
			throw new InvalidOperationException("SPExternalListAlertUpdateHandler is only applicable for External Lists");
		}
		SPList list = alert.List;
		if (list == null || !list.HasExternalDataSource)
		{
			ULS.SendTraceTag(1454474u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "SPExternalListAlertUpdateHandler is only applicable for External Lists");
			throw new InvalidOperationException("SPExternalListAlertUpdateHandler is only applicable for External Lists");
		}
		try
		{
			SPExternalListSubscription.Unsubscribe(list, alert.ID, SPExternalListSubscriberType.Alert);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(832969u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "External List Unsubscribe failed with exception" + ex.ToString());
			return false;
		}
		return true;
	}

	internal static SPEventType[] GetSubscribedEventTypes(SPList externalList)
	{
		if (!externalList.HasExternalDataSource)
		{
			ULS.SendTraceTag(1454475u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "GetSubscribedEventTypes has been called for non external lists");
			throw new InvalidOperationException("This API is supported only for External Lists");
		}
		SPUser currentUser = externalList.ParentWeb.CurrentUser;
		if (currentUser == null)
		{
			ULS.SendTraceTag(1454476u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "User is not authorized to perform this operation.");
			throw new UnauthorizedAccessException();
		}
		List<SPEventType> list = new List<SPEventType>();
		foreach (SPAlert alert in currentUser.Alerts)
		{
			if (alert.AlertType == SPAlertType.List && externalList.ID == alert.ListID && !list.Contains(alert.EventType))
			{
				list.Add(alert.EventType);
			}
		}
		return list.ToArray();
	}
}
