using System;
using Cobalt;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003402 RID: 13314
	internal class CollabVectorClockRequestProcessor : SyncRequestProcessorBase
	{
		// Token: 0x1700A059 RID: 41049
		// (get) Token: 0x0601F17B RID: 127355 RVA: 0x00AB34EF File Offset: 0x00AB16EF
		public override RequestType RequestType
		{
			get
			{
				return RequestType.CollabVectorClock;
			}
		}

		// Token: 0x0601F17C RID: 127356 RVA: 0x00AB34F4 File Offset: 0x00AB16F4
		protected override SyncResponseContext ProcessSyncRequest()
		{
			CollabVectorClockReponseBuilder collabVectorClockReponseBuilder = new CollabVectorClockReponseBuilder();
			string resourceID = base.RequestValidator.ResourceID;
			SyncResponseContext syncResponseContext;
			try
			{
				SPFile spfile = SPFileSyncObjectHelper.GetSPFile(SPContext.Current.Web, resourceID);
				string text;
				using (DisposalEscrow disposalEscrow = new DisposalEscrow())
				{
					RequestBatch requestBatch = new RequestBatch();
					requestBatch.UserAgent = UserAgent.NotSpecified;
					GetCollabVectorClockRequest getCollabVectorClockRequest = requestBatch.CreateRequest<GetCollabVectorClockRequest>();
					getCollabVectorClockRequest.Input = new GetCollabVectorClockRequest.InputType();
					SPUtility.ExecuteCobaltRequestBatch(requestBatch, disposalEscrow, spfile, null, null, null);
					requestBatch.ThrowIfAnyError();
					CollabVectorClock collabVectorClock = getCollabVectorClockRequest.Output.CollabVectorClock;
					text = collabVectorClock.SerializeToBase64();
				}
				SyncRecord syncRecord = new SyncRecord(spfile.Item, SyncViews.GetSyncView(SyncView.SkyDriveSync), true, null);
				CollabVectorClockResult collabVectorClockResult = new CollabVectorClockResult(text, syncRecord);
				syncResponseContext = collabVectorClockReponseBuilder.BuildResponse(collabVectorClockResult);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(21571289U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "Exception caught for vector clock request - ResourceId {0} : {1}", new object[] { resourceID, ex });
				syncResponseContext = collabVectorClockReponseBuilder.BuildResponse(new CollabVectorClockResult(null, null));
			}
			return syncResponseContext;
		}

		// Token: 0x0601F17D RID: 127357 RVA: 0x00AB361C File Offset: 0x00AB181C
		protected override ISyncRequestValidator GetRequestValidator()
		{
			return new CollabVectorClockRequestValidator();
		}
	}
}
