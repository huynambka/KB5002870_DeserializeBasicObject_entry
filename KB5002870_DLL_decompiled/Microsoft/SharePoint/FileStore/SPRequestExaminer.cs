using System;
using Cobalt;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileStore;

internal class SPRequestExaminer : RequestManipulator
{
	private readonly ConciseFileInfo _conciseFileInfo;

	private readonly SPFile _spFile;

	public SPRequestExaminer(RequestProcessor next, ConciseFileInfo conciseFileInfo, SPFile spFile)
		: base(next)
	{
		_conciseFileInfo = conciseFileInfo;
		_spFile = spFile;
	}

	public override void OnBeforeExecuteRequest(Request request)
	{
		request.ServerDiagnosticOption.Output.CorrelationId = ULS.CorrelationGet().ToString();
		if (_spFile == null)
		{
			request.SetCompletedWithError(new Error(ErrorValue.Unknown));
		}
		else if (request is PutChangesRequest && !_spFile.Exists && !_spFile.ParentFolder.Exists)
		{
			request.SetCompletedWithError(CobaltUtils.MapHResultToCobaltError(-2147024893));
		}
	}

	public override void OnAfterExecuteRequest(Request request)
	{
	}

	protected override void OnAfterExecuteRequestBatch(RequestBatch requestBatch)
	{
		SPUtility.LogFileUsageEventsForRequestBatch(_spFile, requestBatch);
		SPPerformanceInspector inspector = SPPerformanceInspector.GetInspector(_spFile.Web.Site.WebApplication);
		if (inspector != null)
		{
			requestBatch.GenericRequestBatchOption.Output.HealthScore = (ulong)inspector.HealthScore;
		}
	}

	protected override void GetHowToHandleRequestException(Request request, Exception exception, out HowToHandleRequestException howToHandle, out Error requestFailureError)
	{
		howToHandle = HowToHandleRequestException.UnexpectedException;
		if (exception is UnauthorizedAccessException)
		{
			ULS.SendTraceTag(24642064u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Request failed with UnauthorizedAccessException: {0}", exception.Message);
			requestFailureError = new Error(CobaltUtils.AccessDeniedError((_spFile != null) ? _spFile.Web.Site : null, request));
		}
		else
		{
			requestFailureError = HostServices.MapExceptionToCobaltError(exception, request);
		}
	}
}
