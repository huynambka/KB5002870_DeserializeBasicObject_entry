using System;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Portal.WebControls;

public sealed class AllowFramingOnPrem : WebPart
{
	private static string AllowFramingFlag = "AllowFraming";

	protected override void OnLoad(EventArgs e)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		base.OnLoad(e);
		if (Visible)
		{
			Visible = false;
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("AllowFramingOnPrem webpart", TaggingUtilities.ReserveTag(36984600u), TaggingUtilities.ReserveTag(36984601u), TaggingUtilities.ReserveTag(36984602u), (SPLogType)0);
		if (Context != null)
		{
			Uri urlReferrer = Context.Request.UrlReferrer;
			Uri url = Context.Request.Url;
			Uri uri = SPFarm.Local.AlternateUrlCollections.RebaseUriWithAlternateUri(url, (SPUrlZone?)SPContext.Current.Site.Zone);
			if (!string.Equals(urlReferrer.Host, uri.Host, StringComparison.OrdinalIgnoreCase) || urlReferrer.Port != uri.Port)
			{
				ULS.SendTraceTag(36984603u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "Cross-domain request: referrer {0}:{1} did not match target {2}:{3} (rebased to {4}:{5}), therefore it is a cross domain request.", urlReferrer.Host, urlReferrer.Port, url.Host, url.Port, uri.Host, uri.Port);
				if (IsValidAlternateWebAppHost(urlReferrer))
				{
					string leftPart = urlReferrer.GetLeftPart(UriPartial.Authority);
					Context.Response.AddHeader("X-FRAME-OPTIONS", "ALLOW-FROM " + leftPart);
					Context.Response.AddHeader("Content-Security-Policy", "frame-ancestors 'self' " + urlReferrer.Host.ToString() + ";");
					if (!Context.Items.Contains(AllowFramingFlag))
					{
						Context.Items.Add(AllowFramingFlag, "1");
					}
					sPReliabilityMonitor.Success();
				}
				else
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36984604u), "None of the mysite hosts matches the current hostname");
				}
			}
			else
			{
				ULS.SendTraceTag(36984605u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "Cross-domain request: referrer {0}:{1} matches target {2}:{3} (rebased to {4}:{5}), therefore it is not a cross domain request.", urlReferrer.Host, urlReferrer.Port, url.Host, url.Port, uri.Host, uri.Port);
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36984606u), "Not a cross-domain request, nothing to do here.");
			}
		}
		else
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36984607u), "Page context is null.");
		}
	}

	private bool IsValidAlternateWebAppHost(Uri referrer)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		SPAlternateUrlCollectionManager alternateUrlCollections = SPFarm.Local.AlternateUrlCollections;
		foreach (SPAlternateUrlCollection item in (SPPersistedObjectCollection<SPAlternateUrlCollection>)(object)alternateUrlCollections)
		{
			SPAlternateUrl responseUrl = item.GetResponseUrl((SPUrlZone)0, true);
			SPAlternateUrl responseUrl2 = item.GetResponseUrl(SPContext.Current.Site.Zone, true);
			Uri uri = responseUrl2.Uri;
			if (string.Equals(uri.Host, referrer.Host, StringComparison.OrdinalIgnoreCase) && uri.Port == referrer.Port)
			{
				ULS.SendTraceTag(36984608u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "Alternate WebApp Host validity: referrer {0}:{1} matches webApp {2}:{3} (rebased to {4}:{5}), therefore it is a valid alternate web host.", referrer.Host, referrer.Port, responseUrl.Uri.Host, responseUrl.Uri.Port, uri.Host, uri.Port);
				result = true;
				break;
			}
		}
		return result;
	}
}
