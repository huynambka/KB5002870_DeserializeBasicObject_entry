using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal.SitePages;
using Microsoft.SharePoint.MicroService;
using Microsoft.SharePoint.Utilities;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using OneDrive.Activity;
using OneDrive.Activity.Events;
using OneDrive.Activity.Identity;
using OneDrive.Activity.Objects;

namespace Microsoft.SharePoint.SoapServer;

internal static class ShareNewsDigestHelper
{
	private class SharePointNewsItem
	{
		public string Title { get; set; }

		public string Description { get; set; }

		public string Author { get; set; }

		public string AuthorAccountName { get; set; }

		public string Image { get; set; }

		public string Url { get; set; }

		public string PublishedOn { get; set; }

		public string ViewCounts { get; set; }
	}

	private const string PROMOTEDSTATE_KEY = "PromotedState";

	private const string LAYOUT_TYPE_KEY = "PageLayoutType";

	private const string LAYOUTWEBPARTSCONTENT_KEY = "LayoutWebpartsContent";

	private const string NEWS_DIGEST_LAYOUT_TYPE = "NewsDigest";

	private const string DEFAULT_WEB_LOGO_PATH = "/images/siteicon.png";

	private const string PROP_NAME_AUTHOR = "author";

	private const string PROP_NAME_AUTHOR_ACCOUNTNAME = "authorAccountName";

	private const string PROP_NAME_DESC = "description";

	private const string PROP_NAME_IMAGE = "image";

	private const string PROP_NAME_PUBLISHED_ON = "publishedOn";

	private const string PROP_NAME_TITLE = "title";

	private const string PROP_NAME_URL = "url";

	private const string PROP_NAME_VIEWCOUNTS = "viewCounts";

	private static readonly List<Tuple<string, Func<JToken, string, string>>> QueryPropertyConverters = new List<Tuple<string, Func<JToken, string, string>>>
	{
		new Tuple<string, Func<JToken, string, string>>("author", GetStringPropertyValue),
		new Tuple<string, Func<JToken, string, string>>("authorAccountName", GetStringPropertyValue),
		new Tuple<string, Func<JToken, string, string>>("description", GetStringPropertyValue),
		new Tuple<string, Func<JToken, string, string>>("image", GetStringPropertyValue),
		new Tuple<string, Func<JToken, string, string>>("publishedOn", GetStringPropertyValue),
		new Tuple<string, Func<JToken, string, string>>("title", GetStringPropertyValue),
		new Tuple<string, Func<JToken, string, string>>("url", GetStringPropertyValue),
		new Tuple<string, Func<JToken, string, string>>("viewCounts", GetStringPropertyValue)
	};

