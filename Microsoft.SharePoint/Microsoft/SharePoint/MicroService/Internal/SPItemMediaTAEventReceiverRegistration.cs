using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MicroService.Internal
{
	// Token: 0x02001D0A RID: 7434
	internal static class SPItemMediaTAEventReceiverRegistration
	{
		// Token: 0x06012618 RID: 75288 RVA: 0x0070DE04 File Offset: 0x0070C004
		public static void EnsureEventReceiver(SPList list)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPItemMediaTAEventReceiverRegistration_EnsureEventReceiver", TaggingUtilities.ReserveTag(20714700U), TaggingUtilities.ReserveTag(20714701U), TaggingUtilities.ReserveTag(20714702U), SPLogType.Diagnostic, null))
			{
				if (list == null)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20714703U), "SPList is null", null);
					throw new ArgumentNullException("list");
				}
				try
				{
					Type typeFromHandle = typeof(SPItemMediaTAEventReceiver);
					string fullName = typeFromHandle.FullName;
					string fullName2 = typeFromHandle.Assembly.FullName;
					foreach (object obj in Enum.GetValues(typeof(SPItemMediaTAEventReceiverRegistration.SupportedMeTAEvents)))
					{
						SPItemMediaTAEventReceiverRegistration.SupportedMeTAEvents supportedMeTAEvents = (SPItemMediaTAEventReceiverRegistration.SupportedMeTAEvents)obj;
						SPListUtility.EnsureEventReceiver(list.EventReceivers, (SPEventReceiverType)supportedMeTAEvents, fullName2, fullName);
					}
					spreliabilityMonitor.Success(null);
				}
				catch (Exception ex)
				{
					string text = string.Format(CultureInfo.InvariantCulture, "SPItemMediaTAEventReceiverRegistration.EnsureEventReceiver threw an exception: {0}", new object[] { ex });
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					ULS.SendTraceTag(20714704U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, text);
					throw;
				}
			}
		}

		// Token: 0x06012619 RID: 75289 RVA: 0x0070DF54 File Offset: 0x0070C154
		public static void UnregisterEventReceiver(SPList list)
		{
			if (list == null)
			{
				throw new ArgumentNullException("list");
			}
			try
			{
				ULS.SendTraceTag(20714705U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Medium, "SPItemMediaTAEventReceiverRegistration.UnregisterEventReceiver Started");
				List<SPEventReceiverDefinition> list2 = new List<SPEventReceiverDefinition>();
				string fullName = typeof(SPItemMediaTAEventReceiver).FullName;
				foreach (object obj in list.EventReceivers)
				{
					SPEventReceiverDefinition speventReceiverDefinition = (SPEventReceiverDefinition)obj;
					if (speventReceiverDefinition.Class == fullName)
					{
						list2.Add(speventReceiverDefinition);
					}
				}
				foreach (SPEventReceiverDefinition speventReceiverDefinition2 in list2)
				{
					speventReceiverDefinition2.Delete();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20714706U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "SPItemMediaTAEventReceiverRegistration_UnregisterEventReceiver failed: {0}", new object[] { ex });
				throw;
			}
		}

		// Token: 0x0601261A RID: 75290 RVA: 0x0070E074 File Offset: 0x0070C274
		public static bool AllowMediaTAEventReceiver(SPList list)
		{
			if (list == null)
			{
				throw new ArgumentNullException("list");
			}
			string rootFolderUrl = list.RootFolderUrl;
			ULS.SendTraceTag(20714707U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Medium, "SPItemMediaTAEventReceiver_AllowMediaTAEventReceiver: the list template type for list [{0}]: {1}", new object[]
			{
				rootFolderUrl,
				list.ServerTemplate.Type
			});
			SPListTemplateType type = list.ServerTemplate.Type;
			return type == SPListTemplateType.DocumentLibrary || type == SPListTemplateType.MySiteDocumentLibrary;
		}

		// Token: 0x02001D0B RID: 7435
		private enum SupportedMeTAEvents
		{
			// Token: 0x0400C1CD RID: 49613
			ItemAdded = 10001,
			// Token: 0x0400C1CE RID: 49614
			ItemUpdated
		}
	}
}
