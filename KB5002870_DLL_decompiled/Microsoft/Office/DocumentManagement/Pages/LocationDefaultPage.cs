using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.DocumentManagement.Pages;

public class LocationDefaultPage : BasicFieldEditPage
{
	protected string locationDefault;

	protected string hasDefault;

	protected SPFolder folder;

	protected MetadataDefaults defaults;

	protected Literal DefaultValue;

	protected Literal FieldHasDefault;

	protected bool listDefaultToday;

	protected Button OkButton;

	protected DelegateValidationControl defaultControlValidator;

	protected TaxonomyWebTaggingControl defaultControl;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		((SPSecurableObject)spList).CheckPermissions((SPBasePermissions)2048);
		folder = null;
		string text = ((Page)(object)this).Request.QueryString["ID"];
		if (string.IsNullOrEmpty(text))
		{
			folder = spList.RootFolder;
		}
		else
		{
			if (!int.TryParse(text, out var result))
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, (string)((TemplateControl)(object)this).GetGlobalResourceObject("dlcdm", "columndefaults_page_foldernotfound"), new object[1] { text }));
			}
			try
			{
				SPListItem itemById = spList.GetItemById(result);
				if (itemById != null)
				{
					folder = itemById.Folder;
				}
			}
			catch
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, (string)((TemplateControl)(object)this).GetGlobalResourceObject("dlcdm", "columndefaults_page_foldernotfound"), new object[1] { result }));
			}
		}
		if (!((Page)(object)this).IsPostBack)
		{
			if (spList != null)
			{
				defaults = new MetadataDefaults(spList);
				locationDefault = defaults.GetFieldDefault(folder, spField.InternalName);
				hasDefault = ((locationDefault != null) ? "true" : "false");
				MasterPage master = ((Control)(object)this).Page.Master;
				DialogMaster val = (DialogMaster)(object)((master is DialogMaster) ? master : null);
				if (val != null && SPUtility.ContextCompatibilityLevel < 15)
				{
					val.OkButton.Attributes.Add("onclick", "if(!HandleOkClicked()) return;");
				}
				locationDefault = ProcessDefaultForDisplay(locationDefault, spField);
				if (spField.TypeAsString == "DateTime" && spField.DefaultValue != null && spField.DefaultValue.Equals("[today]", StringComparison.OrdinalIgnoreCase))
				{
					listDefaultToday = true;
				}
			}
		}
		else if (SPUtility.ContextCompatibilityLevel < 15)
		{
			OnOkClick(null, null);
		}
	}

	protected void OnOkClick(object sender, EventArgs e)
	{
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Invalid comparison between Unknown and I4
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		if (spList == null)
		{
			return;
		}
		defaults = new MetadataDefaults(spList);
		string text = null;
		if (((Page)(object)this).Request.Form["FieldHasDefault"] == "true")
		{
			switch (spField.TypeAsString)
			{
			case "TaxonomyFieldType":
			case "TaxonomyFieldTypeMulti":
			{
				TaxonomyField taxonomyField = spField as TaxonomyField;
				if (!string.IsNullOrEmpty(defaultControl.Text))
				{
					DefaultValueValidationCallback(defaultControlValidator);
					if (!defaultControlValidator.IsValid)
					{
						return;
					}
					if (((SPFieldLookup)taxonomyField).AllowMultipleValues)
					{
						TaxonomyFieldValueCollection taxonomyFieldValueCollection = new TaxonomyFieldValueCollection((SPField)(object)taxonomyField);
						taxonomyFieldValueCollection.PopulateFromLabelGuidPairs(defaultControl.Text);
						text = ((SPField)taxonomyField).GetValidatedString((object)taxonomyFieldValueCollection);
					}
					else
					{
						TaxonomyFieldValue taxonomyFieldValue = new TaxonomyFieldValue((SPField)(object)taxonomyField);
						taxonomyFieldValue.PopulateFromLabelGuidPair(defaultControl.Text);
						text = ((SPField)taxonomyField).GetValidatedString((object)taxonomyFieldValue);
					}
					break;
				}
				SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(LocationDefaultPage), "alertBlankTaxonomy", "AlertAndSetFocusForDropdown(L_alert_blank, document.getElementById(\"" + defaultControl.ClientID + "\"));");
				hasDefault = "true";
				return;
			}
			case "DateTime":
				text = ((Page)(object)this).Request.Form["DefaultValue"];
				if (string.Compare(text, "[Today]", StringComparison.OrdinalIgnoreCase) != 0)
				{
					SPCalendarType val = ((SPFieldDateTime)spField).CalendarType;
					if ((int)val == 0)
					{
						val = (SPCalendarType)base.RegionalSettings.CalendarType;
					}
					DateTime value = SPUtility.CreateSystemDateTimeFromXmlDataDateTimeFormat(text);
					if ((int)val != 1)
					{
						SimpleDate val2 = new SimpleDate(value.Year, value.Month, value.Day);
						int num = SPIntlCal.LocalToJulianDay(val, ref val2);
						SPIntlCal.JulianDayToLocal((SPCalendarType)1, num, ref val2);
						value = new DateTime(((SimpleDate)(ref val2)).Year, ((SimpleDate)(ref val2)).Month, ((SimpleDate)(ref val2)).Day, value.Hour, value.Minute, value.Second);
					}
					text = SPUtility.CreateISO8601DateTimeFromSystemDateTime(DateTime.SpecifyKind(value, DateTimeKind.Local).ToUniversalTime());
				}
				break;
			default:
				text = ((Page)(object)this).Request.Form["DefaultValue"];
				break;
			}
		}
		if (text == null)
		{
			defaults.RemoveFieldDefault(folder, spField.InternalName);
		}
		else
		{
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			defaults.SetFieldDefault(folder, spField.InternalName, text);
		}
		defaults.Update();
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(LocationDefaultPage), "closeWindow", "var closeCurrentDialog = function() \r\n                                                              { SP.UI.ModalDialog.commonModalDialogClose(1, null); } \r\n                                                              ExecuteOrDelayUntilScriptLoaded(closeCurrentDialog, 'sp.ui.dialog.js');");
	}

	private string ProcessDefaultForDisplay(string value, SPField field)
	{
		switch (field.TypeAsString)
		{
		case "TaxonomyFieldType":
		case "TaxonomyFieldTypeMulti":
			if (field is TaxonomyField taxonomyField)
			{
				defaultControl.WidthCss = "ms-flddefedit-tax-width";
				if (value != null)
				{
					if (((SPFieldLookup)taxonomyField).AllowMultipleValues)
					{
						TaxonomyFieldValueCollection taxCollection = new TaxonomyFieldValueCollection(value, (SPField)(object)taxonomyField);
						defaultControl.Text = TaxonomyFieldControl.GetMultipleValueText(taxCollection);
					}
					else
					{
						TaxonomyFieldValue taxonomyFieldValue = new TaxonomyFieldValue((SPField)(object)taxonomyField);
						taxonomyFieldValue.PopulateFromLabelGuidPair(value);
						defaultControl.Text = taxonomyFieldValue.ToString();
					}
				}
				setupTaxControl(taxonomyField);
				defaultControlValidator.ValidationCallback = DefaultValueValidationCallback;
				SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(LocationDefaultPage), "taxControlId", "taxControlId = \"" + defaultControl.ContainerId + "\";");
			}
			return value;
		case "DateTime":
			if (!string.IsNullOrEmpty(value) && string.Compare(value, "[Today]", StringComparison.OrdinalIgnoreCase) != 0)
			{
				DateTime dateTime = SPUtility.CreateSystemDateTimeFromXmlDataDateTimeFormat(value);
				SPTimeZone timeZone = SPContext.Current.RegionalSettings.TimeZone;
				return SPUtility.CreateISO8601DateTimeFromSystemDateTime(timeZone.UTCToLocalTime(dateTime));
			}
			return value;
		default:
			return value;
		}
	}

	private void setupTaxControl(TaxonomyField taxField)
	{
		bool isKeyword = taxField.IsKeyword;
		defaultControl.SSPList = taxField.SspId.ToString();
		defaultControl.TermSetList = taxField.TermSetId.ToString();
		defaultControl.IsMulti = ((SPFieldLookup)taxField).AllowMultipleValues;
		defaultControl.FieldName = ((SPField)taxField).Title;
		defaultControl.IsAddTerms = isKeyword;
		defaultControl.IsSpanTermSets = isKeyword;
		defaultControl.IsSpanTermStores = isKeyword;
		defaultControl.AllowFillIn = false;
		defaultControl.Enabled = taxField.IsTermSetValid && taxField.IsAnchorValid;
		defaultControl.WebServiceUrl = new Uri(SPContext.Current.Web.Url + "/_vti_bin/TaxonomyInternalService.json");
		defaultControl.AnchorId = taxField.AnchorId;
		defaultControl.IsDisplayPickerButton = !isKeyword;
		defaultControl.IsUseCommaAsDelimiter = true;
		defaultControl.FieldId = ((SPField)taxField).Id.ToString();
	}

	private void DefaultValueValidationCallback(DelegateValidationControl validationControl)
	{
		if (!string.IsNullOrEmpty(defaultControl.Text))
		{
			setupTaxControl(spField as TaxonomyField);
			if (!defaultControl.Validate(out var reason))
			{
				validationControl.IsValid = false;
				validationControl.ErrorMessage = reason;
			}
		}
	}
}
