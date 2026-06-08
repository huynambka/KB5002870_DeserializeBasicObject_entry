using System;
using System.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync;

internal class FileManifestRequestProcessor : SyncRequestProcessorBase
{
	public override RequestType RequestType => RequestType.FileManifest;

	protected override SyncResponseContext ProcessSyncRequest()
	{
		ISyncResponseBuilder<FileManifestResult> syncResponseBuilder = new FileManifestReponseBuilder();
		Stream stream = null;
		string resourceID = base.RequestValidator.ResourceID;
		try
		{
			SPFile sPFile = SPFileSyncObjectHelper.GetSPFile(SPContext.Current.Web, resourceID);
			stream = SPBITSSession.GetManifest(sPFile);
			string eTag = sPFile.ETag;
			FileManifestResult responseData = new FileManifestResult(stream, resourceID, eTag);
			return syncResponseBuilder.BuildResponse(responseData);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19775756u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "Exception caught for file manifest - ResourceId {0} : {1}", resourceID, ex);
			return syncResponseBuilder.BuildResponse(new FileManifestResult());
		}
	}

	protected override ISyncRequestValidator GetRequestValidator()
	{
		return new FileManifestRequestValidator();
	}
}
