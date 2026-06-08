using System;
using Microsoft.Office.ConversionServices.Local;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Word.Server;
using Microsoft.SharePoint;

namespace Microsoft.Office.ConversionServices.Service;

internal interface IConversionUser
{
	ULSCatBase LogCategory { get; }

	void OnDownloadFailed(LocalConversionItem request, Result messageId, Exception exc, SPException spExc);

	void RegisterItem(bool isStream, LocalConversionItem convertRequest, Guid? partitionId);

	Result? BeginProcessRequest(LocalConversionItem convertRequest);

	void UpdateFailedItem(Ucid ucid, Result messageId, bool allowMoreAttempts);

	void UpdateItem(Result? resultCode, LocalConversionItem request);

	void SetWaitHandle(Ucid ucid);

	Result? UploadOutputFile(LocalConversionItem request);

	void CleanupRequestTempDirectory(LocalConversionItem request, bool noLogging);
}
