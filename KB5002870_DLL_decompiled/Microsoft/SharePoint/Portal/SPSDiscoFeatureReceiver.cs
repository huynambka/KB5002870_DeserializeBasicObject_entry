using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class SPSDiscoFeatureReceiver : SPFeatureReceiver
{
	private const string SPSDiscoPage = "spsdisco.aspx";

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(943140983u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Medium, "ENTER -- SPSDiscoFeatureReceiver::FeatureActivated");
		try
		{
			SPWebService contentService = SPWebService.ContentService;
			ULS.SendTraceTag(943140984u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Medium, "Got SPWebService.ContentService");
			if ((SPPersistedObject)(object)contentService == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(943140985u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Unexpected, "SPWebService.ContentService is null");
				throw new ArgumentNullException("SPWebService.ContentService");
			}
			contentService.DiscoPage = "spsdisco.aspx";
			ULS.SendTraceTag(943140986u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Medium, "Starting update...");
			((SPPersistedObject)SPWebService.ContentService).Update();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(943141217u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Medium, "SPSDiscoFeatureReceiver::FeatureActivated failed: {0}", ex);
			throw;
		}
		ULS.SendTraceTag(943141218u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Medium, "EXIT -- SPSDiscoFeatureReceiver::FeatureActivated");
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(943141219u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Medium, "ENTER -- SPSDiscoFeatureReceiver::FeatureDeactivating");
		try
		{
			SPWebService contentService = SPWebService.ContentService;
			ULS.SendTraceTag(943141220u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Medium, "Got SPWebService.ContentService");
			if (string.Compare(contentService.DiscoPage, "spsdisco.aspx", StringComparison.OrdinalIgnoreCase) == 0)
			{
				if ((SPPersistedObject)(object)contentService == (SPPersistedObject)null)
				{
					ULS.SendTraceTag(943141221u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Unexpected, "SPWebService.ContentService is null");
					throw new ArgumentNullException("SPWebService.ContentService");
				}
				contentService.DiscoPage = "spdisco.aspx";
				ULS.SendTraceTag(943141222u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Medium, "Starting update...");
				((SPPersistedObject)SPWebService.ContentService).Update();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(943141223u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Medium, "SPSDiscoFeatureReceiver::FeatureDeactivating failed: {0}", ex);
			throw;
		}
		ULS.SendTraceTag(943141224u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Medium, "EXIT -- SPSDiscoFeatureReceiver::FeatureDeactivating");
	}
}