	private static bool IsNewsDigestSharingEnabled
	{
		get
		{
			if (SPContext.Current != null)
			{
				return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WexNewsLetterSharingExtension);
			}
			return false;
		}
	}

	public static void ConfigureShareEventForNewsDigest(SPListItem currentItem, SPEmbedMetadata shareEmbedMetadata, ShareActivityEvent shareActivityEvent)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor("ShareNewsDigestHelper.ConfigureShareEventForNewsDigest", TaggingUtilities.ReserveTag(24510487u), TaggingUtilities.ReserveTag(24510488u), TaggingUtilities.ReserveTag(24510489u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			ValidateNullArgument<SPListItem>(currentItem, "currentItem");
			ValidateNullArgument<SPWeb>(currentItem.Web, "current.Web");
			ValidateNullArgument(shareEmbedMetadata, "shareEmbedMetadata");
			ValidateNullArgument<ShareActivityEvent>(shareActivityEvent, "shareActivityEvent");
			ValidateNullArgument<ActivityObject>(((ActivityEvent)shareActivityEvent).Object, "shareActivityEvent.ActivityObject");
			ActivityObject obj = ((ActivityEvent)shareActivityEvent).Object;
			SharepointItem val2 = (SharepointItem)(object)((obj is SharepointItem) ? obj : null);
			((ActivityObject)val2).ItemType = (StorageItemType)10;
			val2.ThumbnailUrl = shareEmbedMetadata.Thumbnail;
			val2.Title = shareEmbedMetadata.Title;
			((ActivityObject)val2).Name = val2.Title;
			val2.Description = shareEmbedMetadata.Description;
			((ActivityObject)val2).Url = AddClickSourceToItemUrl(((ActivityObject)val2).Url);
			val2.WebLogo = ConstructAbsoluteLogoUrl(currentItem);
			val2.WebTitle = (((SPSecurableObject)currentItem.Web).DoesUserHavePermissions((SPBasePermissions)65536) ? currentItem.Web.Title : string.Empty);
			string microserviceSharePointTenantId = MicroServiceUtilities.GetMicroserviceSharePointTenantId("notify", (SPServiceContext)null);
			shareActivityEvent.AttachedObjects = (IEnumerable<ActivityObject>)GetAttachedItemCollection(currentItem, microserviceSharePointTenantId);
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
		}
		catch (Exception ex)
		{
			((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(24510490u), ex.Message, (Dictionary<string, object>)null);
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public static bool IsNewsDigestPage(SPListItem currentItem)
	{
		if (!IsNewsDigestSharingEnabled)
		{
			return false;
		}
		try
		{
			string a = ((SPItem)currentItem)["PageLayoutType"] as string;
			return string.Equals(a, "NewsDigest", StringComparison.InvariantCultureIgnoreCase);
		}
		catch (Exception)
		{
		}
		return false;
	}

	private static List<SharepointItem> GetAttachedItemCollection(SPListItem currentItem, string realm)
	{
		string text = ((SPItem)currentItem)["LayoutWebpartsContent"] as string;
		SPTimeZone timeZone = currentItem.Web.RegionalSettings.TimeZone;
		if (!string.IsNullOrEmpty(text))
		{
			string jsonContent = ContentSerializer.ToJson(text);
			List<SharePointNewsItem> newsItemCollection = GetNewsItemCollection(jsonContent);
			return newsItemCollection.Select((SharePointNewsItem newsItem) => SharePointItemConverter(newsItem, realm, timeZone)).ToList();
		}
		return new List<SharepointItem>();
	}

	private static SharepointItem SharePointItemConverter(SharePointNewsItem newsItem, string realm, SPTimeZone timeZone)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		SharepointItem val = new SharepointItem();
		if (newsItem != null)
		{
			((ActivityObject)val).ItemType = (StorageItemType)7;
			val.Title = newsItem.Title;
			((ActivityObject)val).Name = newsItem.Title;
			val.Description = newsItem.Description;
			((ActivityObject)val).Url = AddClickSourceToItemUrl(newsItem.Url);
			val.ThumbnailUrl = newsItem.Image;
			SharePointIdentity val2 = new SharePointIdentity();
			((AzureAdActivityIdentityBase)val2).Email = string.Empty;
			((ActivityIdentity)val2).FriendlyName = newsItem.Author;
			((AzureAdUserActivityIdentity)val2).UserType = (UserType)0;
			val2.IsAnonymous = false;
			((AzureAdActivityIdentityBase)val2).ObjectId = string.Empty;
			((AzureAdActivityIdentityBase)val2).TenantId = realm;
			((AzureAdUserActivityIdentity)val2).UserPrincipalName = SPUtility.EnsureDecodedUserLoginName(newsItem.AuthorAccountName);
			((ActivityObject)val).Creator = (ActivityIdentity)(object)val2;
			((ActivityObject)val).CustomProperties = new Dictionary<string, string>
			{
				{
					"publishedOn",
					ConvertUtcDateTimeStringToLocalDateString(timeZone, newsItem.PublishedOn)
				},
				{ "viewCounts", newsItem.ViewCounts }
			};
		}
		return val;
	}

	private static List<SharePointNewsItem> GetNewsItemCollection(string jsonContent)
	{
		if (string.IsNullOrEmpty(jsonContent))
		{
			return new List<SharePointNewsItem>();
		}
		IEnumerable<JToken> source = ((JToken)JArray.Parse(jsonContent)).SelectTokens("$..newsItems");
		return (from result in source.SelectMany((JToken results) => (IEnumerable<JToken>)results)
			select SharePointNewsItemConverter(result)).ToList();
	}

	private static SharePointNewsItem SharePointNewsItemConverter(JToken result)
	{
		SharePointNewsItem sharePointNewsItem = null;
		try
		{
			return JsonConvert.DeserializeObject<SharePointNewsItem>(((object)result).ToString());
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(24510491u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, ex, "SharePointNewsItemConverter failed to deserialize news item data with exception.", new object[0]);
			return SharePointNewsItemFallbackConverter(result);
		}
	}

	private static SharePointNewsItem SharePointNewsItemFallbackConverter(JToken result)
	{
		SharePointNewsItem newsItem = new SharePointNewsItem();
		QueryPropertyConverters.ForEach(delegate(Tuple<string, Func<JToken, string, string>> entry)
		{
			string text = entry.Item2(result, entry.Item1);
			switch (entry.Item1)
			{
			case "author":
				newsItem.Author = text;
				break;
			case "authorAccountName":
				newsItem.AuthorAccountName = text;
				break;
			case "description":
				newsItem.Description = text;
				break;
			case "image":
				newsItem.Image = text;
				break;
			case "publishedOn":
				newsItem.PublishedOn = text;
				break;
			case "title":
				newsItem.Title = text;
				break;
			case "url":
				newsItem.Url = text;
				break;
			case "viewCounts":
				newsItem.ViewCounts = text;
				break;
			}
		});
		return newsItem;
	}

	private static string AddClickSourceToItemUrl(string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			return url;
		}
		UriBuilder uriBuilder = new UriBuilder(url);
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(uriBuilder.Query);
		nameValueCollection.Set("from", PagesEntrySource.DigestNotification.ToString());
		uriBuilder.Query = nameValueCollection.ToString();
		return uriBuilder.ToString();
	}

	private static string GetStringPropertyValue(JToken result, string path)
	{
		return GetPropertyValue<string>(result, path);
	}

	private static T GetPropertyValue<T>(JToken result, string path)
	{
		if (result != null)
		{
			JToken val = result.SelectToken(path);
			if (val != null)
			{
				return Extensions.Value<T>((IEnumerable<JToken>)val);
			}
		}
		return default(T);
	}

	private static void ValidateNullArgument<T>(T argument, string argumentName) where T : class
	{
		if (argument == null)
		{
			throw new ArgumentNullException(argumentName);
		}
	}

	private static string ConstructAbsoluteLogoUrl(SPListItem currentItem)
	{
		string siteLogoUrl = currentItem.Web.SiteLogoUrl;
		if (string.IsNullOrEmpty(siteLogoUrl))
		{
			return SPUrlUtility.CombineUrl(currentItem.Web.Url, SPUtility.GetLayoutsFolder(currentItem.Web) + "/images/siteicon.png");
		}
		if (SPUrlUtility.IsUrlRelative(siteLogoUrl))
		{
			string serverRelativeUrl = currentItem.Web.ServerRelativeUrl;
			if (!string.IsNullOrEmpty(serverRelativeUrl))
			{
				int num = siteLogoUrl.IndexOf(serverRelativeUrl);
				if (num >= 0 && num + serverRelativeUrl.Length < siteLogoUrl.Length)
				{
					string text = siteLogoUrl.Substring(num + serverRelativeUrl.Length);
					return SPUrlUtility.CombineUrl(currentItem.Web.Url, text);
				}
			}
		}
		return siteLogoUrl;
	}

	private static string ConvertUtcDateTimeStringToLocalDateString(SPTimeZone timeZone, string dateString)
	{
		if (DateTime.TryParse(dateString, out var result))
		{
			dateString = timeZone.UTCToLocalTime(result.ToUniversalTime()).ToShortDateString();
		}
		return dateString;
	}
}
