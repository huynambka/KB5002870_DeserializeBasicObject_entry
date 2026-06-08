using System;
using Cobalt;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileStore
{
	// Token: 0x0200112E RID: 4398
	internal class SPRequestExaminer : RequestManipulator
	{
		// Token: 0x0600B08D RID: 45197 RVA: 0x0046FC24 File Offset: 0x0046DE24
		public SPRequestExaminer(RequestProcessor next, ConciseFileInfo conciseFileInfo, SPFile spFile)
			: base(next, true)
		{
			this._conciseFileInfo = conciseFileInfo;
			this._spFile = spFile;
		}

		// Token: 0x0600B08E RID: 45198 RVA: 0x0046FC3C File Offset: 0x0046DE3C
		public override void OnBeforeExecuteRequest(Request request)
		{
			request.ServerDiagnosticOption.Output.CorrelationId = ULS.CorrelationGet().ToString();
			if (this._spFile == null)
			{
				request.SetCompletedWithError(new Error(ErrorValue.Unknown, 0U));
				return;
			}
			if (request is PutChangesRequest && !this._spFile.Exists && !this._spFile.ParentFolder.Exists)
			{
				request.SetCompletedWithError(CobaltUtils.MapHResultToCobaltError(-2147024893, null, null));
			}
		}

		// Token: 0x0600B08F RID: 45199 RVA: 0x0046FCBB File Offset: 0x0046DEBB
		public override void OnAfterExecuteRequest(Request request)
		{
		}

		// Token: 0x0600B090 RID: 45200 RVA: 0x0046FCC0 File Offset: 0x0046DEC0
		protected override void OnAfterExecuteRequestBatch(RequestBatch requestBatch)
		{
			SPUtility.LogFileUsageEventsForRequestBatch(this._spFile, requestBatch);
			SPPerformanceInspector inspector = SPPerformanceInspector.GetInspector(this._spFile.Web.Site.WebApplication);
			if (inspector != null)
			{
				requestBatch.GenericRequestBatchOption.Output.HealthScore = (ulong)((long)inspector.HealthScore);
			}
		}

		// Token: 0x0600B091 RID: 45201 RVA: 0x0046FD10 File Offset: 0x0046DF10
		protected override void GetHowToHandleRequestException(Request request, Exception exception, out RequestProcessor.HowToHandleRequestException howToHandle, out Error requestFailureError)
		{
			howToHandle = RequestProcessor.HowToHandleRequestException.UnexpectedException;
			if (exception is UnauthorizedAccessException)
			{
				ULS.SendTraceTag(24642064U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Request failed with UnauthorizedAccessException: {0}", new object[] { exception.Message });
				requestFailureError = new Error(CobaltUtils.AccessDeniedError((this._spFile != null) ? this._spFile.Web.Site : null, request), 0U);
				return;
			}
			requestFailureError = HostServices.MapExceptionToCobaltError(exception, request);
		}

		// Token: 0x04006541 RID: 25921
		private readonly ConciseFileInfo _conciseFileInfo;

		// Token: 0x04006542 RID: 25922
		private readonly SPFile _spFile;
	}
}
