using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.WebControls;
using Microsoft.Office.Server.WebControls.FieldTypes;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class PageSettingsPage : BasePageSettingsPage
{
	private const int IntervalUnitDay = 0;

	private const int IntervalUnitWeek = 1;

	private const int IntervalUnitMonth = 2;

	private const int IntervalUnitYear = 3;

	protected RadioButton selectContactRadioButton;

	protected RadioButton enterContactRadioButton;

	protected TextBox localContactNameTextBox;

	protected TextBox localContactEmailTextBox;

	protected Label createdByLabel;

	protected Label createdDateLabel;

	protected Label lastModifiedByLabel;

	protected Label lastModifiedDateLabel;

	protected InputFormSection titleanddescriptionSection;

	protected InputFormSection contactSection;

	protected InputFormSection historicaldetailSection;

	protected InputFormSection scheduleSection;

	protected InputFormSection layoutTemplateSection;

	protected RadioButton startOnFollowingRadioButton;

	protected RadioButton startImmediateRadioButton;

	protected DateTimeControl startDateTimeControl;

	protected RadioButton expireNeverRadioButton;

	protected RadioButton expireOnFollowingRadioButton;

	protected DateTimeControl expiryDateTimeControl;

	protected HtmlInputButton checkSpellingButton;

	protected InputFormSection audienceSection;

	protected AudienceEditor audienceControl;

	protected PeopleEditor userpicker;

	protected AssetUrlSelector localContactImageSelector;

	protected DelegateValidationControl localContactImageValidation;

	protected CheckBox sendContentReviewRequestCheckBox;

	protected CheckBox notifyPageContactCheckBox;

	protected TextBox requestIntervalTextBox;

	protected DropDownList requestIntervalUnitList;

	protected TextBox endNotifyTimeTextBox;

	protected DropDownList scheduleEndNotifyDateUnitList;

	protected RequiredFieldValidator requestIntervalTextBoxRequiredValidator;

	protected RequiredFieldValidator endNotifyTimeTextBoxRequiredValidator;

	protected RangeValidator requestIntervalTextBoxRangeValidator;

	protected RangeValidator endNotifyTimeTextBoxRangeValidator;

	protected Control invalidPageLayoutWarning;

	protected DelegateValidationControl scheduleValidation;

	public static readonly SPBasePermissions RequiredRightsMask = (SPBasePermissions)4;

	protected override SPBasePermissions RightsRequired => RequiredRightsMask;

	private string LocalContactImageUrl
	{
		get
		{
			string assetUrl = localContactImageSelector.AssetUrl;
			return assetUrl.Trim();
		}
	}

	public PageSettingsPage()
	{
		((LayoutsPageBase)this).RightsCheckMode = (RightsCheckModes)0;
	}

	private void ScheduleValidationCallback(DelegateValidationControl validationControl)
	{
		if (((Control)(object)scheduleSection).Visible)
		{
			bool flag = true;
			string errorMessage = null;
			DateTime startDateInputInUtc = GetStartDateInputInUtc();
			DateTime endDateInputInUtc = GetEndDateInputInUtc();
			if (startDateInputInUtc == DateTime.MaxValue)
			{
				errorMessage = Resources.GetString("ErrorStartDateInvalid");
				flag = false;
			}
			if (flag && endDateInputInUtc == DateTime.MaxValue)
			{
				errorMessage = Resources.GetString("ErrorExpiryDateInvalid");
				flag = false;
			}
			if (flag && !ScheduledItem.IsNeverEndDate(endDateInputInUtc) && startDateInputInUtc.CompareTo(endDateInputInUtc) >= 0)
			{
				errorMessage = Resources.GetString("ErrorStartDateAfterEndDate");
				flag = false;
			}
			if (startOnFollowingRadioButton.Checked && flag && (startDateTimeControl.IsDateEmpty || startDateInputInUtc.CompareTo(DateTime.UtcNow) < 0))
			{
				errorMessage = Resources.GetString("ErrorStartDateInvalid");
				flag = false;
			}
			if (expireOnFollowingRadioButton.Checked && ((flag && endDateInputInUtc.CompareTo(DateTime.UtcNow) < 0) || expiryDateTimeControl.IsDateEmpty))
			{
				errorMessage = Resources.GetString("ErrorInvalidEndDate");
				flag = false;
			}
			validationControl.IsValid = flag;
			if (!flag)
			{
				validationControl.ErrorMessage = errorMessage;
			}
		}
	}

	private void LocalContactImageValidationCallback(DelegateValidationControl validationControl)
	{
		if (!((Control)(object)contactSection).Visible)
		{
			return;
		}
		bool flag = true;
		string errorMessage = null;
		string localContactImageUrl = LocalContactImageUrl;
		if (!string.IsNullOrEmpty(localContactImageUrl))
		{
			SPSite site = base.CurrentPublishingWeb.Web.Site;
			bool catchAccessDeniedException = site.CatchAccessDeniedException;
			site.CatchAccessDeniedException = false;
			try
			{
				SPFile fileFromUrl = CommonUtilities.GetFileFromUrl(localContactImageUrl, base.CurrentPublishingWeb.Web.Site);
				if (!fileFromUrl.Exists)
				{
					flag = false;
					errorMessage = Resources.GetString("ErrorInvalidLocalContactImageUrl");
				}
				else
				{
					fileFromUrl.ParentFolder.ParentWeb.Close();
				}
			}
			catch (UnauthorizedAccessException)
			{
				flag = false;
				errorMessage = Resources.GetString("ErrorInvalidLocalContactImageUrl");
			}
			finally
			{
				site.CatchAccessDeniedException = catchAccessDeniedException;
			}
		}
		validationControl.IsValid = flag;
		if (!flag)
		{
			validationControl.ErrorMessage = errorMessage;
		}
	}

	protected sealed override bool NameChanged(string originalName, out string newName)
	{
		if (((Control)(object)titleanddescriptionSection).Visible)
		{
			newName = base.PageName;
			return !originalName.Equals(newName, StringComparison.Ordinal);
		}
		newName = string.Empty;
		return false;
	}

	protected sealed override bool SavePage(PublishingPage page, bool nameChanged, string newName)
	{
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Expected O, but got Unknown
		if (!base.SavePage(page, nameChanged, newName))
		{
			return false;
		}
		try
		{
			bool flag = true;
			if (nameChanged)
			{
				page = PublishingPage.RenamePage(page, newName);
			}
			if (((Control)(object)titleanddescriptionSection).Visible)
			{
				SetBasePageProperties(page);
			}
			if (((Control)(object)layoutTemplateSection).Visible)
			{
				page.Layout = GetCurrentlySelectedLayout();
			}
			if (((Control)(object)scheduleSection).Visible)
			{
				DateTime startDateInputInUtc = GetStartDateInputInUtc();
				DateTime endDateInputInUtc = GetEndDateInputInUtc();
				page.StartDate = startDateInputInUtc;
				page.EndDate = endDateInputInUtc;
				if (expireNeverRadioButton.Checked && sendContentReviewRequestCheckBox.Checked)
				{
					page.ReviewRequestInterval = int.Parse(requestIntervalTextBox.Text, NumberFormatInfo.InvariantInfo);
					page.ReviewRequestIntervalUnit = GetIntervalUnitFromDropDownList(requestIntervalUnitList);
				}
				else
				{
					page.ReviewRequestInterval = 0;
					page.ReviewRequestIntervalUnit = IntervalUnit.Unspecified;
				}
				if (expireOnFollowingRadioButton.Checked = notifyPageContactCheckBox.Checked)
				{
					page.ScheduleEndNotificationInterval = int.Parse(endNotifyTimeTextBox.Text, NumberFormatInfo.InvariantInfo);
					page.ScheduleEndNotificationIntervalUnit = GetIntervalUnitFromDropDownList(scheduleEndNotifyDateUnitList);
				}
				else
				{
					page.ScheduleEndNotificationInterval = 0;
					page.ScheduleEndNotificationIntervalUnit = IntervalUnit.Unspecified;
				}
			}
			if (((Control)(object)audienceSection).Visible)
			{
				SPListItem listItem = page.ListItem;
				SPFieldTargetTo audienceTargetingField = GetAudienceTargetingField(listItem);
				if (audienceTargetingField != null)
				{
					((EntityEditor)audienceControl).Validate();
					listItem[((SPField)audienceTargetingField).Id] = audienceControl.Text;
				}
			}
			if (((Control)(object)contactSection).Visible)
			{
				if (selectContactRadioButton.Checked)
				{
					ArrayList accounts = userpicker.Accounts;
					SPUserCollection allUsers = page.PublishingWeb.Web.AllUsers;
					page.Contact = null;
					if (accounts.Count >= 1)
					{
						string text = (string)accounts[0];
						if (!string.IsNullOrEmpty(text))
						{
							try
							{
								page.Contact = allUsers[text];
							}
							catch (SPException)
							{
								throw new SPException(Resources.GetString("ErrorInvalidLocalContactAccountName"));
							}
						}
					}
				}
				else
				{
					page.Contact = null;
					page.LocalContactName = localContactNameTextBox.Text;
					page.LocalContactEmail = localContactEmailTextBox.Text;
					string text2 = LocalContactImageUrl;
					if (!string.IsNullOrEmpty(text2))
					{
						SPFile fileFromUrl = CommonUtilities.GetFileFromUrl(LocalContactImageUrl, base.CurrentPublishingWeb.Web.Site);
						text2 = fileFromUrl.ServerRelativeUrl;
						fileFromUrl.ParentFolder.ParentWeb.Close();
					}
					page.LocalContactImage = text2;
				}
			}
			if (flag)
			{
				page.Update();
			}
		}
		catch (SPException ex2)
		{
			SPException exception = ex2;
			if (!BasePageSettingsPage.HandlePageNameExceptions(exception))
			{
				HandleUnexpectedException((Exception)(object)exception);
			}
		}
		return true;
	}

	protected override void UpdateNotificationValidators()
	{
		base.UpdateNotificationValidators();
		if (!((Control)(object)scheduleSection).Visible)
		{
			return;
		}
		if (expireNeverRadioButton.Checked)
		{
			if (sendContentReviewRequestCheckBox.Checked)
			{
				requestIntervalTextBoxRequiredValidator.Enabled = true;
				requestIntervalTextBoxRangeValidator.Enabled = true;
				requestIntervalTextBoxRequiredValidator.Validate();
				requestIntervalTextBoxRangeValidator.Validate();
			}
			else
			{
				requestIntervalTextBoxRequiredValidator.Enabled = false;
				requestIntervalTextBoxRangeValidator.Enabled = false;
			}
			endNotifyTimeTextBoxRequiredValidator.Enabled = false;
			endNotifyTimeTextBoxRangeValidator.Enabled = false;
		}
		else
		{
			if (notifyPageContactCheckBox.Checked)
			{
				endNotifyTimeTextBoxRequiredValidator.Enabled = true;
				endNotifyTimeTextBoxRangeValidator.Enabled = true;
				endNotifyTimeTextBoxRequiredValidator.Validate();
				endNotifyTimeTextBoxRangeValidator.Validate();
			}
			else
			{
				endNotifyTimeTextBoxRangeValidator.Enabled = false;
				endNotifyTimeTextBoxRequiredValidator.Enabled = false;
			}
			requestIntervalTextBoxRequiredValidator.Enabled = false;
			requestIntervalTextBoxRangeValidator.Enabled = false;
		}
	}

	internal override void LoadLayoutValues()
	{
		try
		{
			if (!GetCurrentPublishingPage().IsTemplatedPage)
			{
				((Control)(object)layoutTemplateSection).Visible = false;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(946759734u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PageSettingsPage.LoadValues: a exception is thrown when calling PublishingPage.IsTemplatedPage, exception = {0}", ex.ToString());
		}
		if (((Control)(object)layoutTemplateSection).Visible)
		{
			PageLayout[] availableLayouts = GetAvailableLayouts();
			pageTemplatePicker.DataList = DropDownListWithDetails.ItemInfo.PopulateDataList(availableLayouts, ((UnsecuredLayoutsPageBase)this).Site);
		}
	}

	internal override void LoadValues()
	{
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Expected O, but got Unknown
		base.LoadValues();
		PublishingPage currentPublishingPage = GetCurrentPublishingPage();
		((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)GetCurrentPublishingPage().ListItem;
		((LayoutsPageBase)this).CheckRights();
		bool flag = false;
		string text = ((Page)(object)this).Request.QueryString["Region"];
		if (!string.IsNullOrEmpty(text))
		{
			((Control)(object)audienceSection).Visible = false;
			checkSpellingButton.Visible = false;
			((Control)(object)contactSection).Visible = false;
			((Control)(object)historicaldetailSection).Visible = false;
			((Control)(object)layoutTemplateSection).Visible = false;
			((Control)(object)scheduleSection).Visible = false;
			((Control)(object)titleanddescriptionSection).Visible = false;
			if (text == "Scheduling")
			{
				((Control)(object)scheduleSection).Visible = true;
				flag = true;
			}
		}
		if (((Control)(object)this).Page.Master.FindControl("PlaceHolderPageTitle") is ContentPlaceHolder contentPlaceHolder)
		{
			EncodedLiteral val = new EncodedLiteral();
			if (flag)
			{
				((Literal)(object)val).Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentUICulture, Resources.GetString("PageSettingsPageTitleScheduling")));
			}
			else
			{
				((Literal)(object)val).Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentUICulture, Resources.GetString("PageSettingsPageTitle")));
			}
			val.EncodeMethod = (SPEncodeMethod)0;
			contentPlaceHolder.Controls.Add((Control)(object)val);
		}
		if (((Control)(object)titleanddescriptionSection).Visible)
		{
			string fileNameWithoutExtension = currentPublishingPage.Name;
			CommonUtilities.GetFileNameWithOutExtension(fileNameWithoutExtension, ".aspx", out fileNameWithoutExtension);
			urlNameTextBox.Text = fileNameWithoutExtension;
			titleTextBox.Text = currentPublishingPage.Title;
			descriptionTextBox.Text = currentPublishingPage.Description;
		}
		if (((Control)(object)scheduleSection).Visible)
		{
			((Control)(object)scheduleSection).Visible = ScheduledItem.GetIsSchedulingEnabledOnList(currentPublishingPage.ListItem.ParentList);
		}
		if (((Control)(object)scheduleSection).Visible)
		{
			InitializeCalendarControl(startDateTimeControl);
			InitializeCalendarControl(expiryDateTimeControl);
			DateTime startDate = currentPublishingPage.StartDate;
			if (ScheduledItem.IsImmediateStartDate(startDate))
			{
				startImmediateRadioButton.Checked = true;
				startDateTimeControl.Enabled = false;
			}
			else
			{
				startOnFollowingRadioButton.Checked = true;
				startDateTimeControl.Enabled = true;
				startDateTimeControl.SelectedDate = currentPublishingPage.StartDate;
			}
			DateTime endDate = currentPublishingPage.EndDate;
			if (ScheduledItem.IsNeverEndDate(endDate))
			{
				expireNeverRadioButton.Checked = true;
				expiryDateTimeControl.Enabled = false;
			}
			else
			{
				expireOnFollowingRadioButton.Checked = true;
				expiryDateTimeControl.Enabled = true;
				expiryDateTimeControl.SelectedDate = currentPublishingPage.EndDate;
			}
			if (currentPublishingPage.ReviewRequestInterval > 0 && currentPublishingPage.ReviewRequestIntervalUnit != IntervalUnit.Unspecified)
			{
				sendContentReviewRequestCheckBox.Checked = true;
				requestIntervalTextBox.Text = currentPublishingPage.ReviewRequestInterval.ToString(CultureInfo.InvariantCulture);
				UpdateDropDownListIntervalUnit(requestIntervalUnitList, currentPublishingPage.ReviewRequestIntervalUnit);
			}
			else if (currentPublishingPage.ScheduleEndNotificationInterval > 0 && currentPublishingPage.ScheduleEndNotificationIntervalUnit != IntervalUnit.Unspecified)
			{
				notifyPageContactCheckBox.Checked = true;
				endNotifyTimeTextBox.Text = currentPublishingPage.ScheduleEndNotificationInterval.ToString(CultureInfo.InvariantCulture);
				UpdateDropDownListIntervalUnit(scheduleEndNotifyDateUnitList, currentPublishingPage.ScheduleEndNotificationIntervalUnit);
			}
		}
		if (((Control)(object)layoutTemplateSection).Visible)
		{
			if (currentPublishingPage.Layout != null)
			{
				SetCurrentLayoutInUI(currentPublishingPage.Layout);
			}
			else
			{
				invalidPageLayoutWarning.Visible = true;
			}
		}
		if (((Control)(object)audienceSection).Visible)
		{
			SPListItem listItem = currentPublishingPage.ListItem;
			SPFieldTargetTo audienceTargetingField = GetAudienceTargetingField(listItem);
			if (audienceTargetingField == null)
			{
				((Control)(object)audienceSection).Visible = false;
			}
			else
			{
				audienceControl.Types = SPFieldTargetTo.GetAudienceType(audienceTargetingField);
				audienceControl.Text = (string)listItem[((SPField)audienceTargetingField).Id];
			}
		}
		if (((Control)(object)contactSection).Visible)
		{
			if (currentPublishingPage.Contact != null)
			{
				selectContactRadioButton.Checked = true;
				userpicker.CommaSeparatedAccounts = ((SPPrincipal)currentPublishingPage.Contact).LoginName;
			}
			else
			{
				enterContactRadioButton.Checked = true;
				localContactNameTextBox.Text = currentPublishingPage.LocalContactName;
				localContactEmailTextBox.Text = currentPublishingPage.LocalContactEmail;
				localContactImageSelector.AssetUrl = currentPublishingPage.LocalContactImage;
			}
		}
		if (((Control)(object)historicaldetailSection).Visible)
		{
			if (currentPublishingPage.CreatedBy != null)
			{
				createdByLabel.Text = SPHttpUtility.HtmlEncode(((SPPrincipal)currentPublishingPage.CreatedBy).Name);
			}
			createdDateLabel.Text = SPHttpUtility.HtmlEncode(SPUtility.FormatDate(currentPublishingPage.PublishingWeb.Web, currentPublishingPage.CreatedDate, (SPDateFormat)0));
			if (currentPublishingPage.LastModifiedBy != null)
			{
				lastModifiedByLabel.Text = SPHttpUtility.HtmlEncode(((SPPrincipal)currentPublishingPage.LastModifiedBy).Name);
			}
			lastModifiedDateLabel.Text = SPHttpUtility.HtmlEncode(SPUtility.FormatDate(currentPublishingPage.PublishingWeb.Web, currentPublishingPage.LastModifiedDate, (SPDateFormat)0));
		}
	}

	internal override PageLayout[] GetAvailableLayouts()
	{
		return GetLayoutsForPage(GetCurrentPublishingPage(), base.CurrentPublishingWeb);
	}

	internal static PageLayout[] GetLayoutsForPage(PublishingPage page, PublishingWeb web)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		PageLayout[] array = null;
		SPListItem val = null;
		Guid guid = Guid.Empty;
		SPContentType contentType = page.ContentType;
		array = ((contentType == null) ? web.GetAvailablePageLayouts() : web.GetAvailablePageLayouts(contentType.Parent.Id));
		PageLayout pageLayout = null;
		try
		{
			pageLayout = page.Layout;
			if (pageLayout != null)
			{
				val = page.Layout.ListItem;
				guid = val.UniqueId;
			}
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(1630681450u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "PageSettingsPage: layout url invalid");
		}
		bool flag = false;
		if (pageLayout != null)
		{
			PageLayout[] array2 = array;
			foreach (PageLayout pageLayout2 in array2)
			{
				if (pageLayout2.ListItem.UniqueId == guid)
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag && val != null)
		{
			PageLayout[] array3 = new PageLayout[checked(array.Length + 1)];
			array.CopyTo(array3, 0);
			array3[array.Length] = new PageLayout(val);
			array = array3;
		}
		return array;
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (((Page)(object)this).IsPostBack)
		{
			if (((Control)(object)scheduleSection).Visible)
			{
				scheduleValidation.ValidationCallback = ScheduleValidationCallback;
			}
			if (((Control)(object)contactSection).Visible)
			{
				localContactImageValidation.ValidationCallback = LocalContactImageValidationCallback;
			}
		}
		if (((Control)(object)scheduleSection).Visible)
		{
			InitializeCalendarControl(startDateTimeControl);
			InitializeCalendarControl(expiryDateTimeControl);
		}
		if (checkSpellingButton.Visible)
		{
			SPWeb contextualWeb = ConsoleUtilities.ContextualWeb;
			string url = contextualWeb.Url;
			string text = SPHttpUtility.EcmaScriptStringLiteralEncode(CommonUtilities.ConcatUrls(url, "/_vti_bin/SpellCheck.asmx"));
			string text2 = SPHttpUtility.EcmaScriptStringLiteralEncode(SPUtility.GetWebLayoutsFolder(contextualWeb) + "SpellChecker.aspx");
			checkSpellingButton.Attributes.Add("onclick", "SpellCheckEntirePageWithExplicitLanguage('" + text + "', '" + text2 + "', false, " + SpellerLanguages.Default + ");");
			urlNameTextBox.Attributes.Add("excludeFromSpellCheck", "true");
			localContactNameTextBox.Attributes.Add("excludeFromSpellCheck", "true");
		}
		ConfigureCancelButton(buttonCancel);
	}

	private static SPFieldTargetTo GetAudienceTargetingField(SPListItem pageListItem)
	{
		SPFieldTargetTo result = null;
		if (pageListItem != null)
		{
			try
			{
				result = ((SPItem)pageListItem).Fields[FieldId.AudienceTargeting] as SPFieldTargetTo;
			}
			catch (ArgumentException)
			{
			}
		}
		return result;
	}

	private static IntervalUnit GetIntervalUnitFromDropDownList(DropDownList list)
	{
		return list.SelectedIndex switch
		{
			0 => IntervalUnit.Day, 
			1 => IntervalUnit.Week, 
			2 => IntervalUnit.Month, 
			3 => IntervalUnit.Year, 
			_ => IntervalUnit.Unspecified, 
		};
	}

	private static void UpdateDropDownListIntervalUnit(DropDownList list, IntervalUnit unit)
	{
		switch (unit)
		{
		case IntervalUnit.Day:
			list.SelectedIndex = 0;
			break;
		case IntervalUnit.Week:
			list.SelectedIndex = 1;
			break;
		case IntervalUnit.Month:
			list.SelectedIndex = 2;
			break;
		case IntervalUnit.Year:
			list.SelectedIndex = 3;
			break;
		}
	}

	private DateTime GetEndDateInputInUtc()
	{
		DateTime utcNow = DateTime.UtcNow;
		if (expireOnFollowingRadioButton.Checked)
		{
			utcNow = expiryDateTimeControl.SelectedDate;
			return DateTime.SpecifyKind(utcNow, DateTimeKind.Utc);
		}
		return ScheduledItem.NeverEndDate;
	}

	private DateTime GetStartDateInputInUtc()
	{
		DateTime utcNow = DateTime.UtcNow;
		if (startOnFollowingRadioButton.Checked)
		{
			utcNow = startDateTimeControl.SelectedDate;
			return DateTime.SpecifyKind(utcNow, DateTimeKind.Utc);
		}
		return ScheduledItem.ImmediateDate;
	}

	private static void HandleUnexpectedException(Exception exception)
	{
		ULS.SendExceptionTag(946304887u, ULSCat.msoulscat_CMS_Publishing, exception, "{0}", "PageSettingsPage: Unhandled exception");
		throw exception;
	}

	private void InitializeCalendarControl(DateTimeControl dateTime)
	{
		SPContext context = SPContext.GetContext(((Control)(object)this).Context);
		CommonUtilities.InitializeDatePickerControl(context, dateTime, dateOnly: false, isRequiredField: false, useAsEndDate: false, useTimeZoneAdjustment: true);
		((Control)(object)dateTime).Visible = true;
	}
}
