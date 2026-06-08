using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MicroService.Internal;

internal static class SPItemMediaTAEventReceiverRegistration
{
	private enum SupportedMeTAEvents
	{
		ItemAdded = 10001,
		ItemUpdated
	}

	public static void EnsureEventReceiver(SPList list)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPItemMediaTAEventReceiverRegistration_EnsureEventReceiver", TaggingUtilities.ReserveTag(20714700u), TaggingUtilities.ReserveTag(20714701u), TaggingUtilities.ReserveTag(20714702u), SPLogType.Diagnostic);
		if (list == null)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20714703u), "SPList is null");
			throw new ArgumentNullException("list");
		}
		try
		{
			Type typeFromHandle = typeof(SPItemMediaTAEventReceiver);
			string fullName = typeFromHandle.FullName;
			string fullName2 = typeFromHandle.Assembly.FullName;
			foreach (SupportedMeTAEvents value in Enum.GetValues(typeof(SupportedMeTAEvents)))
			{
				SPListUtility.EnsureEventReceiver(list.EventReceivers, (SPEventReceiverType)value, fullName2, fullName);
			}
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			string output = string.Format(CultureInfo.InvariantCulture, "SPItemMediaTAEventReceiverRegistration.EnsureEventReceiver threw an exception: {0}", new object[1] { ex });
			sPReliabilityMonitor.UnexpectedFailure(ex);
			ULS.SendTraceTag(20714704u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, output);
			throw;
		}
	}

	public static void UnregisterEventReceiver(SPList list)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		try
		{
			ULS.SendTraceTag(20714705u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Medium, "SPItemMediaTAEventReceiverRegistration.UnregisterEventReceiver Started");
			List<SPEventReceiverDefinition> list2 = new List<SPEventReceiverDefinition>();
			string fullName = typeof(SPItemMediaTAEventReceiver).FullName;
			foreach (SPEventReceiverDefinition eventReceiver in list.EventReceivers)
			{
				if (eventReceiver.Class == fullName)
				{
					list2.Add(eventReceiver);
				}
			}
			foreach (SPEventReceiverDefinition item in list2)
			{
				item.Delete();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20714706u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "SPItemMediaTAEventReceiverRegistration_UnregisterEventReceiver failed: {0}", ex);
			throw;
		}
	}

	public static bool AllowMediaTAEventReceiver(SPList list)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		string rootFolderUrl = list.RootFolderUrl;
		ULS.SendTraceTag(20714707u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Medium, "SPItemMediaTAEventReceiver_AllowMediaTAEventReceiver: the list template type for list [{0}]: {1}", rootFolderUrl, list.ServerTemplate.Type);
		SPListTemplateType type = list.ServerTemplate.Type;
		if (type != SPListTemplateType.DocumentLibrary)
		{
			return type == SPListTemplateType.MySiteDocumentLibrary;
		}
		return true;
	}
}
