using System;
using Cobalt;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync;

internal class CollabVectorClockRequestProcessor : SyncRequestProcessorBase
{
	public override RequestType RequestType => RequestType.CollabVectorClock;

	protected override SyncResponseContext ProcessSyncRequest()
	{
		CollabVectorClockReponseBuilder collabVectorClockReponseBuilder = new CollabVectorClockReponseBuilder();
		string resourceID = base.RequestValidator.ResourceID;
		try
		{
			SPFile sPFile = SPFileSyncObjectHelper.GetSPFile(SPContext.Current.Web, resourceID);
			string collabVectorClock2;
			using (DisposalEscrow disposalEscrow = new DisposalEscrow())
			{
				RequestBatch requestBatch = new RequestBatch();
				requestBatch.UserAgent = UserAgent.NotSpecified;
				GetCollabVectorClockRequest getCollabVectorClockRequest = requestBatch.CreateRequest<GetCollabVectorClockRequest>();
				getCollabVectorClockRequest.Input = new GetCollabVectorClockRequest.InputType();
				SPUtility.ExecuteCobaltRequestBatch(requestBatch, disposalEscrow, sPFile);
				requestBatch.ThrowIfAnyError();
				CollabVectorClock collabVectorClock = getCollabVectorClockRequest.Output.CollabVectorClock;
				collabVectorClock2 = collabVectorClock.SerializeToBase64();
			}
			SyncRecord syncRecord = new SyncRecord(sPFile.Item, SyncViews.GetSyncView(SyncView.SkyDriveSync), recalcHashIfRequired: true);
			CollabVectorClockResult responseData = new CollabVectorClockResult(collabVectorClock2, syncRecord);
			return collabVectorClockReponseBuilder.BuildResponse(responseData);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(21571289u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "Exception caught for vector clock request - ResourceId {0} : {1}", resourceID, ex);
			return collabVectorClockReponseBuilder.BuildResponse(new CollabVectorClockResult(null, null));
		}
	}

	protected override ISyncRequestValidator GetRequestValidator()
	{
		return new CollabVectorClockRequestValidator();
	}
}
