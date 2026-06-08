using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.DocumentManagement.VideoSets;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Social;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.DocumentManagement.Pages;

public class VideoEmbedPlayer : LayoutsPageBase
{
	private enum ConfigurationResult
	{
		MalformedQueryString,
		SourceItemMissing,
		SourceItemFound
	}

	private SPListItem sourceItem;

	private VideoSet videoSet;

	protected string targetWebUrl = SPContext.Current.Web.Url;

	protected MediaWebPart idEmbedMediaWebPart;

	protected PlaceHolder idErrorPlaceHolder;

	protected MediaWebPart EmbedMediaWebPart => idEmbedMediaWebPart;

	protected PlaceHolder ErrorPlaceHolder => idErrorPlaceHolder;

	protected override bool AllowAnonymousAccess => true;

	protected override bool RequireDefaultLayoutsRights => false;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)(((LayoutsPageBase)this).RightsRequired & -4097);

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		ConfigurationResult configurationResult = ConfigureMediaSourceFromQueryString();
		if (configurationResult != ConfigurationResult.SourceItemFound)
		{
			((Control)(object)EmbedMediaWebPart).Visible = false;
			HtmlGenericControl htmlGenericControl = new HtmlGenericControl("h1");
			string text = ((configurationResult == ConfigurationResult.MalformedQueryString) ? ((string)((TemplateControl)this).GetGlobalResourceObject("dlcdm", "VideoEmbedPlayer_InvalidParameterError")) : ((string)((TemplateControl)this).GetGlobalResourceObject("dlcdm", "VideoEmbedPlayer_VideoMissingError")));
			htmlGenericControl.InnerHtml = SPHttpUtility.HtmlEncode(text);
			ErrorPlaceHolder.Controls.Add(htmlGenericControl);
			return;
		}
		EmbedMediaWebPart.EmbedMode = true;
		string text2 = ((Control)(object)this).Page.Request.QueryString["img"];
		if (!string.IsNullOrEmpty(text2) && ((text2.StartsWith("/", StringComparison.OrdinalIgnoreCase) && Uri.TryCreate(text2, UriKind.Relative, out var result)) || (Uri.TryCreate(text2, UriKind.Absolute, out result) && SPAlternateUrl.ContextUri.MakeRelativeUri(result) != result)))
		{
			EmbedMediaWebPart.PreviewImageSource = text2;
		}
		EmbedMediaWebPart.AutoPlay = ((Control)(object)this).Page.Request.QueryString["auto"] != null;
		EmbedMediaWebPart.Loop = ((Control)(object)this).Page.Request.QueryString["loop"] != null;
		ConfigurePlayerTitle();
		if (((Control)(object)this).Page.Request.QueryString["lHome"] != null && videoSet != null)
		{
			EmbedMediaWebPart.TitleLinkUri = new Uri(videoSet.WelcomePageUrl);
		}
		float result2 = 0f;
		if (float.TryParse(((Control)(object)this).Page.Request.QueryString["t"], out result2))
		{
			EmbedMediaWebPart.StartPlayBackAt = result2;
		}
		if (((Control)(object)this).Page.Request.QueryString["f"] != null)
		{
			MediaWebPart embedMediaWebPart = EmbedMediaWebPart;
			bool startInFullScreen = (EmbedMediaWebPart.AutoPlay = true);
			embedMediaWebPart.StartInFullScreen = startInFullScreen;
		}
		if (((Control)(object)this).Page.Request.QueryString["p"] != null)
		{
			EmbedMediaWebPart.EmbedModePreview = true;
		}
	}

	private void ConfigurePlayerTitle()
	{
		bool flag = ((Control)(object)this).Page.Request.QueryString["title"] != null;
		bool flag2 = ((Control)(object)this).Page.Request.QueryString["lOwner"] != null;
		if ((!flag && !flag2) || sourceItem == null)
		{
			return;
		}
		string text = null;
		if (flag)
		{
			text = sourceItem.Title;
		}
		if (flag2 && videoSet != null)
		{
			SPFieldUserValue owner = videoSet.Owner;
			if (owner != null && owner.User != null)
			{
				EmbedMediaWebPart.OwnerName = ((SPPrincipal)owner.User).Name;
				text = string.Format(CultureInfo.InvariantCulture, (string)((TemplateControl)this).GetGlobalResourceObject("dlcdm", "VideoEmbedPlayer_PlayerTitleWithOwner"), new object[1] { flag ? sourceItem.Title : string.Empty });
				try
				{
					UserProfileManager userProfileManager = ProfileLoader.GetProfileLoader().GetUserProfileManager();
					Uri ownerProfilePageUri = null;
					if (userProfileManager.UserExists(((SPPrincipal)owner.User).LoginName))
					{
						UserProfile userProfile = userProfileManager.GetUserProfile(((SPPrincipal)owner.User).LoginName);
						if (userProfile != null)
						{
							ownerProfilePageUri = userProfile.PublicUrl;
						}
					}
					EmbedMediaWebPart.OwnerProfilePageUri = ownerProfilePageUri;
				}
				catch (UserProfileException ex)
				{
					ULS.SendExceptionTag(648268u, ULSCat.msoulscat_DLC_DocumentSets, ex, "VideoEmbedPlayer: ConfigurePlayerTitle cannot get owner profile page URL due to {0}. Stacktrace: {1}.", ex.Message, ex.StackTrace);
				}
			}
		}
		((Part)(object)EmbedMediaWebPart).Title = SPHttpUtility.HtmlEncode(text);
	}

	private ConfigurationResult ConfigureMediaSourceFromQueryString()
	{
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Expected O, but got Unknown
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Expected O, but got Unknown
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		NameValueCollection queryString = ((Control)(object)this).Page.Request.QueryString;
		string text = queryString["extSrc"];
		if (!string.IsNullOrEmpty(text))
		{
			EmbedMediaWebPart.MediaSource = text;
			SetPageTargetFromExternalSource();
			return ConfigurationResult.SourceItemFound;
		}
		Guid result = Guid.Empty;
		Guid result2 = Guid.Empty;
		Guid result3 = Guid.Empty;
		Guid result4 = Guid.Empty;
		int result5 = -1;
		if (!Guid.TryParse(queryString["site"], out result) || !Guid.TryParse(queryString["web"], out result2) || (!Guid.TryParse(queryString["folder"], out result3) && (!Guid.TryParse(queryString["list"], out result4) || !int.TryParse(queryString["item"], out result5))))
		{
			return ConfigurationResult.MalformedQueryString;
		}
		SPSite val = null;
		SPWeb val2 = null;
		ConfigurationResult result6 = ConfigurationResult.SourceItemMissing;
		SPMonitoredScope val3 = new SPMonitoredScope("VideoEmbedPlayer: ConfigureMediaSourceFromQueryString", 2147483647u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter() });
		try
		{
			try
			{
				val = (SPSite)((SPContext.Current.Site.ID == result) ? ((object)SPContext.Current.Site) : ((object)new SPSite(result)));
				if (result != SPContext.Current.Site.ID && SPContext.Current.Site.SiteSubscription != null && val.SiteSubscription != null)
				{
					SPSocialUtil.EnforceTenantCompatibility(SPContext.Current.Site.SiteSubscription.Id, val.SiteSubscription.Id, throwIfIncompatible: true);
				}
				val2 = ((SPContext.Current.Web.ID == result2) ? SPContext.Current.Web : val.OpenWeb(result2));
				if (val2 == null)
				{
					throw new FileNotFoundException();
				}
				if (result3 != Guid.Empty)
				{
					SPFolder folder = val2.GetFolder(result3);
					if (folder.Exists)
					{
						sourceItem = folder.Item;
						videoSet = VideoSet.GetVideoSet(folder, sourceItem);
						EmbedMediaWebPart.VideoSetSource = SPUrlUtility.CombineUrl(sourceItem.Web.Url, sourceItem.Url);
						EmbedMediaWebPart.SetWebPartPropertiesForVideoSet(sourceItem);
						result6 = ConfigurationResult.SourceItemFound;
						SPUserEngagement.WriteLog("VideoEmbedRenderFromVideoSet", (Dictionary<string, object>)null);
					}
				}
				else
				{
					SPList val4 = val2.Lists[result4];
					sourceItem = val4.GetItemByIdSelectedFields(result5, new string[2] { "FileRef", "Title" });
					EmbedMediaWebPart.MediaSource = SPUrlUtility.CombineUrl(val2.Url, sourceItem.Url);
					EmbedMediaWebPart.ShowEmbedControl = true;
					result6 = ConfigurationResult.SourceItemFound;
					SPUserEngagement.WriteLog("VideoEmbedRenderFromVideoFile", (Dictionary<string, object>)null);
				}
				targetWebUrl = val2.Url;
				((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)sourceItem;
			}
			catch (FileNotFoundException ex)
			{
				ULS.SendExceptionTag(82527u, ULSCat.msoulscat_DLC_DocumentSets, ex, "VideoEmbedPlayer: ConfigureMediaSourceFromQueryString failed due to {0}. Stacktrace: {1}.", ex.Message, ex.StackTrace);
			}
			catch (ArgumentException ex2)
			{
				ULS.SendExceptionTag(82528u, ULSCat.msoulscat_DLC_DocumentSets, ex2, "VideoEmbedPlayer: ConfigureMediaSourceFromQueryString failed due to {0}. Stacktrace: {1}.", ex2.Message, ex2.StackTrace);
			}
			catch (UnauthorizedAccessException ex3)
			{
				ULS.SendExceptionTag(82529u, ULSCat.msoulscat_DLC_DocumentSets, ex3, "VideoEmbedPlayer: ConfigureMediaSourceFromQueryString failed due to {0}. Stacktrace: {1}.", ex3.Message, ex3.StackTrace);
			}
			finally
			{
				if (val2 != null && val2.ID != SPContext.Current.Web.ID)
				{
					val2.Close();
				}
				if (val != null && val.ID != SPContext.Current.Site.ID)
				{
					val.Close();
				}
			}
		}
		finally
		{
			((IDisposable)val3)?.Dispose();
		}
		return result6;
	}

	private void SetPageTargetFromExternalSource()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		CommonUtilities.RunActionOnListItemFromUrl(EmbedMediaWebPart.MediaSource, (object)null, (SPListItemActionDelegate)delegate(SPListItem videoListItem, object additionalData)
		{
			((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)videoListItem;
			return (object)null;
		});
	}
}
