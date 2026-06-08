using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Dispatcher;
using System.Web;
using Microsoft.PerformancePoint.Scorecards.ServerCommon;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.PerformancePoint.Scorecards;

internal class BIMonitoringMessageInspector : IClientMessageInspector
{
	public const string HeaderNameSpace = "PPSMA";

	public const string HeaderWebSiteId = "WebSiteId";

	public const string HeaderWebSiteUrl = "WebSiteAbsoluteUrl";

	public const string HeaderWebAppZone = "WebAppZone";

	public const string HeaderCallerRequestId = "CallerRequestId";

	public const string HeaderUserAgentString = "UserAgentString";

	public const string HeaderCompatibilityLevel = "CompatibilityLevel";

	public void AfterReceiveReply(ref Message reply, object correlationState)
	{
	}

	public object BeforeSendRequest(ref Message request, IClientChannel channel)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		Guid siteCollectionID = ServerUrl.GetSiteCollectionID();
		if (siteCollectionID != Guid.Empty)
		{
			string value = siteCollectionID.ToString();
			request.Headers.Add(MessageHeader.CreateHeader("WebSiteId", "PPSMA", value));
		}
		string value2 = Enum.Format(typeof(SPUrlZone), ServerUrl.GetWebApplicationZone(), "d");
		request.Headers.Add(MessageHeader.CreateHeader("WebAppZone", "PPSMA", value2));
		string webSiteAbsoluteNoEncode = ServerUrl.WebSiteAbsoluteNoEncode;
		if (!string.IsNullOrEmpty(webSiteAbsoluteNoEncode))
		{
			request.Headers.Add(MessageHeader.CreateHeader("WebSiteAbsoluteUrl", "PPSMA", webSiteAbsoluteNoEncode));
		}
		if (SPContext.Current != null && SPContext.Current.Site != null)
		{
			request.Headers.Add(MessageHeader.CreateHeader("CompatibilityLevel", "PPSMA", SPContext.Current.Site.CompatibilityLevel));
		}
		if (HttpContext.Current != null)
		{
			if (!HttpContext.Current.Items.Contains("CallerRequestId"))
			{
				HttpContext.Current.Items.Add("CallerRequestId", Guid.NewGuid().ToString("N"));
			}
			string value3 = HttpContext.Current.Items["CallerRequestId"] as string;
			request.Headers.Add(MessageHeader.CreateHeader("CallerRequestId", "PPSMA", value3));
			if (HttpContext.Current.Request != null)
			{
				request.Headers.Add(MessageHeader.CreateHeader("UserAgentString", "PPSMA", HttpContext.Current.Request.UserAgent));
			}
		}
		return null;
	}
}
