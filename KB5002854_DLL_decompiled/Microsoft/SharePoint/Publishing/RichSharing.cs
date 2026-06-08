using System;
using System.Collections.Generic;
using System.Net;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.ReliabilityMonitoring;
using Microsoft.SharePoint.SoapServer;

namespace Microsoft.SharePoint.Publishing;

[ClientCallableType(Name = "RichSharing", ServerTypeId = "{8505b9a3-ad00-4f95-bb10-8ce96f2090f6}", IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal class RichSharing
{
	[ClientCallableMethod(IsBeta = true)]
	public RichSharing()
	{
	}

	[ClientCallableMethod(Name = "SharePageByEmail", OperationType = OperationType.Default, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	public void SharePageByEmail([ClientCallableParameter(Name = "url", RESTfulParameterSource = RESTfulParameterSource.Path)] string url, [ClientCallableParameter(Name = "message", RESTfulParameterSource = RESTfulParameterSource.Path)] string message, [ClientCallableParameter(Name = "recipientEmails", RESTfulParameterSource = RESTfulParameterSource.Body)] string[] recipientEmails)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WexSPPagesSharePageByEmail))
		{
			ULS.SendTraceTag(22598814u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Flight:WexSPPagesSharePageByEmail was closed");
			throw new SPExperimentalFeatureException();
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("RichSharing.SharePageByEmail", TaggingUtilities.ReserveTag(22598815u), TaggingUtilities.ReserveTag(22598816u), TaggingUtilities.ReserveTag(22598817u), (SPLogType)0);
		try
		{
			if (recipientEmails == null || recipientEmails.Length == 0)
			{
				throw new ArgumentException(Resources.GetString("SharePageByEmailParamsError"));
			}
			SharePageNotificationHelper.SendPageToNotification(url, message, new List<string>(recipientEmails));
			sPReliabilityMonitor.Success();
		}
		catch (WebException ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22598818u), $"SharePageByEmail Unexpected network failure. WebException: {ex.Message}");
			throw;
		}
		catch (Exception ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22598819u), $"SharePageByEmail Unexpected failure. Exception: {ex2.Message}");
			throw;
		}
	}

	[ClientCallableMethod(Name = "ShareSiteByEmail", OperationType = OperationType.Default, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	public void ShareSiteByEmail([ClientCallableParameter(Name = "siteSharingEmailContext", RESTfulParameterSource = RESTfulParameterSource.Path)] SiteSharingEmailContext siteSharingEmailContext, [ClientCallableParameter(Name = "recipientEmails", RESTfulParameterSource = RESTfulParameterSource.Body)] string[] recipientEmails)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WexSPPagesSharePageByEmail))
		{
			ULS.SendTraceTag(23381658u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Flight:WexSPPagesSharePageByEmail was closed");
			throw new SPExperimentalFeatureException();
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("RichSharing.SharePageByEmail", TaggingUtilities.ReserveTag(23381659u), TaggingUtilities.ReserveTag(23381660u), TaggingUtilities.ReserveTag(23381661u), (SPLogType)0);
		try
		{
			bool isSiteBeingshared = true;
			if (recipientEmails == null || recipientEmails.Length == 0)
			{
				throw new ArgumentException(Resources.GetString("SharePageByEmailParamsError"));
			}
			SharePageNotificationHelper.SendPageToNotification(siteSharingEmailContext.Url, siteSharingEmailContext.Message, new List<string>(recipientEmails), siteSharingEmailContext.CustomTitle, siteSharingEmailContext.CustomDescription, isSiteBeingshared);
			sPReliabilityMonitor.Success();
		}
		catch (WebException ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23381662u), $"SharePageByEmail Unexpected network failure. WebException: {ex.Message}");
			throw;
		}
		catch (Exception ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23381663u), $"SharePageByEmail Unexpected failure. Exception: {ex2.Message}");
			throw;
		}
	}
}
