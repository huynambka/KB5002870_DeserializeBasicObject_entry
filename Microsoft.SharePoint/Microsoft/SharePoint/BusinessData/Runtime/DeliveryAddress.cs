using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x02003856 RID: 14422
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class DeliveryAddress
	{
		// Token: 0x0602145F RID: 136287 RVA: 0x00B89D90 File Offset: 0x00B87F90
		internal static string GetDeliveryAddress(SPWeb web, Guid subscriptionId)
		{
			string text = string.Format(CultureInfo.InvariantCulture, BusinessSubscriptionContants.NotificationUrlEndFormat, new object[]
			{
				"md",
				subscriptionId.ToString()
			});
			string text2 = SPUrlUtility.CombineUrl(web.Url, text);
			if (!web.Site.HostHeaderIsSiteName)
			{
				string text3 = SPUrlUtility.CombineUrl(web.ServerRelativeUrl, text);
				string text4 = SPMobileUtility.GenerateExternalUrl(text3, web.Site.WebApplication);
				if (!string.IsNullOrEmpty(text4))
				{
					text2 = text4;
				}
			}
			return new Uri(text2).AbsoluteUri;
		}

		// Token: 0x06021460 RID: 136288 RVA: 0x00B89E24 File Offset: 0x00B88024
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

		// Token: 0x0401AF97 RID: 110487
		private const string TypeQueryStringParameterName = "t";

		// Token: 0x0401AF98 RID: 110488
		private const string MetadataQueryStringParameterName = "md";
	}
}
