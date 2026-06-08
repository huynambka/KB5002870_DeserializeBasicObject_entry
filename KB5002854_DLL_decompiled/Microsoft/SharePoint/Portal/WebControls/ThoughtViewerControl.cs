using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ThoughtViewerControl : PersonalAdminPage
{
	private const string CQSTR_MODE = "mode";

	private const int CINIT_SHOWCOUNT = 15;

	private const string CMODE_TAG = "TAG";

	private const string CMODE_NOTE = "NOTE";

	protected ThoughtViewSelector _selView;

	protected ThoughtTagSort _ctlTagSort;

	protected ThoughtTagList _ctlTag;

	protected ThoughtItemList _ctlItems;

	protected ThoughtMonthSelector _selMonth1;

	protected HtmlGenericControl _bmletInstall;

	protected PageLevelError PageLevelError1;

	protected LocString ThoughtViewCaptionLocString;

	protected ImageLoc ThoughtTagCloudTitleImageLoc;

	protected LocString ThoughtTagCloudTitleLocString;

	protected LabelLoc ThoughtTagCloudSortLabelLoc;

	protected LabelLoc ThoughtBookmarkletTitleLabelLoc;

	protected LabelLoc ThoughtActivitiesTitleLabelLoc;

	private bool _isUserExist;

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (!SocialUtility.CanUseSocialFeatures(SPContext.Current))
		{
			SPUserEngagement.WriteLog("S0UserTagNotesAccessAttempt", (Dictionary<string, object>)null);
			throw new UnauthorizedAccessException("User is not licensed for MySites");
		}
		_selView.SelectedChanged += _selView_SelectedChanged;
		_ctlTagSort.SelectedChanged += _ctlTagSort_SelectedChanged;
		_ctlTag.TagSelectedChanged += _ctlTag_TagSelectedChanged;
		_selMonth1.SelectedChanged += _selMonth_SelectedChanged;
		_ctlItems.EventMore += _ctlItems_EventMore;
		_ctlTag.ShowAllEventHandler += _ctlTag_ShowAllEventHandler;
		_selView.OnClientClickScript = "LoadingStatus();";
		_ctlTag.OnClientClickScript = "LoadingStatus();";
		_selMonth1.OnClientClickScript = "LoadingStatus();";
		UserProfile userProfile = null;
		UserProfile userProfile2 = null;
		try
		{
			userProfile = base.MyProfile;
			userProfile2 = base.Profile;
			if (userProfile2 == null || userProfile == null)
			{
				_isUserExist = false;
			}
			else
			{
				_isUserExist = true;
			}
		}
		catch (UserNotFoundException)
		{
			_isUserExist = false;
		}
		if (_isUserExist)
		{
			_ctlItems.UserCurrent = userProfile;
			_ctlItems.UserDataOwner = userProfile2;
			_ctlTag.UserDataOwner = userProfile2;
			if (userProfile == userProfile2)
			{
				_selView.IsPrivatePublicChangeable = true;
			}
			else
			{
				_selView.IsPrivatePublicChangeable = false;
			}
		}
		else
		{
			string text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2034));
			((Control)(object)this).Controls.Add(new LiteralControl(text));
		}
	}

	private void _ctlTagSort_SelectedChanged(object sender, EventArgs e)
	{
		_ctlTag.IsSortBySize = _ctlTagSort.IsSortBySizeSelected;
		_ctlTag.UpdateManually();
	}

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		if (!_ctlTag.Visible || !_ctlItems.Visible)
		{
			_selView.Visible = false;
			_ctlTagSort.Visible = false;
			_ctlTag.Visible = false;
			_ctlItems.Visible = false;
			_selMonth1.Visible = false;
			_bmletInstall.Visible = false;
			ThoughtViewCaptionLocString.Visible = false;
			ThoughtTagCloudTitleImageLoc.Visible = false;
			ThoughtTagCloudTitleLocString.Visible = false;
			ThoughtTagCloudSortLabelLoc.Visible = false;
			ThoughtBookmarkletTitleLabelLoc.Visible = false;
			ThoughtActivitiesTitleLabelLoc.Visible = false;
			PageLevelError1.ErrorTextLocId = (LocStringId)7670;
			return;
		}
		CssRegistration.Register("socialdata.css");
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.UI.SocialRibbon.js", false);
		string text = "ThoughtCSB";
		if (!SPPageContentManager.IsClientScriptBlockRegistered(((Control)(object)this).Page, ((object)this).GetType(), text))
		{
			string clientIDOfLoading = _ctlItems.ClientIDOfLoading;
			string clientIDOfLoadingImage = _ctlItems.ClientIDOfLoadingImage;
			string text2 = string.Format(CultureInfo.InvariantCulture, "function LoadingStatus(){{$get('{0}').style.display='none';setTimeout(function(){{if($get('{0}').style.display=='none'){{$get('{1}').style.display='block'}}else{{ $get('{1}').style.display='none' }}}},1000);}}", new object[2] { clientIDOfLoading, clientIDOfLoadingImage });
			string text3 = string.Format(CultureInfo.InvariantCulture, "function EndRequestHandler(sender, args)\r\n{{\r\n   if (args.get_error() != undefined)\r\n   {{\r\n       args.set_errorHandled(true);\r\n       alert('{0}');\r\n   }}\r\n}}", new object[1] { SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)7643)) });
			SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), text, text2 + text3);
		}
		string text4 = "ThoughtSS";
		if (!SPPageContentManager.IsStartupScriptRegistered(((Control)(object)this).Page, ((object)this).GetType(), text4))
		{
			string text5 = "Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);";
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), text4, text5);
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		((Control)(object)this).Page.Response.Cache.SetCacheability(HttpCacheability.NoCache);
		if (!((Control)(object)this).Page.IsPostBack && _isUserExist)
		{
			string value = SPRequestParameterUtility.GetValue(((Control)(object)this).Page.Request, "mode", new string[2] { "TAG", "NOTE" }, StringComparison.Ordinal);
			value = (string.IsNullOrEmpty(value) ? string.Empty : value.ToUpper(CultureInfo.InvariantCulture));
			ULS.SendTraceTag(3541021u, ULSCat.msoulscat_MOSS_SocialData, ULSTraceLevel.Medium, "FeatureUsageEvent: ThoughtControlKit Loaded in Mode : {0}", value);
			THOUGHT_VIEWMODE tHOUGHT_VIEWMODE = value switch
			{
				"TAG" => THOUGHT_VIEWMODE.TAG, 
				"NOTE" => THOUGHT_VIEWMODE.NOTE, 
				_ => THOUGHT_VIEWMODE.ALL, 
			};
			_ctlTagSort.IsSortBySizeSelected = false;
			_ctlTag.IsSortBySize = _ctlTagSort.IsSortBySizeSelected;
			DateTime now = DateTime.Now;
			_selMonth1.SelectedMonth = new DateTime(now.Year, now.Month, 1);
			_selView.SelectedViewMode = tHOUGHT_VIEWMODE;
			_ctlItems.CurrentViewMode = tHOUGHT_VIEWMODE;
			_ctlItems.ModifiedFirst = _selMonth1.SelectedMonthUTC;
			_ctlItems.ModifiedLast = CalcOneMonthLaterUTC(_selMonth1.SelectedMonth);
			_ctlItems.ShowCount = 15;
			_bmletInstall.InnerHtml = BuildBookmarkletMarkup();
		}
		((LayoutsPageBase)this).OnLoad(e);
	}

	private static string BuildBookmarkletMarkup()
	{
		string text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7783));
		string text2 = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7784));
		return string.Format(CultureInfo.InvariantCulture, "<div>{0}</div><br /><div>{1}</div><br />{2}", new object[3]
		{
			text,
			text2,
			SocialUIHelper.GetBookmarkletLink()
		});
	}

	private void _selMonth_SelectedChanged(object sender, EventArgs e)
	{
		try
		{
			_ctlItems.CurrentViewMode = _selView.SelectedViewMode;
			_ctlItems.ModifiedFirst = _selMonth1.SelectedMonthUTC;
			_ctlItems.ModifiedLast = CalcOneMonthLaterUTC(_selMonth1.SelectedMonth);
			_ctlItems.ShowCount = 15;
			_ctlItems.UpdateManually();
		}
		catch (Exception)
		{
			throw;
		}
	}

	private void _ctlItems_EventMore(object sender, EventArgs e)
	{
		try
		{
			_ctlItems.SelectedTagID = _ctlTag.SelectedTagID;
			_ctlItems.CurrentViewMode = _selView.SelectedViewMode;
			_ctlItems.ModifiedFirst = _selMonth1.SelectedMonthUTC;
			_ctlItems.ModifiedLast = CalcOneMonthLaterUTC(_selMonth1.SelectedMonth);
			_ctlItems.ShowCount = null;
			_ctlItems.UpdateManually();
		}
		catch (Exception)
		{
			throw;
		}
	}

	private void _selView_SelectedChanged(object sender, EventArgs e)
	{
		try
		{
			ULS.SendTraceTag(3541022u, ULSCat.msoulscat_MOSS_SocialData, ULSTraceLevel.Medium, "FeatureUsageEvent: ThoughtControlKit _selView_SelectedChanged");
			_ctlTag.ResetSelectionState();
			_ctlTag.UpdateManually();
			_ctlItems.SelectedTagID = string.Empty;
			_ctlItems.CurrentViewMode = _selView.SelectedViewMode;
			_ctlItems.ModifiedFirst = _selMonth1.SelectedMonthUTC;
			_ctlItems.ModifiedLast = CalcOneMonthLaterUTC(_selMonth1.SelectedMonth);
			_ctlItems.ShowCount = 15;
			_ctlItems.UpdateManually();
			if (!_selMonth1.PanelVisible)
			{
				_selMonth1.AlternateTagName = string.Empty;
				_selMonth1.PanelVisible = true;
				_selMonth1.UpdateManually();
			}
		}
		catch (Exception)
		{
			throw;
		}
	}

	private void _ctlTag_TagSelectedChanged(object sender, EventArgs e)
	{
		try
		{
			string selectedTagID = _ctlTag.SelectedTagID;
			string selectedTag = _ctlTag.SelectedTag;
			ULS.SendTraceTag(3541023u, ULSCat.msoulscat_MOSS_SocialData, ULSTraceLevel.Medium, "FeatureUsageEvent: ThoughtControlKit _ctlTag_TagSelectedChanged");
			_ctlItems.SelectedTagID = selectedTagID;
			_ctlItems.ShowCount = 15;
			_selView.SelectedViewMode = THOUGHT_VIEWMODE.NO_SELECTION;
			_selMonth1.AlternateTagName = SPHttpUtility.HtmlEncode(selectedTag);
			_selMonth1.PanelVisible = false;
			_ctlItems.CurrentViewMode = THOUGHT_VIEWMODE.NO_SELECTION;
			_ctlItems.ModifiedFirst = null;
			_ctlItems.ModifiedLast = null;
			_ctlTag.UpdateManually();
			_selView.UpdateManually();
			_ctlItems.UpdateManually();
			_selMonth1.UpdateManually();
		}
		catch (Exception)
		{
			throw;
		}
	}

	private void _ctlTag_ShowAllEventHandler(object sender, EventArgs e)
	{
		_ctlTag.ShowAll = true;
		_ctlTag.UpdateManuallyForShowAll();
	}

	internal static DateTime CalcOneMonthLaterUTC(DateTime localFirstDateTimeOfMonth)
	{
		try
		{
			DateTime dateTime = localFirstDateTimeOfMonth.AddMonths(1);
			return SPContext.Current.Web.RegionalSettings.TimeZone.LocalTimeToUTC(dateTime);
		}
		catch (ArgumentOutOfRangeException)
		{
			return SqlDateTime.MaxValue.Value;
		}
	}
}
