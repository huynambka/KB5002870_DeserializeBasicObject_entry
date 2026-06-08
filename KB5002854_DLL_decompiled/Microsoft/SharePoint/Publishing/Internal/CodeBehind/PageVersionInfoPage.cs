using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class PageVersionInfoPage : UnsecuredLayoutsPageBase
{
	private const string BulletGif = "/_layouts/images/bullet.gif";

	private const string CssClass = "ms-descriptiontext";

	private const string StartDate = "PublishingStartDate";

	private const string ExpirationDate = "PublishingExpirationDate";

	private const string ExpirationDate0 = "PublishingExpirationDate0";

	private string pageTitle;

	private string currentVersions;

	private string requestedFileUrl;

	protected HtmlTableCell bodyText;

	public string PageTitle => pageTitle;

	public string CurrentVersions => currentVersions;

	protected override void OnLoad(EventArgs e)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		((UnsecuredLayoutsPageBase)this).OnLoad(e);
		pageTitle = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("PageDetails"));
		requestedFileUrl = SPHttpUtility.UrlKeyValueDecode(HttpContext.Current.Request.QueryString.Get("FileName"));
		SPFile fileFromUrl = GetFileFromUrl(requestedFileUrl);
		PersonalizationScope personalizationScopeFromCurrentQueryString = ConsoleUtilities.GetPersonalizationScopeFromCurrentQueryString();
		((DialogMaster)((Control)(object)this).Page.Master).OkButton.OnClientClick = "doCancel()";
		((DialogMaster)((Control)(object)this).Page.Master).OkButton.Focus();
		if (fileFromUrl != null)
		{
			bodyText.InnerHtml = GenerateDetailsTextFromFile(fileFromUrl, personalizationScopeFromCurrentQueryString);
		}
		else
		{
			bodyText.InnerHtml = "<table width=\"100%\" border=0><tr><td class=\"ms-descriptiontext\">" + SPHttpUtility.HtmlEncode(Resources.GetFormattedString("ErrorPageVersionInfoFileNotFound", requestedFileUrl)) + "</td></tr></table>";
			ULS.SendTraceTag(926431609u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "PageVersionInfo: Could not find SPFile corresponding to the URL {0}", requestedFileUrl);
		}
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "ClientCancelButtonSuppressor", "document.getElementById('CancelButton').style.display = 'none';var cancelButton = document.getElementById('CancelButton');var cancelButtonTd = cancelButton.parentElement;cancelButtonTd.style.display = 'none';");
	}

	private static SPFile GetFileFromUrl(string fileUrl)
	{
		SPWeb web = SPContext.GetContext(HttpContext.Current).Web;
		return web.GetFile(fileUrl);
	}

	private static DateTime GetDateTimeFromVersion(SPListItemVersion version, string fieldName, DateTime defaultDateTime)
	{
		DateTime result = defaultDateTime;
		try
		{
			result = Convert.ToDateTime(version[fieldName], CultureInfo.InvariantCulture);
		}
		catch (ArgumentException)
		{
		}
		catch (NullReferenceException)
		{
		}
		return result;
	}

	private string GenerateDetailsTextFromFile(SPFile myFile, PersonalizationScope scope)
	{
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Invalid comparison between Unknown and I4
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_044b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0451: Invalid comparison between Unknown and I4
		//IL_035e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Invalid comparison between Unknown and I4
		//IL_046b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0471: Invalid comparison between Unknown and I4
		//IL_0363: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected O, but got Unknown
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Invalid comparison between Unknown and I4
		//IL_04fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0505: Invalid comparison between Unknown and I4
		//IL_047f: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Invalid comparison between Unknown and I4
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Invalid comparison between Unknown and I4
		//IL_048b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0490: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Invalid comparison between Unknown and I4
		//IL_0496: Unknown result type (might be due to invalid IL or missing references)
		//IL_0499: Invalid comparison between Unknown and I4
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Invalid comparison between Unknown and I4
		//IL_04af: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b2: Invalid comparison between Unknown and I4
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Invalid comparison between Unknown and I4
		//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cb: Invalid comparison between Unknown and I4
		//IL_04e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e4: Invalid comparison between Unknown and I4
		SPListItem item = myFile.Item;
		if (item == null || myFile == null)
		{
			string result = "<table width=\"100%\" border=0><tr><td class=\"ms-descriptiontext\">" + SPHttpUtility.HtmlEncode(Resources.GetFormattedString("ErrorPageVersionInfoFileNotFound", requestedFileUrl)) + "</td></tr></table>";
			ULS.SendTraceTag(926431610u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "PageVersionInfo: Either SPFile or SPListItem corresponding to the following URL could not be found: {0}", requestedFileUrl);
			return result;
		}
		string checkoutUserName = CommonUtilities.GetCheckoutUserName(myFile);
		SPListItemVersion val = null;
		SPListItemVersion val2 = null;
		string empty = string.Empty;
		empty = (string.IsNullOrEmpty(checkoutUserName) ? Resources.GetFormattedString("PageDetailsCheckedOutNonexistent") : Resources.GetFormattedString("PageDetailsCheckedOutExists", checkoutUserName));
		SPListItemVersionCollection versions = item.Versions;
		foreach (SPListItemVersion item2 in (SPBaseCollection)versions)
		{
			SPListItemVersion val3 = item2;
			if ((int)val3.Level == 1 && (val == null || val3.VersionId > val.VersionId))
			{
				val = val3;
			}
			if ((int)val3.Level == 2 && (val2 == null || val3.VersionId > val2.VersionId))
			{
				val2 = val3;
			}
		}
		if (val2 != null && val != null && val2.VersionId < val.VersionId)
		{
			val2 = null;
		}
		string text = string.Empty;
		string text2 = string.Empty;
		bool flag = false;
		DateTime dateTime = DateTime.MinValue;
		DateTime dateTime2 = DateTime.MinValue;
		DateTime minValue = DateTime.MinValue;
		DateTime minValue2 = DateTime.MinValue;
		minValue2 = myFile.TimeLastModified;
		try
		{
			if (val != null && val.VersionId != myFile.UIVersion)
			{
				flag = true;
				dateTime = ConsoleUtilities.CorrectDate(GetDateTimeFromVersion(val, "PublishingStartDate", DateTime.MinValue));
				dateTime2 = ConsoleUtilities.CorrectDate(GetDateTimeFromVersion(val, "PublishingExpirationDate", DateTime.MinValue));
				minValue = ConsoleUtilities.CorrectDate(GetDateTimeFromVersion(val, "PublishingExpirationDate0", DateTime.MinValue));
				if (minValue > dateTime2)
				{
					dateTime2 = minValue;
				}
				text2 = val.VersionLabel;
			}
			else if ((int)myFile.Level == 1)
			{
				flag = true;
				PublishingPage publishingPage = new PublishingPage(item);
				dateTime = ConsoleUtilities.GetPageStartPublishDate(publishingPage, myFile);
				dateTime2 = publishingPage.EndDate;
				text2 = myFile.UIVersionLabel;
			}
			else
			{
				text = Resources.GetFormattedString("PageDetailsMajorStatusNonexistent");
			}
			if (flag)
			{
				text = Resources.GetFormattedString("PageDetailsMajorStatusLive", text2);
			}
		}
		catch (NullReferenceException)
		{
			ULS.SendTraceTag(1667315253u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "PageVersionInfo: Failed to get page properties for URL {0}", requestedFileUrl);
			text = Resources.GetFormattedString("PageDetailsMajorStatusLiveNoDates", text2);
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(1667315254u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "PageVersionInfo: Failed to get the publishing dates for URL {0}", requestedFileUrl);
			text = Resources.GetFormattedString("PageDetailsMajorStatusLiveNoDates", text2);
		}
		string text3 = string.Empty;
		if (val2 != null && val2.VersionId != myFile.UIVersion)
		{
			text3 = Resources.GetFormattedString("PageDetailsMinorCheckedIn", val2.VersionLabel);
		}
		else if ((int)myFile.Level == 2)
		{
			SPModerationInformation moderationInformation = item.ModerationInformation;
			SPModerationStatusType val4 = (SPModerationStatusType)3;
			if (moderationInformation != null)
			{
				val4 = item.ModerationInformation.Status;
			}
			if (moderationInformation == null || (int)val4 == 3 || (int)val4 == 0)
			{
				text3 = Resources.GetFormattedString("PageDetailsMinorCheckedIn", myFile.UIVersionLabel);
			}
			else if ((int)val4 == 2)
			{
				text3 = Resources.GetFormattedString("PageDetailsMinorPending", myFile.UIVersionLabel);
			}
			else if ((int)val4 == 4)
			{
				text3 = Resources.GetFormattedString("PageDetailsMinorScheduled", myFile.UIVersionLabel);
			}
			else if ((int)val4 == 1)
			{
				text3 = Resources.GetFormattedString("PageDetailsMinorDenied", myFile.UIVersionLabel);
			}
		}
		else
		{
			text3 = Resources.GetFormattedString("PageDetailsMinorNonexistent");
		}
		currentVersions = Resources.GetFormattedString("PageDetailsCurrentVersions");
		string text4 = string.Empty;
		if (scope == PersonalizationScope.User)
		{
			text4 = Resources.GetFormattedString("PageDetailsLastModifiedStatusPersonal");
		}
		else if ((int)myFile.Level == 1)
		{
			text4 = Resources.GetFormattedString("PageDetailsLastModifiedStatusMajor");
		}
		else if ((int)myFile.Level == 2)
		{
			SPModerationInformation moderationInformation2 = item.ModerationInformation;
			SPModerationStatusType val5 = (SPModerationStatusType)3;
			if (moderationInformation2 != null)
			{
				val5 = item.ModerationInformation.Status;
			}
			if (moderationInformation2 == null || (int)val5 == 3)
			{
				text4 = Resources.GetFormattedString("PageDetailsLastModifiedStatusMinor");
			}
			else if ((int)val5 == 2)
			{
				text4 = Resources.GetFormattedString("PageDetailsLastModifiedStatusPending");
			}
			else if ((int)val5 == 4)
			{
				text4 = Resources.GetFormattedString("PageDetailsLastModifiedStatusScheduled");
			}
			else if ((int)val5 == 1)
			{
				text4 = Resources.GetFormattedString("PageDetailsLastModifiedStatusDenied");
			}
		}
		else if ((int)myFile.Level == 255)
		{
			text4 = Resources.GetFormattedString("PageDetailsLastModifiedStatusCheckedOut");
		}
		string formattedString = Resources.GetFormattedString("PageDetailsLastModifiedDate", SPUtility.FormatDate(ConsoleUtilities.ContextualWeb, minValue2, (SPDateFormat)0));
		string text5 = "<table width=\"100%\" border=0><tr><td colspan=4 class=\"ms-descriptiontext\">" + SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(text4) + "</td></tr><tr><td colspan=4 style=\"height:7px\"></td></tr><tr><td colspan=4 class=\"ms-descriptiontext\">" + SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(formattedString) + "</td></tr><tr><td colspan=4 style=\"height:7px\"></td></tr><tr><td colspan=4 class=\"ms-descriptiontext\">" + SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(currentVersions) + "</td></tr><tr><td colspan=4 style=\"height:7px\"></td></tr><tr><td align=center class=\"ms-descriptiontext\">&nbsp;<img alt=\"\" src=\"/_layouts/images/bullet.gif\">&nbsp;</td><td colspan=3 class=\"ms-descriptiontext\">" + SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(text) + "</td></tr>";
		SPList parentList = item.ParentList;
		if (flag && parentList != null && parentList.EnableMinorVersions && ScheduledItem.GetIsSchedulingEnabledOnList(parentList))
		{
			text5 += "<tr rowspan=2><td></td><td colspan=3><table cellpadding=0 cellspacing=0 border=0>";
			if (dateTime == DateTime.MinValue)
			{
				string text6 = text5;
				text5 = text6 + "<tr><td></td><td align=center class=\"ms-descriptiontext\">&nbsp;<img alt=\"\" src=\"/_layouts/images/bullet.gif\">&nbsp;&nbsp;</td><td class=\"ms-descriptiontext\">" + SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(Resources.GetFormattedString("VersionInfoPublishedDate")) + "</td><td>&nbsp;</td><td align=\"left\" class=\"ms-descriptiontext\">" + SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(Resources.GetFormattedString("PageDetailsNoPublishDate")) + "</td></tr>";
			}
			else
			{
				string text7 = text5;
				text5 = text7 + "<tr><td></td><td align=center class=\"ms-descriptiontext\">&nbsp;<img alt=\"\" src=\"/_layouts/images/bullet.gif\">&nbsp;&nbsp;</td><td class=\"ms-descriptiontext\">" + SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(Resources.GetFormattedString("VersionInfoPublishedDate")) + "</td><td>&nbsp;</td><td align=\"left\" class=\"ms-descriptiontext\">" + SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(SPUtility.FormatDate(ConsoleUtilities.ContextualWeb, ConsoleUtilities.CorrectDate(dateTime.ToLocalTime()), (SPDateFormat)0)) + "</td></tr>";
			}
			if (dateTime2 == ScheduledItem.NeverEndDate || dateTime2 == DateTime.MinValue)
			{
				string text8 = text5;
				text5 = text8 + "<tr><td></td><td align=center class=\"ms-descriptiontext\">&nbsp;<img alt=\"\" src=\"/_layouts/images/bullet.gif\">&nbsp;&nbsp;</td><td class=\"ms-descriptiontext\">" + SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(Resources.GetFormattedString("VersionInfoEndDate")) + "</td><td>&nbsp;</td><td align=\"left\" class=\"ms-descriptiontext\">" + SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(Resources.GetFormattedString("PageDetailsNoExpireDate")) + "</td></tr>";
			}
			else
			{
				string text9 = text5;
				text5 = text9 + "<tr><td></td><td align=center class=\"ms-descriptiontext\">&nbsp;<img alt=\"\" src=\"/_layouts/images/bullet.gif\">&nbsp;&nbsp;</td><td class=\"ms-descriptiontext\">" + SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(Resources.GetFormattedString("VersionInfoEndDate")) + "</td><td>&nbsp;</td><td align=\"left\" class=\"ms-descriptiontext\">" + SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(SPUtility.FormatDate(ConsoleUtilities.ContextualWeb, ConsoleUtilities.CorrectDate(dateTime2.ToLocalTime()), (SPDateFormat)0)) + "</td></tr>";
			}
			text5 += "</table></td></tr>";
		}
		string text10 = text5;
		text5 = text10 + "<tr><td colspan=4 style=\"height:7px\"></td></tr><tr><td align=center class=\"ms-descriptiontext\">&nbsp;<img alt=\"\" src=\"/_layouts/images/bullet.gif\">&nbsp;</td><td colspan=3 class=\"ms-descriptiontext\">" + SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(text3) + "</td></tr><tr><td colspan=4 style=\"height:7px\"></td></tr><tr><td align=center class=\"ms-descriptiontext\">&nbsp;<img alt=\"\" src=\"/_layouts/images/bullet.gif\">&nbsp;</td><td colspan=3 class=\"ms-descriptiontext\">" + SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(empty) + "</td></tr>";
		try
		{
			PublishingPage publishingPage2 = new PublishingPage(item);
			SPFile val6 = null;
			if (!string.IsNullOrEmpty(publishingPage2.LayoutUrl.Url))
			{
				val6 = CommonUtilities.GetFileFromUrl(publishingPage2.LayoutUrl.Url, ConsoleUtilities.ContextualSite);
				if (val6 != null && val6.Exists)
				{
					string text11 = (string.IsNullOrEmpty(val6.Title) ? val6.Name : val6.Title);
					text5 = text5 + "<tr><td colspan=4 style=\"height:7px\"></td></tr><tr><td colspan=4 class=\"ms-descriptiontext\">" + SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(Resources.GetFormattedString("PageVersionInfoSelectedLayout", text11)) + "</td></tr>";
					val6.ParentFolder.ParentWeb.Close();
				}
			}
		}
		catch (NullReferenceException)
		{
			ULS.SendTraceTag(1667315255u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "PageVersionInfo: Failed to get page layout information for {0}", requestedFileUrl);
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(1667315256u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "PageVersionInfo: Failed to get file for URL {0}", requestedFileUrl);
		}
		return text5 + "</table>";
	}
}
