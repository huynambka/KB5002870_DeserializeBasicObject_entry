using System;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Sharing.Internal;

internal class SPSharingAsyncWork
{
	private readonly Guid _siteId = Guid.Empty;

	private readonly Guid _webId = Guid.Empty;

	private readonly Guid _listId = Guid.Empty;

	private readonly int _listItemId = -1;

	private readonly Guid _correlationId = ULS.CorrelationGet();

	internal SPSharedWithTask SharedWithTask { private get; set; }

	internal SPSharingAsyncWork(SPListItem item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		_listItemId = item.ID;
		_listId = item.ParentList.ID;
		_webId = item.Web.ID;
		_siteId = item.Web.Site.ID;
	}

	internal bool QueueBackgroundWork()
	{
		if (_siteId == Guid.Empty || _webId == Guid.Empty || _listId == Guid.Empty || _listItemId < 0)
		{
			ULS.SendTraceTag(25514977u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Incomplete parameters: SiteId={0}, WebId={1}, ListId={2}, ListItemId={3}.", _siteId, _webId, _listId, _listItemId);
			throw new InvalidOperationException("Incomplete parameters.");
		}
		if (SharedWithTask == null || !SharedWithTask.HasWorkToDo)
		{
			ULS.SendTraceTag(25514978u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SharedWithTask is null or has no work to do. No work was queued.");
			return false;
		}
		SPUserToken sPUserToken = null;
		if (SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.CurrentUser != null)
		{
			sPUserToken = SPContext.Current.Web.CurrentUser.UserToken;
		}
		if (sPUserToken == null)
		{
			ULS.SendTraceTag(25514979u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "No context user token. ");
			throw new InvalidOperationException("No context user found.");
		}
		return SPThreadPool.QueueUserWorkItemWithCurrentDiagnosticsState(SPThreadPool.UnsafeQueueUserWorkItemWithUserToken, delegate(object state)
		{
			((SPSharingAsyncWork)state).DoWork();
		}, this, sPUserToken);
	}

	private void DoWork()
	{
		try
		{
			ULS.SendTraceTag(25515008u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Starting SPSharingAsyncWork.DoWork in background thread. Original ULS CorrelationID={0}", _correlationId);
			if (HttpContext.Current != null)
			{
				ULS.SendTraceTag(25515009u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingAsyncWork.DoWork:  HttpContext.Current is not null, setting it to null.");
				HttpContext.Current = null;
			}
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPSharingAsyncWork.DoWork", TaggingUtilities.ReserveTag(25515010u), TaggingUtilities.ReserveTag(25515011u), TaggingUtilities.ReserveTag(25515012u), SPComponentId.Sharing, SPFeatureId.Sharing_AsyncWork, SPOperationId.Sharing_AsyncWork_DoWork);
			bool flag = true;
			using (SPSite sPSite = new SPSite(_siteId))
			{
				SPWeb sPWeb = sPSite.OpenWeb(_webId);
				SPListItem itemById = sPWeb.Lists[_listId].GetItemById(_listItemId);
				if (SharedWithTask != null && SharedWithTask.HasWorkToDo && !SharedWithTask.Run(sPWeb, itemById))
				{
					flag = false;
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(25515013u), "SharedWithTask.Run returned false.");
				}
			}
			if (flag)
			{
				sPReliabilityMonitor.Success();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(25515014u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingAsyncWork.DoWork throwed an exception: {0}.", ex);
		}
	}
}
