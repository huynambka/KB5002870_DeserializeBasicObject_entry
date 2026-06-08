using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.DocumentManagement.VideoSets;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Analytics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class VideoPlayerPageControl : DocSetWelcomePageControl
{
	private delegate bool DoesVideoSetHasValueOnField(VideoSet currentVideoSet, Guid fieldGuid);

	private const string DisplayStyleNone = "none";

	private const string RatingsExperienceSettingKey = "Ratings_VotingExperience";

	private const string RatingsExperienceSettingRatingValue = "Ratings";

	private const int AnalyticsItemDataEventType = 1;

	private static readonly Guid UseDecodeKillSwitch = new Guid("ABB4CCDF-411E-4053-B1CD-EA611496FDC3");

	private PlaceHolder downloadPlaceHolder;

	private HtmlGenericControl keywordsContainer;

	private HtmlGenericControl peopleContainer;

	private HtmlGenericControl ratingContainer;

	private HtmlGenericControl viewCountContainer;

	private Label createdDateLabel;

	private Label viewCountLabel;

	private VideoSet videoSet;

	private string createdDateString;

	private int viewCount;

	private bool isViewCountInit;

	protected PlaceHolder DownloadPlaceHolder
	{
		get
		{
			if (downloadPlaceHolder == null && Parent != null)
			{
				downloadPlaceHolder = Parent.FindControl("idPlayerPageDownload") as PlaceHolder;
			}
			return downloadPlaceHolder;
		}
	}

	protected HtmlGenericControl KeywordsContainer
	{
		get
		{
			if (keywordsContainer == null && Parent != null)
			{
				keywordsContainer = Parent.FindControl("idVideoSetKeywordsContainer") as HtmlGenericControl;
			}
			return keywordsContainer;
		}
	}

	protected HtmlGenericControl PeopleContainer
	{
		get
		{
			if (peopleContainer == null && Parent != null)
			{
				peopleContainer = Parent.FindControl("idVideoSetPeopleContainer") as HtmlGenericControl;
			}
			return peopleContainer;
		}
	}

	protected HtmlGenericControl RatingContainer
	{
		get
		{
			if (ratingContainer == null && Parent != null)
			{
				ratingContainer = Parent.FindControl("idVideoSetRatingContainer") as HtmlGenericControl;
			}
			return ratingContainer;
		}
	}

	protected HtmlGenericControl ViewCountContainer
	{
		get
		{
			if (viewCountContainer == null && Parent != null)
			{
				viewCountContainer = Parent.FindControl("idVideoSetViewCountContainer") as HtmlGenericControl;
			}
			return viewCountContainer;
		}
	}

	protected Label CreatedDateLabel
	{
		get
		{
			if (createdDateLabel == null && Parent != null)
			{
				createdDateLabel = Parent.FindControl("idVideoSetCreatedDate") as Label;
			}
			return createdDateLabel;
		}
	}

	protected Label ViewCountLabel
	{
		get
		{
			if (viewCountLabel == null && Parent != null)
			{
				viewCountLabel = Parent.FindControl("idVideoSetViewCount") as Label;
			}
			return viewCountLabel;
		}
	}

	protected VideoSet VideoSet
	{
		get
		{
			if (videoSet == null && base.DocumentSetItem != null && base.DocumentSetFolder != null)
			{
				videoSet = VideoSet.GetVideoSet(base.DocumentSetFolder, base.DocumentSetItem);
			}
			return videoSet;
		}
	}

	protected override string DialogOptionsJavaScript => string.Empty;

	protected bool IsVideoSetFromEmbedCode
	{
		get
		{
			if (VideoSet != null)
			{
				return !string.IsNullOrEmpty(VideoSet.ExternalEmbedCode);
			}
			return false;
		}
	}

	protected bool IsVideoSetFromSharePoint
	{
		get
		{
			if (VideoSet != null)
			{
				return !string.IsNullOrEmpty(VideoSet.DefaultEncoding);
			}
			return false;
		}
	}

	protected bool IsVideoSetFromExternalLink
	{
		get
		{
			if (VideoSet != null)
			{
				return !string.IsNullOrEmpty(VideoSet.ExternalLink);
			}
			return false;
		}
	}

	private string CreatedDateString
	{
		get
		{
			if (string.IsNullOrEmpty(createdDateString) && VideoSet != null)
			{
				DateTime dateTime = (DateTime)VideoSet.Item[FieldId.CreatedDate];
				SPWeb web = VideoSet.Item.Web;
				createdDateString = SPUtility.FormatDate(web, web.RegionalSettings.TimeZone.LocalTimeToUTC(dateTime), (SPDateFormat)1);
			}
			return createdDateString;
		}
	}

	private int ViewCount
	{
		get
		{
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected O, but got Unknown
			if (!isViewCountInit && VideoSet != null)
			{
				try
				{
					UsageAnalytics val = new UsageAnalytics(VideoSet.Item.ParentList.ParentWeb.Site);
					AnalyticsItemData analyticsItemData = val.GetAnalyticsItemData(1, VideoSet.Item);
					viewCount = ((analyticsItemData != null) ? analyticsItemData.TotalHits : 0);
					isViewCountInit = true;
				}
				catch (Exception ex)
				{
					viewCount = 0;
					ULS.SendExceptionTag(1872342u, ULSCat.msoulscat_DLC_DocumentSets, ex, "VideoPlayerPageControl: unable to get the view count of the video {0} because an exception is thrown.", CommonUtilities.ConcatUrls(VideoSet.Item.ParentList.ParentWeb.Url, VideoSet.Item.Url));
				}
			}
			return viewCount;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (base.DocumentSetFolder == null)
		{
			return;
		}
		if (string.IsNullOrEmpty(HttpContext.Current.Request.QueryString["ID"]) && base.DocumentSetSubFolder != null && base.DocumentSetItem != null)
		{
			VideoSet videoSet = VideoSet.GetVideoSet(base.DocumentSetFolder, base.DocumentSetItem);
			string welcomePageUrl = videoSet.GetWelcomePageUrl(base.DocumentSetSubFolder.ServerRelativeUrl);
			if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(DocSetControl.s_guidUseSPResourcePath, "12/31/2016", "VideoPlayerPageControl.GetWelcomePageUrlKillSwitch"))
			{
				SPUtility.Redirect(welcomePageUrl, (SPRedirectFlags)64, Context);
			}
			else
			{
				SPUtility.Redirect(welcomePageUrl, (SPRedirectFlags)0, Context);
			}
		}
		if (DownloadPlaceHolder != null && VideoSet != null && VideoSet.ShowDownloadLink)
		{
			string text = string.Empty;
			if (IsVideoSetFromExternalLink)
			{
				text = VideoSet.ExternalLink;
			}
			else if (IsVideoSetFromSharePoint)
			{
				text = CommonUtilities.ConcatUrls(VideoSet.ParentList.ParentWebUrl, SPUtility.ContextLayoutsFolder);
				string text2 = CommonUtilities.GetDefaultMediaSourceUrl(VideoSet.Item);
				if (!SPKillSwitch.IsActivated(UseDecodeKillSwitch, "10/27/2016", "UseDecodeKillswitch") && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SupportPoundHash))
				{
					text2 = SPHttpUtility.UrlPathDecode(text2, false);
				}
				text = CommonUtilities.ConcatUrls(text, "Download.aspx?SourceUrl=" + SPHttpUtility.UrlKeyValueEncode(text2));
			}
			if (!string.IsNullOrEmpty(text))
			{
				AddElementToPagePlaceHolder(DownloadPlaceHolder, GetDownloadLinkHtml(text));
			}
		}
		HandleCreatedDateLabel();
		HandleRatingControl();
		HandleViewCountControl();
		HandleFieldControl(fieldGuid: new Guid("{23F27201-BEE3-471e-B2E7-B64FD8B7CA38}"), fieldControl: KeywordsContainer, checkVideoSetHasFieldValue: delegate(VideoSet currentVideoSet, Guid fieldGuid)
		{
			object obj = currentVideoSet.Item[fieldGuid];
			return obj != null && !string.IsNullOrEmpty(obj.ToString());
		});
		HandleFieldControl(PeopleContainer, FieldId.PeopleInMedia, (VideoSet currentVideoSet, Guid fieldGuid) => currentVideoSet.Item[fieldGuid] != null);
	}

	protected override void LogAnalyticsViewEvent()
	{
		if (IsVideoSetFromEmbedCode)
		{
			base.LogAnalyticsViewEvent();
		}
	}

	private void HandleCreatedDateLabel()
	{
		if (CreatedDateLabel != null)
		{
			CreatedDateLabel.Text = SPHttpUtility.HtmlEncode(CreatedDateString);
		}
	}

	private void HandleRatingControl()
	{
		if (RatingContainer != null)
		{
			bool showControl = VideoSet != null && ((SPItem)VideoSet.Item).Fields.Contains(FieldId.AverageRatings);
			ShowFieldControl(RatingContainer, showControl);
		}
	}

	private void HandleViewCountControl()
	{
		if (ViewCountLabel != null)
		{
			ViewCountLabel.Text = SPHttpUtility.HtmlEncode(ViewCount);
		}
		if (ViewCountContainer != null)
		{
			bool showControl = VideoSet != null && ViewCount > 0;
			ShowFieldControl(ViewCountContainer, showControl);
		}
	}

	private void HandleFieldControl(HtmlGenericControl fieldControl, Guid fieldGuid, DoesVideoSetHasValueOnField checkVideoSetHasFieldValue)
	{
		if (fieldControl != null)
		{
			bool showControl = VideoSet != null && ((SPItem)VideoSet.Item).Fields.Contains(fieldGuid) && checkVideoSetHasFieldValue(VideoSet, fieldGuid);
			ShowFieldControl(fieldControl, showControl);
		}
	}

	private static void ShowFieldControl(HtmlGenericControl fieldControl, bool showControl)
	{
		if (fieldControl != null)
		{
			if (showControl)
			{
				fieldControl.Style.Add(HtmlTextWriterStyle.Display, string.Empty);
			}
			else
			{
				fieldControl.Style.Add(HtmlTextWriterStyle.Display, "none");
			}
		}
	}

	private static void AddElementToPagePlaceHolder(PlaceHolder placeHolder, string innerHtml)
	{
		if (!string.IsNullOrWhiteSpace(innerHtml))
		{
			HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
			htmlGenericControl.InnerHtml = innerHtml;
			placeHolder.Controls.Add(htmlGenericControl);
		}
	}

	internal static string GetDownloadLinkHtml(string downloadLink)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<a id=\"DownloadLink\" class=\"ms-calloutLink\"");
		stringBuilder.Append(" href=\"");
		stringBuilder.Append(SPHttpUtility.HtmlEncode(downloadLink));
		stringBuilder.Append("\">");
		stringBuilder.Append(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.VideoPlayerPage_DownloadLink, CultureInfo.CurrentUICulture));
		stringBuilder.Append("</a>");
		return stringBuilder.ToString();
	}
}
