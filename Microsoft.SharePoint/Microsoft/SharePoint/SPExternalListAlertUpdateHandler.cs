using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020013B6 RID: 5046
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class SPExternalListAlertUpdateHandler : IAlertUpdateHandler, IAlertDeleteHandler
	{
		// Token: 0x0600C9CF RID: 51663 RVA: 0x0050B844 File Offset: 0x00509A44
		public bool PreUpdate(SPAlert a, SPWeb web, bool newAlert, string properties)
		{
			if (web.CurrentUser == null)
			{
				ULS.SendTraceTag(1454469U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "User does not have permission to perform this operation");
				throw new UnauthorizedAccessException();
			}
			if (web.CurrentUser.ID != a.User.ID)
			{
				ULS.SendTraceTag(1454470U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "Only self subscriptions are allowed. CurrentUser={0} AlertRequestedFor={1}", new object[]
				{
					web.CurrentUser.LoginName,
					a.User.LoginName
				});
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentCulture, "ExternalListAlertsSelfSubscribeOnly", new object[0]));
			}
			SPEventReceiverType eventReceiverType = SPExternalListSubscription.GetEventReceiverType(a.EventType);
			if (eventReceiverType == SPEventReceiverType.InvalidReceiver)
			{
				ULS.SendTraceTag(832965U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "EventType={0} is not supported for external lists. Supported Event Types = Add, Modify, Delete", new object[] { a.EventType.ToString() });
				return false;
			}
			if (!newAlert)
			{
				ULS.SendTraceTag(832966U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Modification of External List Alerts is not supported");
				return false;
			}
			SPEventType[] subscribedEventTypes = SPExternalListAlertUpdateHandler.GetSubscribedEventTypes(a.List);
			if (subscribedEventTypes.Contains(a.EventType))
			{
				ULS.SendTraceTag(832967U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "An user can subscribe only once for an event type in External Lists.");
				return false;
			}
			return newAlert;
		}

		// Token: 0x0600C9D0 RID: 51664 RVA: 0x0050B974 File Offset: 0x00509B74
		public bool PostUpdate(SPAlert alert, SPWeb web, bool newAlert, string properties)
		{
			if (alert.AlertType != SPAlertType.List)
			{
				ULS.SendTraceTag(1454471U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "SPExternalListAlertUpdateHandler is only applicable for External Lists");
				throw new InvalidOperationException("SPExternalListAlertUpdateHandler is only applicable for External Lists");
			}
			SPList list = alert.List;
			if (list == null || !list.HasExternalDataSource)
			{
				ULS.SendTraceTag(1454472U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "SPExternalListAlertUpdateHandler is only applicable for External Lists");
				throw new InvalidOperationException("SPExternalListAlertUpdateHandler is only applicable for External Lists");
			}
			try
			{
				SPEventReceiverType eventReceiverType = SPExternalListSubscription.GetEventReceiverType(alert.EventType);
				SPExternalListSubscription.Subscribe(list, alert.ID, SPExternalListSubscriberType.Alert, eventReceiverType);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(832968U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "External List Subscribe failed with exception" + ex.ToString());
				SPTenantLogUtility.WriteLogEntry(1001, 1, ex.Message);
				throw new SPAlertUpdateException(SPResource.GetString("ExternalListAlertsSubscribeFailed", new object[0]), ex);
			}
			return true;
		}

		// Token: 0x0600C9D1 RID: 51665 RVA: 0x0050BA58 File Offset: 0x00509C58
		public bool PreDelete(SPAlert alert, SPWeb web)
		{
			if (alert.AlertType != SPAlertType.List)
			{
				ULS.SendTraceTag(1454473U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "SPExternalListAlertUpdateHandler is only applicable for External Lists");
				throw new InvalidOperationException("SPExternalListAlertUpdateHandler is only applicable for External Lists");
			}
			SPList list = alert.List;
			if (list == null || !list.HasExternalDataSource)
			{
				ULS.SendTraceTag(1454474U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "SPExternalListAlertUpdateHandler is only applicable for External Lists");
				throw new InvalidOperationException("SPExternalListAlertUpdateHandler is only applicable for External Lists");
			}
			try
			{
				SPExternalListSubscription.Unsubscribe(list, alert.ID, SPExternalListSubscriberType.Alert);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(832969U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "External List Unsubscribe failed with exception" + ex.ToString());
				return false;
			}
			return true;
		}

		// Token: 0x0600C9D2 RID: 51666 RVA: 0x0050BB0C File Offset: 0x00509D0C
		internal static SPEventType[] GetSubscribedEventTypes(SPList externalList)
		{
			if (!externalList.HasExternalDataSource)
			{
				ULS.SendTraceTag(1454475U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "GetSubscribedEventTypes has been called for non external lists");
				throw new InvalidOperationException("This API is supported only for External Lists");
			}
			SPUser currentUser = externalList.ParentWeb.CurrentUser;
			if (currentUser == null)
			{
				ULS.SendTraceTag(1454476U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "User is not authorized to perform this operation.");
				throw new UnauthorizedAccessException();
			}
			List<SPEventType> list = new List<SPEventType>();
			foreach (object obj in currentUser.Alerts)
			{
				SPAlert spalert = (SPAlert)obj;
				if (spalert.AlertType == SPAlertType.List && externalList.ID == spalert.ListID && !list.Contains(spalert.EventType))
				{
					list.Add(spalert.EventType);
				}
			}
			return list.ToArray();
		}
	}
}
