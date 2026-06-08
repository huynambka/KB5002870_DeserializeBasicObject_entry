using System;
using System.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003401 RID: 13313
	internal class FileManifestRequestProcessor : SyncRequestProcessorBase
	{
		// Token: 0x1700A058 RID: 41048
		// (get) Token: 0x0601F177 RID: 127351 RVA: 0x00AB3431 File Offset: 0x00AB1631
		public override RequestType RequestType
		{
			get
			{
				return RequestType.FileManifest;
			}
		}

		// Token: 0x0601F178 RID: 127352 RVA: 0x00AB3438 File Offset: 0x00AB1638
		protected override SyncResponseContext ProcessSyncRequest()
		{
			ISyncResponseBuilder<FileManifestResult> syncResponseBuilder = new FileManifestReponseBuilder();
			string resourceID = base.RequestValidator.ResourceID;
			SyncResponseContext syncResponseContext;
			try
			{
				SPFile spfile = SPFileSyncObjectHelper.GetSPFile(SPContext.Current.Web, resourceID);
				Stream manifest = SPBITSSession.GetManifest(spfile);
				string etag = spfile.ETag;
				FileManifestResult fileManifestResult = new FileManifestResult(manifest, resourceID, etag);
				syncResponseContext = syncResponseBuilder.BuildResponse(fileManifestResult);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19775756U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "Exception caught for file manifest - ResourceId {0} : {1}", new object[] { resourceID, ex });
				syncResponseContext = syncResponseBuilder.BuildResponse(new FileManifestResult());
			}
			return syncResponseContext;
		}

		// Token: 0x0601F179 RID: 127353 RVA: 0x00AB34E0 File Offset: 0x00AB16E0
		protected override ISyncRequestValidator GetRequestValidator()
		{
			return new FileManifestRequestValidator();
		}
	}
}
