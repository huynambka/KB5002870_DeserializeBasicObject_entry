using System;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class ConverterSettingsPage : BasePublishingPage
{
	private const string LocationSelectorUrl = "LocationSelector.ascx";

	private const string LayoutPickerStateString = "converterSettingsLayoutPickerState";

	private const string NoHtmlFieldsGuid = "noguid";

	private SPContentType currentContentType;

	private RcaContentTypeProperties myRcaProperties;

	private RcaContentTypeProperties effectiveRcaProperties;

	private string selectedFieldId;

	private string selectedStylesFieldId;

	private string converterGuid;

	private Control customControl;

	private IDocumentConverterControl customConverterControl;

	private Control locationConfigControl;

	private LocationSelectorControl typedLocationConfigControl;

	private SPDocumentConverter myTransformer;

	private string layoutPickerState;

	protected InputFormSection inheritanceSection;

	protected InputFormSection pageLayoutSection;

	protected InputFormSection locationSection;

	protected InputFormSection processingSection;

	protected PlaceHolder converterSpecificControl;

	protected PlaceHolder locationSelectorControl;

	protected Button buttonOKConverterSettings;

	protected Button buttonCancel;

	protected InputFormRadioButton inheritFromParentContentTypeButton;

	protected RadioButton defineUniqueSettingsButton;

	protected RadioButton synchronousCreation;

	protected RadioButton asynchronousCreation;

	protected PageLayoutPicker pageTemplatePicker;

	protected Label layoutNameLabel;

	protected Label layoutDescriptionLabel;

	protected CheckBox forceLocationConfiguration;

	protected CheckBox forceProcessingConfiguration;

	protected DropDownList selectedFieldDropDownList;

	protected DropDownList selectedStylesFieldDropDownList;

	protected RadioButton removeStylesRadioButton;

	protected RadioButton storeStylesInFieldRadioButton;

	protected DelegateValidationControl fieldSelectionValidation;

	protected string parentContentTypeName;

	protected string converterName;

	protected string contentTypeName;

	protected PageError pageErrorControl;

	public static readonly SPBasePermissions RequiredRightsMask;

	protected SPContentType CurrentContentType
	{
		get
		{
			if (currentContentType == null)
			{
				string text = SPHttpUtility.UrlKeyValueDecode(((Page)(object)this).Request.QueryString.Get("ctype"));
				if (text != null && text.Length != 0)
				{
					currentContentType = RcaUtilities.FindContentTypeFromWeb(SPContext.Current.Web, text);
				}
			}
			return currentContentType;
		}
	}

	private string ConverterGuid
	{
		get
		{
			if (converterGuid == null || converterGuid.Length == 0)
			{
				converterGuid = SPHttpUtility.UrlKeyValueDecode(((Page)(object)this).Request.QueryString.Get("Converter"));
			}
			return converterGuid;
		}
	}

	protected override SPBasePermissions RightsRequired => RequiredRightsMask;

	protected void ButtonOKConverterSettingsClick(object sender, EventArgs e)
	{
		if (!SPUtility.ValidateFormDigest() || !((Control)(object)this).Page.IsPostBack)
		{
			throw new SecurityException(Resources.GetString("ErrorSecurityValidationFailed"));
		}
		if (!((Control)(object)this).Page.IsValid)
		{
			return;
		}
		ULS.SendWatsonOnExceptionTag(943289465u, ULSCat.msoulscat_CMS_Publishing, null, fRethrowException: false, delegate
		{
			myRcaProperties = new RcaContentTypeProperties(CurrentContentType, ConverterGuid);
			myRcaProperties.InheritSettingsFromParent = ((CheckBox)(object)inheritFromParentContentTypeButton).Checked;
			if (!((CheckBox)(object)inheritFromParentContentTypeButton).Checked)
			{
				myRcaProperties.CreatePagesSynchronously = synchronousCreation.Checked;
				myRcaProperties.SelectedPageLayout = pageTemplatePicker.CurrentlySelectedLayoutId.ToString(CultureInfo.InvariantCulture);
				myRcaProperties.AllowChangeCreationLocation = !forceLocationConfiguration.Checked;
				myRcaProperties.AllowChangeProcessingSetting = !forceProcessingConfiguration.Checked;
				myRcaProperties.SelectedPageField = selectedFieldDropDownList.SelectedValue;
				if (removeStylesRadioButton.Checked)
				{
					myRcaProperties.SelectedStylesField = Guid.Empty.ToString();
				}
				else
				{
					myRcaProperties.SelectedStylesField = selectedStylesFieldDropDownList.SelectedValue;
				}
				if (converterSpecificControl.Controls.Count > 0 && customConverterControl != null)
				{
					customConverterControl.ContentType = CurrentContentType;
					myRcaProperties.ConverterSpecificSettings = customConverterControl.ConverterSettings;
				}
				if (locationSelectorControl.Controls.Count > 0 && typedLocationConfigControl != null)
				{
					myRcaProperties.CreateInSiteWithSourceDocument = !typedLocationConfigControl.ConfigureLocation;
					myRcaProperties.PageCreationCustomPath = typedLocationConfigControl.ConfiguredPageCreationLocation;
				}
			}
			myRcaProperties.Update();
		}, null, null);
		RedirectToFinishUrl((SPRedirectFlags)0);
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0433: Unknown result type (might be due to invalid IL or missing references)
		//IL_043a: Expected O, but got Unknown
		//IL_0443: Unknown result type (might be due to invalid IL or missing references)
		((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web.Site.RootWeb).CheckPermissions((SPBasePermissions)264192);
		base.OnLoad(e);
		if (!string.IsNullOrEmpty(FinishUrl))
		{
			CancelUrl = FinishUrl;
		}
		if (((Page)(object)this).IsPostBack)
		{
			fieldSelectionValidation.ValidationCallback = FieldSelectionValidationCallback;
		}
		myRcaProperties = new RcaContentTypeProperties(CurrentContentType, ConverterGuid);
		effectiveRcaProperties = new RcaContentTypeProperties(CurrentContentType, ConverterGuid);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			if (((object)CurrentContentType.Id/*cast due to .constrained prefix*/).Equals((object)SPBuiltInContentTypeId.Document))
			{
				((CheckBox)(object)inheritFromParentContentTypeButton).Checked = false;
				((WebControl)(object)inheritFromParentContentTypeButton).Enabled = false;
			}
			else
			{
				((CheckBox)(object)inheritFromParentContentTypeButton).Checked = myRcaProperties.InheritSettingsFromParent;
			}
		}
		SPContentType val = CurrentContentType.Parent;
		if (((CheckBox)(object)inheritFromParentContentTypeButton).Checked)
		{
			while (val != null)
			{
				effectiveRcaProperties = new RcaContentTypeProperties(val, ConverterGuid);
				if (!effectiveRcaProperties.InheritSettingsFromParent)
				{
					break;
				}
				val = ((!(val.Parent.Id != val.Id)) ? null : val.Parent);
			}
		}
		Guid guid = new Guid(ConverterGuid);
		SPDocumentConverterCollection documentConverters = SPContext.Current.Site.WebApplication.DocumentConverters;
		myTransformer = documentConverters.GetConverter(guid);
		locationConfigControl = ((TemplateControl)(object)this).LoadControl("LocationSelector.ascx");
		typedLocationConfigControl = locationConfigControl as LocationSelectorControl;
		if (typedLocationConfigControl != null)
		{
			locationSelectorControl.Controls.Add(locationConfigControl);
		}
		if (!string.IsNullOrEmpty(myTransformer.ConverterSpecificSettingsUI))
		{
			customControl = ((TemplateControl)(object)this).LoadControl(myTransformer.ConverterSpecificSettingsUI);
			customConverterControl = customControl as IDocumentConverterControl;
			if (customConverterControl != null)
			{
				converterSpecificControl.Controls.Add(customControl);
			}
		}
		if (CurrentContentType.Parent != null)
		{
			parentContentTypeName = CurrentContentType.Parent.Name;
		}
		else
		{
			parentContentTypeName = string.Empty;
		}
		inheritFromParentContentTypeButton.LabelText = Resources.GetFormattedString("InheritFromParentContentType", parentContentTypeName);
		myTransformer.LanguageCulture = CultureInfo.CurrentUICulture;
		converterName = SPHttpUtility.HtmlEncode(((SPPersistedObject)myTransformer).DisplayName);
		contentTypeName = SPHttpUtility.HtmlEncode(CurrentContentType.Name);
		if (((UnsecuredLayoutsPageBase)this).Site.RootWeb.Features[FeatureIds.Publishing] == null)
		{
			pageErrorControl.ErrorText = Resources.GetString("ErrorCurrentSiteCollectionNeedsPublishingFeature");
			HidePageContents();
			return;
		}
		if (!((Control)(object)this).Page.IsPostBack || ((CheckBox)(object)inheritFromParentContentTypeButton).Checked)
		{
			LoadValues();
		}
		if (((Control)(object)this).Page.IsPostBack && ((CheckBox)(object)inheritFromParentContentTypeButton).Checked && customConverterControl != null && string.IsNullOrEmpty(effectiveRcaProperties.ConverterSpecificSettings))
		{
			customConverterControl.ContentType = val;
			if (customConverterControl.RequiresConfiguration)
			{
				pageErrorControl.ErrorText = Resources.GetFormattedString("ConverterSettingsErrorConfigurationRequired", customConverterControl.SectionDisplayTitle);
			}
		}
		LoadLayoutPickerState();
		if (layoutPickerState != pageTemplatePicker.CurrentlySelectedTargetContentType || ((CheckBox)(object)inheritFromParentContentTypeButton).Checked)
		{
			((Control)(object)this).EnsureChildControls();
			SPContentTypeId val2 = default(SPContentTypeId);
			((SPContentTypeId)(ref val2))._002Ector(pageTemplatePicker.CurrentlySelectedTargetContentType);
			SPContentType val3 = SPContext.Current.Web.AvailableContentTypes[val2];
			selectedFieldDropDownList.Items.Clear();
			selectedFieldId = effectiveRcaProperties.SelectedPageField;
			selectedStylesFieldDropDownList.Items.Clear();
			selectedStylesFieldId = effectiveRcaProperties.SelectedStylesField;
			foreach (SPField item in (SPBaseCollection)val3.Fields)
			{
				SPField val4 = item;
				if (val4 != null && (int)val4.Type == 0 && val4.TypeAsString == "HTML")
				{
					ListItem listItem = new ListItem(val4.Title, val4.Id.ToString());
					listItem.Selected = listItem.Value == selectedFieldId;
					selectedFieldDropDownList.Items.Add(listItem);
					ListItem listItem2 = new ListItem(val4.Title, val4.Id.ToString());
					listItem2.Selected = listItem2.Value == selectedStylesFieldId;
					selectedStylesFieldDropDownList.Items.Add(listItem2);
				}
			}
			if (selectedFieldDropDownList.Items.Count == 0)
			{
				ListItem listItem3 = new ListItem(Resources.GetFormattedString("NoAvailableHtmlFields"), "noguid");
				listItem3.Selected = true;
				selectedFieldDropDownList.Items.Add(listItem3);
				ListItem listItem4 = new ListItem(Resources.GetFormattedString("NoAvailableHtmlFields"), "noguid");
				listItem4.Selected = true;
				selectedStylesFieldDropDownList.Items.Add(listItem4);
			}
		}
		selectedStylesFieldDropDownList.Enabled = storeStylesInFieldRadioButton.Checked;
	}

	protected override void OnPreRender(EventArgs e)
	{
		if (typedLocationConfigControl != null)
		{
			typedLocationConfigControl.AllowSettingUserDefault = true;
		}
		layoutPickerState = pageTemplatePicker.CurrentlySelectedTargetContentType;
		SaveLayoutPickerState();
		buttonOKConverterSettings.OnClientClick = "javascript:if (!Validate(true)) {return false;}";
		storeStylesInFieldRadioButton.Attributes.Add("onclick", "javascript: return DisableSpecificPageElement(false, '" + selectedStylesFieldDropDownList.ClientID + "');");
		removeStylesRadioButton.Attributes.Add("onclick", "javascript: return DisableSpecificPageElement(true, '" + selectedStylesFieldDropDownList.ClientID + "');");
	}

	internal void LoadValues()
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		if (ConverterGuid == null || ConverterGuid.Length == 0)
		{
			Fail();
			return;
		}
		if (CurrentContentType == null)
		{
			Fail();
			return;
		}
		defineUniqueSettingsButton.Checked = !((CheckBox)(object)inheritFromParentContentTypeButton).Checked;
		synchronousCreation.Checked = effectiveRcaProperties.CreatePagesSynchronously;
		asynchronousCreation.Checked = !synchronousCreation.Checked;
		forceLocationConfiguration.Checked = !effectiveRcaProperties.AllowChangeCreationLocation;
		forceProcessingConfiguration.Checked = !effectiveRcaProperties.AllowChangeProcessingSetting;
		if (customConverterControl != null)
		{
			customConverterControl.ContentType = CurrentContentType;
			customConverterControl.ConverterSettings = effectiveRcaProperties.ConverterSpecificSettings;
		}
		if (typedLocationConfigControl != null)
		{
			typedLocationConfigControl.ConfigureLocation = !effectiveRcaProperties.CreateInSiteWithSourceDocument;
			if (!string.IsNullOrEmpty(effectiveRcaProperties.PageCreationCustomPath))
			{
				typedLocationConfigControl.ConfiguredPageCreationLocation = effectiveRcaProperties.PageCreationCustomPath;
			}
			else
			{
				typedLocationConfigControl.ConfiguredPageCreationLocation = ((UnsecuredLayoutsPageBase)this).Web.Url;
			}
		}
		PageLayout[] availablePageLayouts = base.CurrentPublishingWeb.GetAvailablePageLayouts();
		if (availablePageLayouts.Length <= 0)
		{
			throw new SPException(Resources.GetString("ErrorMissingLayoutFilesForPageUI"));
		}
		PageLayout pageLayout = null;
		PageLayout[] array = availablePageLayouts;
		foreach (PageLayout pageLayout2 in array)
		{
			if (((SPItem)pageLayout2.ListItem).ID.ToString(CultureInfo.InvariantCulture) == effectiveRcaProperties.SelectedPageLayout)
			{
				pageLayout = pageLayout2;
			}
			pageTemplatePicker.Add(pageLayout2, ((UnsecuredLayoutsPageBase)this).Site);
		}
		if (pageLayout != null)
		{
			pageTemplatePicker.SetCurrentLayoutInUI(pageLayout);
		}
		if (string.IsNullOrEmpty(effectiveRcaProperties.SelectedStylesField) || string.CompareOrdinal(effectiveRcaProperties.SelectedStylesField, Guid.Empty.ToString()) == 0)
		{
			removeStylesRadioButton.Checked = true;
			selectedStylesFieldDropDownList.Enabled = false;
		}
		else
		{
			storeStylesInFieldRadioButton.Checked = true;
		}
	}

	private void Fail()
	{
		((CheckBox)(object)inheritFromParentContentTypeButton).Checked = true;
		((WebControl)(object)inheritFromParentContentTypeButton).Enabled = false;
	}

	private void SaveLayoutPickerState()
	{
		((Control)(object)this).ViewState["converterSettingsLayoutPickerState"] = layoutPickerState;
	}

	private void LoadLayoutPickerState()
	{
		layoutPickerState = ((Control)(object)this).ViewState["converterSettingsLayoutPickerState"] as string;
	}

	private void FieldSelectionValidationCallback(DelegateValidationControl validationControl)
	{
		if (storeStylesInFieldRadioButton.Checked && string.CompareOrdinal(selectedFieldDropDownList.SelectedValue, selectedStylesFieldDropDownList.SelectedValue) == 0)
		{
			validationControl.IsValid = false;
			validationControl.ErrorMessage = Resources.GetString("ErrorConverterSettingsBodyAndStylesFieldIdentical");
		}
	}

	private void HidePageContents()
	{
		SPPageContentManager.RegisterStartupScript((Page)(object)this, typeof(Page), "ShowOnlyErrorPage", "var element = document.getElementById('HideOnErrorSpan'); element.style.display = 'none';");
	}
}
