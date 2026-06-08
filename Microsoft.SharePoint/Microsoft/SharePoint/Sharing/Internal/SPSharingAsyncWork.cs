using System;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Sharing.Internal
{
	// Token: 0x02001EB4 RID: 7860
	internal class SPSharingAsyncWork
	{
		// Token: 0x06013746 RID: 79686 RVA: 0x0077E38C File Offset: 0x0077C58C
		internal SPSharingAsyncWork(SPListItem item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			this._listItemId = item.ID;
			this._listId = item.ParentList.ID;
			this._webId = item.Web.ID;
			this._siteId = item.Web.Site.ID;
		}

		// Token: 0x17005E70 RID: 24176
		// (get) Token: 0x06013747 RID: 79687 RVA: 0x0077E424 File Offset: 0x0077C624
		// (set) Token: 0x06013748 RID: 79688 RVA: 0x0077E42C File Offset: 0x0077C62C
		internal SPSharedWithTask SharedWithTask { private get; set; }

		// Token: 0x06013749 RID: 79689 RVA: 0x0077E444 File Offset: 0x0077C644
		internal bool QueueBackgroundWork()
		{
			if (this._siteId == Guid.Empty || this._webId == Guid.Empty || this._listId == Guid.Empty || this._listItemId < 0)
			{
				ULS.SendTraceTag(25514977U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Incomplete parameters: SiteId={0}, WebId={1}, ListId={2}, ListItemId={3}.", new object[] { this._siteId, this._webId, this._listId, this._listItemId });
				throw new InvalidOperationException("Incomplete parameters.");
			}
			if (this.SharedWithTask == null || !this.SharedWithTask.HasWorkToDo)
			{
				ULS.SendTraceTag(25514978U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SharedWithTask is null or has no work to do. No work was queued.");
				return false;
			}
			SPUserToken spuserToken = null;
			if (SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.CurrentUser != null)
			{
				spuserToken = SPContext.Current.Web.CurrentUser.UserToken;
			}
			if (spuserToken == null)
			{
				ULS.SendTraceTag(25514979U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "No context user token. ");
				throw new InvalidOperationException("No context user found.");
			}
			return SPThreadPool.QueueUserWorkItemWithCurrentDiagnosticsState(new SPThreadPool.QueueAsyncWorkItemWithUserTokenDelegate(SPThreadPool.UnsafeQueueUserWorkItemWithUserToken), delegate(object state)
			{
				((SPSharingAsyncWork)state).DoWork();
			}, this, spuserToken);
		}

		// Token: 0x0601374A RID: 79690 RVA: 0x0077E5B0 File Offset: 0x0077C7B0
		private void DoWork()
		{
			try
			{
				ULS.SendTraceTag(25515008U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Starting SPSharingAsyncWork.DoWork in background thread. Original ULS CorrelationID={0}", new object[] { this._correlationId });
				if (HttpContext.Current != null)
				{
					ULS.SendTraceTag(25515009U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingAsyncWork.DoWork:  HttpContext.Current is not null, setting it to null.");
					HttpContext.Current = null;
				}
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPSharingAsyncWork.DoWork", TaggingUtilities.ReserveTag(25515010U), TaggingUtilities.ReserveTag(25515011U), TaggingUtilities.ReserveTag(25515012U), SPComponentId.Sharing, SPFeatureId.Sharing_AsyncWork, SPOperationId.Sharing_AsyncWork_DoWork, SPLogType.Engagement, null))
				{
					bool flag = true;
					using (SPSite spsite = new SPSite(this._siteId))
					{
						SPWeb spweb = spsite.OpenWeb(this._webId);
						SPListItem itemById = spweb.Lists[this._listId].GetItemById(this._listItemId);
						if (this.SharedWithTask != null && this.SharedWithTask.HasWorkToDo && !this.SharedWithTask.Run(spweb, itemById))
						{
							flag = false;
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(25515013U), "SharedWithTask.Run returned false.", null);
						}
					}
					if (flag)
					{
						spreliabilityMonitor.Success(null);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(25515014U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingAsyncWork.DoWork throwed an exception: {0}.", new object[] { ex });
			}
		}

		// Token: 0x0400CAF1 RID: 51953
		private readonly Guid _siteId = Guid.Empty;

		// Token: 0x0400CAF2 RID: 51954
		private readonly Guid _webId = Guid.Empty;

		// Token: 0x0400CAF3 RID: 51955
		private readonly Guid _listId = Guid.Empty;

		// Token: 0x0400CAF4 RID: 51956
		private readonly int _listItemId = -1;

		// Token: 0x0400CAF5 RID: 51957
		private readonly Guid _correlationId = ULS.CorrelationGet();
	}
}
