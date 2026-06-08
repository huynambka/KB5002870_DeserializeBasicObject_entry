using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.IO.Packaging;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.SocialData;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.UserProfiles.AdminUI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ManageSocialItemsPage : ProfileAdminPage
{
	private const int MAX_RETRIEVED_PAGE = 1;

	protected PeopleEditor peopleEditor1;

	protected SPGridView gridView1;

	protected SPGridViewPager gridViewPager1;

	protected DateTimeControl dtcFrom;

	protected DateTimeControl dtcTo;

	protected DropDownListLoc listKind;

	protected ButtonLoc btnSearch;

	protected TextBoxLoc txtContain;

	protected TextBoxLoc txtURL;

	protected ToolBar toolBar1;

	protected ToolBarButton tbbDelete;

	protected Label lblDateError;

	protected CustomValidator vldUser;

	protected CustomValidator vldUri;

	protected Label lblMsg;

	protected LinkButton lnkBtnDownload;

	private List<ManageSocialData> _dt = new List<ManageSocialData>();

	private UserProfile _userDataOwner;

	private Uri _url;

	private DateTime? _dateFrom = null;

	private DateTime? _dateTo = null;

	private int _checkedCountTotal;

	private int _checkedCountPerPage;

	private readonly DateTime C_DATE_MIN = new DateTime(1753, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);

	private readonly DateTime C_DATE_MAX = new DateTime(8900, 12, 31, 23, 59, 59, 999, DateTimeKind.Utc);

	private SocialTagManager CurrentTagManager => new SocialTagManager();

	private SocialCommentManager CurrentCommentManager => new SocialCommentManager();

	protected override void OnPreInit(EventArgs e)
	{
		((LayoutsPageBase)this).OnPreInit(e);
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (!((Page)(object)this).IsPostBack)
		{
			listKind.Items.Clear();
			listKind.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)7924), "t"));
			listKind.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)7925), "n"));
			listKind.SelectedIndex = 0;
		}
		btnSearch.Click += btnSearch_Click;
		((EntityEditor)peopleEditor1).AllowEmpty = true;
		((EntityEditor)peopleEditor1).ValidatorEnabled = true;
		((EntityEditor)peopleEditor1).MultiSelect = false;
		peopleEditor1.SelectionSet = "User";
		((Control)(object)peopleEditor1).EnableViewState = false;
		((GridView)(object)gridView1).RowDataBound += gridView1_RowDataBound;
		((BaseDataBoundControl)(object)gridView1).DataBound += gridView1_DataBound;
		gridViewPager1.ClickNext += gridViewPager1_ClickNext;
		gridViewPager1.ClickPrevious += gridViewPager1_ClickPrevious;
		tbbDelete = new ToolBarButton();
		tbbDelete.ToolBarButtonClick += tbbDelete_ToolBarButtonClick;
		tbbDelete.Text = StringResourceManager.GetString((LocStringId)7913);
		tbbDelete.ImageUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "delitem.gif");
		toolBar1.Controls.Add(tbbDelete);
		toolBar1.Controls.Add(new ToolBarSeparator());
		vldUser.EnableClientScript = false;
		vldUser.ServerValidate += vldUser_ServerValidate;
		vldUri.CssClass = "ms-error";
		vldUri.EnableClientScript = false;
		vldUri.ErrorMessage = StringResourceManager.GetString((LocStringId)7923);
		vldUri.ServerValidate += vldUri_ServerValidate;
		vldUri.CssClass = "ms-error";
		dtcFrom.AutoPostBack = false;
		dtcFrom.DateOnly = true;
		dtcTo.AutoPostBack = false;
		dtcTo.DateOnly = true;
		lblDateError.CssClass = "ms-error";
		lblMsg.Visible = false;
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DeprecateTagsAndNotesExport))
		{
			ULS.SendTraceTag(6354388u, ULSCat.msoulscat_MOSS_SocialData, ULSTraceLevel.Medium, "Deprecating the Tags and Notes Export is ON.");
			lnkBtnDownload.Visible = true;
		}
		else
		{
			ULS.SendTraceTag(6354389u, ULSCat.msoulscat_MOSS_SocialData, ULSTraceLevel.Medium, "Deprecating the Tags and Notes Export is OFF.");
			lnkBtnDownload.Visible = false;
		}
	}

	private void gridViewPager1_ClickPrevious(object sender, EventArgs e)
	{
		storeCheckedStateInDataSourceWhen(isMovingPage: true);
		((BaseDataBoundControl)(object)gridView1).DataSource = _dt;
		((Control)(object)gridView1).DataBind();
	}

	private void gridViewPager1_ClickNext(object sender, EventArgs e)
	{
		storeCheckedStateInDataSourceWhen(isMovingPage: true);
		((BaseDataBoundControl)(object)gridView1).DataSource = _dt;
		((Control)(object)gridView1).DataBind();
	}

	protected void btnSearch_Click(object sender, EventArgs e)
	{
		((BaseDataBoundControl)(object)gridView1).DataSource = _dt;
		_dt.Clear();
		lblMsg.Visible = false;
		((GridView)(object)gridView1).PageIndex = 0;
		_checkedCountPerPage = 0;
		_checkedCountTotal = 0;
		bool flag = false;
		if (((EntityEditor)peopleEditor1).Entities.Count == 0 && string.IsNullOrEmpty(txtURL.Text))
		{
			vldUser.ErrorMessage = StringResourceManager.GetString((LocStringId)7921);
			vldUser.IsValid = false;
			flag = true;
		}
		if (!((EntityEditor)peopleEditor1).IsValid)
		{
			flag = true;
		}
		if (!vldUser.IsValid || !vldUri.IsValid)
		{
			flag = true;
		}
		bool flag2 = false;
		if (!dtcFrom.IsDateEmpty)
		{
			if (dtcFrom.IsValid)
			{
				_dateFrom = SPContext.Current.Web.RegionalSettings.TimeZone.LocalTimeToUTC(dtcFrom.SelectedDate);
			}
			else
			{
				flag2 = true;
				lblDateError.Text = dtcFrom.ErrorMessage;
			}
		}
		if (!dtcTo.IsDateEmpty)
		{
			if (dtcTo.IsValid)
			{
				_dateTo = SPContext.Current.Web.RegionalSettings.TimeZone.LocalTimeToUTC(dtcTo.SelectedDate);
				_dateTo = _dateTo.Value.AddDays(1.0);
			}
			else
			{
				flag2 = true;
				lblDateError.Text = dtcTo.ErrorMessage;
			}
		}
		if (flag2)
		{
			flag = true;
		}
		else
		{
			lblDateError.Text = null;
		}
		if (flag)
		{
			((Control)(object)gridView1).DataBind();
			return;
		}
		if (_dateFrom.HasValue && !_dateTo.HasValue)
		{
			_dateTo = C_DATE_MAX;
		}
		if (!_dateFrom.HasValue && _dateTo.HasValue)
		{
			_dateFrom = C_DATE_MIN;
		}
		int pageSize = ((GridView)(object)gridView1).PageSize;
		if (_url == null)
		{
			getSocialItemByUser(pageSize);
		}
		else
		{
			getSocialItemByURL();
		}
		if (_dt.Count >= pageSize)
		{
			DateTime lastModified = _dt[checked(_dt.Count - 1)].LastModified;
			DateTime lastModified2 = _dt[0].LastModified;
			DateTime dateTime = SPContext.Current.Web.RegionalSettings.TimeZone.UTCToLocalTime(lastModified);
			DateTime dateTime2 = SPContext.Current.Web.RegionalSettings.TimeZone.UTCToLocalTime(lastModified2);
			string text = SPUtility.FormatDate(SPContext.Current.Web, dateTime, (SPDateFormat)1);
			string text2 = SPUtility.FormatDate(SPContext.Current.Web, dateTime2, (SPDateFormat)1);
			lblMsg.Text = WCUtil.Text(true, (LocStringId)7912, pageSize.ToString(CultureInfo.InvariantCulture), text, text2);
			lblMsg.Visible = true;
		}
		((Control)(object)gridView1).DataBind();
	}

	protected void downloadLink_Click(object sender, EventArgs e)
	{
		ULS.SendTraceTag(6354390u, ULSCat.msoulscat_MOSS_SocialData, ULSTraceLevel.Medium, "Tags and Notes: download link start.");
		SPUserEngagement.WriteLog("TagsAndNotesDownloadLinkClicked", (Dictionary<string, object>)null);
		try
		{
			((Page)(object)this).Response.Clear();
			((Page)(object)this).Response.ContentType = "application/octet-stream";
			string value = "Attachment; Filename=\"SocialTagsAndNotes.zip\"";
			((Page)(object)this).Response.AppendHeader("Content-Disposition", value);
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (Package package = Package.Open(memoryStream, FileMode.OpenOrCreate))
				{
					PackagePart packagePart = package.CreatePart(new Uri("/Notes.txt", UriKind.Relative), "text/plain", CompressionOption.Normal);
					CurrentCommentManager.ExportComments(packagePart.GetStream());
					PackagePart packagePart2 = package.CreatePart(new Uri("/Tags.txt", UriKind.Relative), "text/plain", CompressionOption.Normal);
					CurrentTagManager.ExportTags(packagePart2.GetStream());
				}
				((Page)(object)this).Response.AppendHeader("Content-Length", memoryStream.Length.ToString("G", CultureInfo.InvariantCulture));
				memoryStream.WriteTo(((Page)(object)this).Response.OutputStream);
			}
			((Page)(object)this).Response.Flush();
			SPUserEngagement.WriteLog("TagsAndNotesDownloadSuccess", (Dictionary<string, object>)null);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(6354391u, ULSCat.msoulscat_MOSS_SocialData, ex, "Tags and Notes: download link has an exception.");
		}
		ULS.SendTraceTag(6354392u, ULSCat.msoulscat_MOSS_SocialData, ULSTraceLevel.Medium, "Tags and Notes: download link end.");
	}

	private void tbbDelete_ToolBarButtonClick(object sender, ToolBarButtonClickEventArgs e)
	{
		storeCheckedStateInDataSourceWhen(isMovingPage: false);
		checked
		{
			for (int num = _dt.Count - 1; num > -1; num--)
			{
				if (_dt[num].DeleteChecked)
				{
					deleteSocialItem(_dt[num]);
					_dt.RemoveAt(num);
				}
			}
			_checkedCountPerPage = 0;
			_checkedCountTotal = 0;
			((GridView)(object)gridView1).PageIndex = 0;
			((BaseDataBoundControl)(object)gridView1).DataSource = _dt;
			((Control)(object)gridView1).DataBind();
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		if (SPContext.Current.Site.WebApplication.IsAdministrationWebApplication)
		{
			peopleEditor1.ForceClaims = true;
		}
		((LayoutsPageBase)this).OnLoad(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		dtcFrom.IsValid = true;
		dtcTo.IsValid = true;
		base.OnPreRender(e);
		string text = "CreateCounter";
		if (!SPPageContentManager.IsClientScriptBlockRegistered(((Control)(object)this).Page, ((object)this).GetType(), text))
		{
			string text2 = "function CreateCounter(n){return function(state){return n += (state==undefined ? 0:(state ? 1:-1));}}";
			SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), text, text2);
		}
		string text3 = "CountUpDown";
		if (!SPPageContentManager.IsClientScriptBlockRegistered(((Control)(object)this).Page, ((object)this).GetType(), text3))
		{
			string text4 = $"var CountUpDown=CreateCounter({_checkedCountPerPage});var CountUpDownTotal=CreateCounter({_checkedCountTotal});";
			SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), text3, text4);
		}
		if (((GridView)(object)gridView1).HeaderRow != null)
		{
			CheckBox checkBox = (CheckBox)((GridView)(object)gridView1).HeaderRow.FindControl("checkBoxAll");
			string text5 = "ClickDelChk";
			if (!SPPageContentManager.IsClientScriptBlockRegistered(((Control)(object)this).Page, ((object)this).GetType(), text5))
			{
				string text6 = $"function ClickDelChk(state){{ var cnt=CountUpDown(state);CountUpDownTotal(state);var ctrl=document.getElementById('{checkBox.ClientID}');if(cnt==0){{ctrl.checked=false;}}else if(cnt=={((GridView)(object)gridView1).Rows.Count}){{ctrl.checked=true;}}else{{ctrl.checked=false;}}return cnt;}}";
				SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), text5, text6);
			}
		}
		string text7 = "ToggleAllCheckBoxFunc";
		if (!SPPageContentManager.IsClientScriptBlockRegistered(((Control)(object)this).Page, ((object)this).GetType(), text7))
		{
			string text8 = "function ToggleAllCheckBox(checkedState){if(checkedState){CountUpDown=CreateCounter(" + ((GridView)(object)gridView1).PageSize + ");}else{CountUpDown=CreateCounter(0);} if(checkBoxIDs!=null){for(var i=0;i<checkBoxIDs.length;i++){var chk=document.getElementById(checkBoxIDs[i]);if(chk!=null){if(chk.checked!=checkedState){CountUpDownTotal(checkedState);chk.checked=checkedState;}}}}}";
			SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), text7, text8);
		}
		tbbDelete.ClientOnClickScript = "var cnt=CountUpDownTotal(undefined);if(cnt==0){return false;} return confirm('" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)5837)) + "');";
	}

	private void gridView1_RowDataBound(object sender, GridViewRowEventArgs e)
	{
		if (e.Row.RowType == DataControlRowType.DataRow)
		{
			ManageSocialData manageSocialData = (ManageSocialData)e.Row.DataItem;
			Label label = (Label)e.Row.FindControl("lblData");
			Label label2 = (Label)e.Row.FindControl("lblKind");
			if (manageSocialData.Kind == SocialItemKind.Note)
			{
				label.Text = manageSocialData.Note;
				label2.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7927));
			}
			else if (manageSocialData.Kind == SocialItemKind.Tag)
			{
				label.Text = manageSocialData.Tag;
				label2.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7926));
			}
		}
	}

	private void gridView1_DataBound(object sender, EventArgs e)
	{
		bool flag = true;
		checked
		{
			foreach (GridViewRow row in ((GridView)(object)gridView1).Rows)
			{
				CheckBox checkBox = (CheckBox)row.FindControl("checkBox1");
				SPPageContentManager.RegisterArrayDeclaration((Page)(object)this, "checkBoxIDs", "'" + checkBox.ClientID + "'");
				int index = ((GridView)(object)gridView1).PageIndex * ((GridView)(object)gridView1).PageSize + row.RowIndex;
				if (!_dt[index].DeleteChecked)
				{
					flag = false;
				}
				else
				{
					_checkedCountPerPage++;
				}
			}
			if (((GridView)(object)gridView1).HeaderRow != null)
			{
				CheckBox checkBox2 = (CheckBox)((GridView)(object)gridView1).HeaderRow.FindControl("checkBoxAll");
				if (checkBox2 != null)
				{
					checkBox2.Attributes.Add("onclick", "ToggleAllCheckBox(this.checked);");
					checkBox2.Checked = ((GridView)(object)gridView1).Rows.Count != 0 && flag;
				}
			}
		}
	}

	private void deleteSocialItem(ManageSocialData delTarget)
	{
		switch (delTarget.Kind)
		{
		case SocialItemKind.Tag:
		{
			Guid termId = new Guid(delTarget.TagID);
			UserProfile userProfile = ProfileAdminPage.CurrentUserProfileManager.GetUserProfile(delTarget.RecordId);
			CurrentTagManager.DeleteTag(userProfile, new Uri(delTarget.URL), termId);
			break;
		}
		case SocialItemKind.Note:
			CurrentCommentManager.DeleteComment(delTarget.CommentID, fRequireCredential: false);
			break;
		}
	}

	private void getSocialItemByUser(int top)
	{
		if (listKind.SelectedIndex == 0)
		{
			SocialTag[] tags = CurrentTagManager.GetTags(_userDataOwner, top, 0, includePrivate: true, _dateFrom, _dateTo);
			SocialTag[] array = tags;
			foreach (SocialTag st in array)
			{
				ManageSocialData manageSocialData = buildSocialItemFrom(st, null, txtContain.Text);
				if (manageSocialData != null)
				{
					_dt.Add(manageSocialData);
				}
			}
		}
		if (listKind.SelectedIndex == 1)
		{
			SocialComment[] comments = CurrentCommentManager.GetComments(_userDataOwner, top, 0, _dateFrom, _dateTo);
			SocialComment[] array2 = comments;
			foreach (SocialComment sc in array2)
			{
				ManageSocialData manageSocialData2 = buildSocialItemFrom(sc, null, txtContain.Text);
				if (manageSocialData2 != null)
				{
					_dt.Add(manageSocialData2);
				}
			}
		}
		_dt.Sort((ManageSocialData t1, ManageSocialData t2) => DateTime.Compare(t2.LastModified, t1.LastModified));
	}

	private void getSocialItemByURL()
	{
		Uri url = new Uri(_url.AbsoluteUri);
		if (listKind.SelectedIndex == 0)
		{
			SocialTag[] tags = CurrentTagManager.GetTags(url, _userDataOwner, _dateFrom, _dateTo);
			SocialTag[] array = tags;
			foreach (SocialTag st in array)
			{
				ManageSocialData manageSocialData = buildSocialItemFrom(st, null, txtContain.Text);
				if (manageSocialData != null)
				{
					_dt.Add(manageSocialData);
				}
			}
		}
		if (listKind.SelectedIndex == 1)
		{
			SocialComment[] comments = CurrentCommentManager.GetComments(url, _userDataOwner, _dateFrom, _dateTo);
			SocialComment[] array2 = comments;
			foreach (SocialComment sc in array2)
			{
				ManageSocialData manageSocialData2 = buildSocialItemFrom(sc, null, txtContain.Text);
				if (manageSocialData2 != null)
				{
					_dt.Add(manageSocialData2);
				}
			}
		}
		_dt.Sort((ManageSocialData t1, ManageSocialData t2) => DateTime.Compare(t2.LastModified, t1.LastModified));
	}

	private static ManageSocialData buildSocialItemFrom(SocialTag st, string baseUrl, string keyword)
	{
		if (!string.IsNullOrEmpty(baseUrl) && !st.Url.AbsoluteUri.StartsWith(baseUrl, StringComparison.InvariantCultureIgnoreCase))
		{
			return null;
		}
		if (!string.IsNullOrEmpty(keyword) && -1 == st.Term.Name.IndexOf(keyword, StringComparison.InvariantCultureIgnoreCase))
		{
			return null;
		}
		ManageSocialData manageSocialData = new ManageSocialData();
		manageSocialData.Kind = SocialItemKind.Tag;
		manageSocialData.TagID = st.Term.Id.ToString();
		manageSocialData.Tag = SocialUIHelper.GetHierarchicalRepresentation(st.Term);
		manageSocialData.Title = (string.IsNullOrEmpty(st.Title) ? st.Url.ToString() : st.Title);
		manageSocialData.URL = st.Url.AbsoluteUri;
		manageSocialData.LastModified = st.LastModifiedTime;
		manageSocialData.IsPrivate = st.IsPrivate;
		manageSocialData.DisplayName = st.Owner.DisplayName;
		manageSocialData.RecordId = st.Owner.RecordId;
		return manageSocialData;
	}

	private static ManageSocialData buildSocialItemFrom(SocialComment sc, string baseUrl, string keyword)
	{
		if (baseUrl != null && !sc.Url.AbsoluteUri.StartsWith(baseUrl, StringComparison.InvariantCultureIgnoreCase))
		{
			return null;
		}
		string plainTextFromComment = getPlainTextFromComment(sc.Comment);
		if (!string.IsNullOrEmpty(keyword) && !string.IsNullOrEmpty(plainTextFromComment) && -1 == plainTextFromComment.IndexOf(keyword, StringComparison.InvariantCultureIgnoreCase))
		{
			return null;
		}
		ManageSocialData manageSocialData = new ManageSocialData();
		manageSocialData.Kind = SocialItemKind.Note;
		manageSocialData.LastModified = sc.LastModifiedTime;
		manageSocialData.Title = (string.IsNullOrEmpty(sc.Title) ? sc.Url.AbsoluteUri : sc.Title);
		manageSocialData.URL = sc.Url.AbsoluteUri;
		manageSocialData.Note = plainTextFromComment;
		manageSocialData.CommentID = sc.CommentID;
		manageSocialData.IsPrivate = false;
		manageSocialData.DisplayName = sc.Owner.DisplayName;
		manageSocialData.RecordId = sc.Owner.RecordId;
		return manageSocialData;
	}

	private static string getPlainTextFromComment(string targetStr)
	{
		Regex regex = new Regex("<.*?>", RegexOptions.Singleline);
		if (!string.IsNullOrEmpty(targetStr))
		{
			return regex.Replace(targetStr, "");
		}
		return string.Empty;
	}

	private void storeCheckedStateInDataSourceWhen(bool isMovingPage)
	{
		checked
		{
			foreach (GridViewRow row in ((GridView)(object)gridView1).Rows)
			{
				CheckBox checkBox = (CheckBox)row.FindControl("checkbox1");
				int index = ((!isMovingPage) ? (((GridView)(object)gridView1).PageIndex * ((GridView)(object)gridView1).PageSize + row.RowIndex) : (gridView1.PreviousPageIndex * ((GridView)(object)gridView1).PageSize + row.RowIndex));
				bool deleteChecked = _dt[index].DeleteChecked;
				if (deleteChecked != checkBox.Checked)
				{
					_checkedCountTotal += (checkBox.Checked ? 1 : (-1));
				}
				_dt[index].DeleteChecked = checkBox.Checked;
			}
		}
	}

	protected override void OnError(EventArgs e)
	{
		((TemplateControl)(object)this).OnError(e);
		Exception lastError = ((Page)(object)this).Server.GetLastError();
		ULS.SendTraceTag(1702063922u, ULSCat.msoulscat_MOSS_SocialData, ULSTraceLevel.High, "Exception in ManageSocialItemsPage. : {0}.", lastError);
		((Page)(object)this).Server.ClearError();
		if (lastError is SqlException)
		{
			ErrorUtility.RedirectToStandardErrorPage(StringResourceManager.GetString((LocStringId)7928));
		}
		else
		{
			ErrorUtility.RedirectToStandardErrorPage(StringResourceManager.GetString((LocStringId)7929));
		}
	}

	private void vldUser_ServerValidate(object source, ServerValidateEventArgs args)
	{
		UserProfileManager currentUserProfileManager = ProfileAdminPage.CurrentUserProfileManager;
		try
		{
			_userDataOwner = currentUserProfileManager.GetUserProfile(args.Value);
			args.IsValid = true;
		}
		catch (UserNotFoundException)
		{
			vldUser.ErrorMessage = StringResourceManager.GetString((LocStringId)7922);
			args.IsValid = false;
		}
	}

	private void vldUri_ServerValidate(object source, ServerValidateEventArgs args)
	{
		try
		{
			_url = new Uri(args.Value);
			args.IsValid = true;
		}
		catch (UriFormatException)
		{
			args.IsValid = false;
		}
	}

	protected override object SaveViewState()
	{
		object obj = ((Control)(object)this).SaveViewState();
		return new object[3] { obj, _dt, _checkedCountTotal };
	}

	protected override void LoadViewState(object savedState)
	{
		if (savedState != null)
		{
			object[] array = (object[])savedState;
			if (array[0] != null)
			{
				((Control)(object)this).LoadViewState(array[0]);
			}
			if (array[1] != null)
			{
				_dt = (List<ManageSocialData>)array[1];
			}
			if (array[2] != null)
			{
				_checkedCountTotal = (int)array[2];
			}
		}
	}
}
