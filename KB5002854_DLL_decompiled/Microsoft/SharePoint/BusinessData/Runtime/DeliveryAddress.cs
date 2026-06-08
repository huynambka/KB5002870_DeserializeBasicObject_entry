using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.Runtime;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class DeliveryAddress
{
	private const string TypeQueryStringParameterName = "t";

	private const string MetadataQueryStringParameterName = "md";

	internal static string GetDeliveryAddress(SPWeb web, Guid subscriptionId)
	{
		string additionalNodes = string.Format(CultureInfo.InvariantCulture, BusinessSubscriptionContants.NotificationUrlEndFormat, new object[2]
		{
			"md",
			subscriptionId.ToString()
		});
		string uriString = SPUrlUtility.CombineUrl(web.Url, additionalNodes);
		if (!web.Site.HostHeaderIsSiteName)
		{
			string url = SPUrlUtility.CombineUrl(web.ServerRelativeUrl, additionalNodes);
			string text = SPMobileUtility.GenerateExternalUrl(url, web.Site.WebApplication);
			if (!string.IsNullOrEmpty(text))
			{
				uriString = text;
			}
		}
		return new Uri(uriString).AbsoluteUri;
	}

	internal static string GetSubscriptionId(Uri deliveryAddress)
	{
		string empty = string.Empty;
		string query = deliveryAddress.Query;
		if (string.IsNullOrEmpty(query))
		{
			return empty;
		}
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(query);
		return nameValueCollection["md"];
	}
}
