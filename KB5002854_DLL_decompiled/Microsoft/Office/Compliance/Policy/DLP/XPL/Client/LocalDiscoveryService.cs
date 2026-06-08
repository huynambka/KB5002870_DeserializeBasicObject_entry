using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.Ceres.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Compliance.Policy.DLP.XPL.Client;

internal class LocalDiscoveryService : IDiscoveryService
{
	private static readonly string LogCategory = ((object)ULSCat.msoulscat_SEARCH_DataLossPrevention).ToString();

	private IClientLoggingService ULS;

	internal LocalDiscoveryService(IClientLoggingService loggingService)
	{
		ULS = loggingService;
	}

	public Uri GetServiceInstance(object context, Guid transactionId, string applicationId, int apiVersion)
	{
		ULS.SendTraceTag(17949702u, LogCategory, TraceEventType.Information, "GetServiceInstance: start transaction {0}", transactionId);
		return GetFrontEndUri();
	}

	public async Task<Uri> GetServiceInstanceAsync(object context, Guid transactionId, string applicationId, int apiVersion)
	{
		ULS.SendTraceTag(17949703u, LogCategory, TraceEventType.Information, "GetServiceInstance: start transaction {0}", transactionId);
		Task<Uri> task = Task.Run(() => GetFrontEndUri());
		return await task.ConfigureAwait(continueOnCapturedContext: false);
	}

	private Uri GetFrontEndUri()
	{
		SPComplianceSettings child = ((SPPersistedObject)SPWebService.ContentService).GetChild<SPComplianceSettings>();
		if ((SPPersistedObject)(object)child == (SPPersistedObject)null)
		{
			throw new DLPExpressLaneInvalidArgumentException("SearchComplianceSettings object is null");
		}
		Uri dlpExpressLaneFrontEndUri = child.DlpExpressLaneFrontEndUri;
		if (dlpExpressLaneFrontEndUri == null)
		{
			throw new DLPExpressLaneInvalidArgumentException("DlpExpressLaneFrontEndUri is null");
		}
		return dlpExpressLaneFrontEndUri;
	}
}
