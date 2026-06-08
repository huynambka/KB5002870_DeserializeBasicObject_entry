using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public abstract class VariationLabelPage : BasePublishingPage
{
	protected enum PageUIMode
	{
		Add,
		Edit,
		Display
	}

	private const string RedirectPage = "VariationLabels.aspx";

	protected Literal browserWindowTitle;

	protected Literal pageTitle;

	protected Literal pageDescription;

	protected Literal pageError;

	protected Literal creationStatusMessage;

	protected TextBox labelTextBox;

	protected InputFormCustomValidator labelUrlValidator;

	protected TextBox flagControlTextBox;

	protected TextBox descriptionTextBox;

	protected DropDownList languageDropDownList;

	protected DropDownList localeDropDownList;

	protected RadioButtonList hierarchyCreationSitesAndPagesRadioButtonList;

	protected CheckBox sourceVariationSourceHierarchyCheckBox;

	protected Label sourceVariationPublishingTemplateLabel;

	protected DropDownList sourceVariationPublishingTemplateDropDownList;

	protected RequiredFieldValidator variationPublishingTemplateValidator;

	protected Panel sourceVariationWarning;

	protected Button okayButton;

	protected Button cancelButton;

	protected Panel hierarchyCreationPanel;

	private SortedDictionary<string, string> publishingTemplates;

	protected override bool RequireSiteAdministrator => true;

	protected PageUIMode UIMode
	{
		get
		{
			object obj = ((Control)(object)this).ViewState["UIMode"];
			if (obj != null)
			{
				return PageUIModeFromString((string)obj);
			}
			return PageUIMode.Add;
		}
		set
		{
			((Control)(object)this).ViewState["UIMode"] = value.ToString();
		}
	}

	private int ListItemId
	{
		get
		{
			object obj = ((Control)(object)this).ViewState["ListItemId"];
			if (obj != null)
			{
				string text = (string)obj;
				if (!string.IsNullOrEmpty(text))
				{
					return int.Parse(text, CultureInfo.InvariantCulture);
				}
			}
			return -1;
		}
		set
		{
			((Control)(object)this).ViewState["ListItemId"] = value.ToString(CultureInfo.InvariantCulture);
		}
	}

	private SortedDictionary<string, string> PublishingTemplates
	{
		get
		{
			if (publishingTemplates == null)
			{
				publishingTemplates = new SortedDictionary<string, string>();
				if (!string.IsNullOrEmpty(languageDropDownList.SelectedValue))
				{
					CultureInfo siteTemplateLanguage = new CultureInfo(languageDropDownList.SelectedValue);
					CmsSecurityUtilities.RunWithCollationLCID(siteTemplateLanguage, checked(delegate
					{
						//IL_0042: Unknown result type (might be due to invalid IL or missing references)
						//IL_0048: Expected O, but got Unknown
						//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
						//IL_00b1: Expected O, but got Unknown
						try
						{
							SPSite site = SPContext.Current.Site;
							SPWebTemplateCollection webTemplates = site.GetWebTemplates((uint)siteTemplateLanguage.LCID);
							SPWebTemplateCollection customWebTemplates = site.GetCustomWebTemplates((uint)siteTemplateLanguage.LCID);
							foreach (SPWebTemplate item in (SPBaseCollection)webTemplates)
							{
								SPWebTemplate val = item;
								if (!val.IsHidden && FindFilterCategory(val.FilterCategories))
								{
									publishingTemplates.Add(val.Name, val.Title);
								}
							}
							foreach (SPWebTemplate item2 in (SPBaseCollection)customWebTemplates)
							{
								SPWebTemplate val2 = item2;
								if (!val2.IsHidden && FindFilterCategory(val2.FilterCategories))
								{
									publishingTemplates.Add(val2.Name, val2.Title);
								}
							}
						}
						catch (SPException)
						{
							ULS.SendTraceTag(946304888u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "VariationLabelPage.PublishingTemplates catches SPException, siteTemplateLanguage.LCID: {0}", siteTemplateLanguage.LCID);
						}
					}));
				}
			}
			return publishingTemplates;
		}
	}

	protected SPLocaleCollection Locales => ((UnsecuredLayoutsPageBase)this).Web.RegionalSettings.Locales;

	private static PageUIMode PageUIModeFromString(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return PageUIMode.Add;
		}
		if (string.Compare(value, "add", StringComparison.OrdinalIgnoreCase) == 0)
		{
			return PageUIMode.Add;
		}
		if (string.Compare(value, "edit", StringComparison.OrdinalIgnoreCase) == 0)
		{
			return PageUIMode.Edit;
		}
		if (string.Compare(value, "display", StringComparison.OrdinalIgnoreCase) == 0)
		{
			return PageUIMode.Display;
		}
		return PageUIMode.Add;
	}

	private static bool FindFilterCategory(string filterCategories)
	{
		if (filterCategories == null)
		{
			return false;
		}
		string[] separator = new string[1] { ";#" };
		string[] array = filterCategories.Split(separator, StringSplitOptions.None);
		string[] array2 = array;
		foreach (string strA in array2)
		{
			if (string.Compare(strA, "PublishingSiteTemplate", StringComparison.OrdinalIgnoreCase) == 0)
			{
				return true;
			}
		}
		return false;
	}

	private static bool IsVariationHierarchyCreated(VariationSettings variationSettings)
	{
		if (variationSettings.SourceLabel != null)
		{
			return !string.IsNullOrEmpty(variationSettings.SourceLabel.TopWebUrl);
		}
		return false;
	}

	protected override void OnInit(EventArgs args)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(args);
		languageDropDownList.SelectedIndexChanged += languageDropDownListSelectedIndexChanged;
	}

	protected virtual void PopulateVersioned(SPListItem labelItem, VariationLabel sourceLabel)
	{
		ListItem listItem = new ListItem(Resources.GetString("VariationLabelHierarchyCreationModePublishingSitesAndAllPages"), "Publishing Sites and All Pages");
		listItem.Selected = true;
		hierarchyCreationSitesAndPagesRadioButtonList.Items.Add(listItem);
		listItem = new ListItem(Resources.GetString("VariationLabelHierarchyCreationModePublishingSitesOnly"), "Publishing Sites Only");
		hierarchyCreationSitesAndPagesRadioButtonList.Items.Add(listItem);
		listItem = new ListItem(Resources.GetString("VariationLabelHierarchyCreationModeRootSitesOnly"), "Root Sites Only");
		hierarchyCreationSitesAndPagesRadioButtonList.Items.Add(listItem);
		if (sourceLabel != null && string.IsNullOrEmpty(sourceLabel.TopWebUrl))
		{
			hierarchyCreationPanel.Visible = false;
		}
	}

	protected internal virtual void OnOkVersioned(SPListItem labelItem)
	{
		((SPItem)labelItem)["Hierarchy Creation Mode"] = hierarchyCreationSitesAndPagesRadioButtonList.SelectedItem.Value;
	}

	protected override void OnLoad(EventArgs args)
	{
		bool flag = false;
		base.OnLoad(args);
		languageDropDownList.EnableViewState = true;
		if (!((Control)(object)this).Page.IsPostBack)
		{
			using VariationSettings variationSettings = VariationSettingsFactory.CreateVariationSettings(SPContext.Current.Site);
			UIMode = PageUIModeFromString(((Page)(object)this).Request.QueryString["mode"]);
			SPListItem val = null;
			string text = ((Page)(object)this).Request.QueryString["id"];
			if (!string.IsNullOrEmpty(text))
			{
				try
				{
					ListItemId = int.Parse(text, CultureInfo.InvariantCulture);
				}
				catch (FormatException innerException)
				{
					throw new FormatException(Resources.GetString("ErrorListItemIdInvalid"), innerException);
				}
				SPList variationLabelsList = variationSettings.VariationLabelsList;
				try
				{
					val = variationLabelsList.GetItemById(ListItemId);
				}
				catch (ArgumentException innerException2)
				{
					throw new InvalidOperationException(Resources.GetString("ErrorListItemNotFound"), innerException2);
				}
			}
			if (ListItemId > 0 && UIMode == PageUIMode.Add)
			{
				UIMode = PageUIMode.Display;
			}
			populateLanguages();
			populateLocales();
			if (SourceLabelExists())
			{
				sourceVariationSourceHierarchyCheckBox.Enabled = false;
			}
			if (UIMode == PageUIMode.Display || UIMode == PageUIMode.Edit)
			{
				if (ListItemId <= 0)
				{
					throw new InvalidOperationException(Resources.GetString("ErrorListItemNotFound"));
				}
				if ((bool)((SPItem)val)["Hierarchy Is Created"])
				{
					DisableEditing();
				}
				labelTextBox.Text = (string)val[SPBuiltInFieldId.Title];
				descriptionTextBox.Text = (string)((SPItem)val)["Description"];
				flagControlTextBox.Text = (string)((SPItem)val)["Flag Control Display Name"];
				ListItem listItem = languageDropDownList.Items.FindByValue((string)((SPItem)val)["Language"]);
				if (listItem != null)
				{
					languageDropDownList.SelectedValue = listItem.Value;
				}
				listItem = localeDropDownList.Items.FindByValue((string)((SPItem)val)["Locale"]);
				if (listItem != null)
				{
					localeDropDownList.SelectedValue = listItem.Value;
				}
				if (SPUtility.ContextCompatibilityLevel < 15)
				{
					listItem = hierarchyCreationSitesAndPagesRadioButtonList.Items.FindByValue((string)((SPItem)val)["Hierarchy Creation Mode"]);
					if (listItem != null)
					{
						hierarchyCreationSitesAndPagesRadioButtonList.SelectedValue = listItem.Value;
					}
				}
				sourceVariationSourceHierarchyCheckBox.Checked = CommonUtilities.GetBoolProperty(((SPItem)val)["Is Source"], defaultVal: false);
				populateTemplates();
				if (sourceVariationSourceHierarchyCheckBox.Checked)
				{
					if (!(bool)((SPItem)val)["Hierarchy Is Created"])
					{
						sourceVariationSourceHierarchyCheckBox.Enabled = true;
					}
					else
					{
						flag = true;
					}
					listItem = sourceVariationPublishingTemplateDropDownList.Items.FindByValue(variationSettings.SourceRootWebTemplate);
					if (listItem != null)
					{
						sourceVariationPublishingTemplateDropDownList.SelectedValue = listItem.Value;
					}
				}
				if (UIMode == PageUIMode.Display)
				{
					descriptionTextBox.Enabled = false;
					DisableEditing();
					okayButton.Visible = false;
					cancelButton.Text = Resources.GetString("VariationLabelAddEditPageCloseButtonLabel");
					if (((SPItem)val)["Hierarchy Is Created"] != null && CommonUtilities.GetBoolProperty(((SPItem)val)["Hierarchy Is Created"], defaultVal: false))
					{
						creationStatusMessage.Text = SPHttpUtility.NoEncode(Resources.GetString("VariationLabelAddEditLabelAndDescriptionItemCreatedDescription"));
					}
					else
					{
						creationStatusMessage.Text = SPHttpUtility.NoEncode(Resources.GetString("VariationLabelAddEditLabelAndDescriptionItemNotCreatedDescription"));
					}
					browserWindowTitle.Text = SPHttpUtility.NoEncode(Resources.GetString("VariationLabelAddEditPageTitleDisplayMode"));
					if (SPUtility.ContextCompatibilityLevel < 15)
					{
						pageTitle.Text = SPHttpUtility.NoEncode(Resources.GetString("VariationLabelAddEditPageTitleDisplayMode"));
					}
					pageDescription.Text = SPHttpUtility.NoEncode(Resources.GetString("VariationLabelAddEditPageTitleDisplayMode"));
				}
				else if (UIMode == PageUIMode.Edit)
				{
					if (IsVariationHierarchyCreated(variationSettings))
					{
						sourceVariationSourceHierarchyCheckBox.Enabled = false;
						sourceVariationWarning.Visible = false;
					}
					browserWindowTitle.Text = SPHttpUtility.NoEncode(Resources.GetString("VariationLabelAddEditPageTitleEditMode"));
					if (SPUtility.ContextCompatibilityLevel < 15)
					{
						pageTitle.Text = SPHttpUtility.NoEncode(Resources.GetString("VariationLabelAddEditPageTitleEditMode"));
					}
					pageDescription.Text = SPHttpUtility.NoEncode(Resources.GetString("VariationLabelAddEditPageTitleEditModeLong"));
				}
			}
			else if (UIMode == PageUIMode.Add)
			{
				populateTemplates();
				if (IsVariationHierarchyCreated(variationSettings))
				{
					sourceVariationSourceHierarchyCheckBox.Enabled = false;
				}
			}
			PopulateVersioned(val, variationSettings.SourceLabel);
			languageDropDownList.Attributes["onchange"] = "if(RepopulateTemplates()=='True'){" + ((Control)(object)this).Page.ClientScript.GetPostBackEventReference(languageDropDownList, string.Empty) + " }";
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}\\r\\n\\r\\n{1}", new object[2]
		{
			SPHttpUtility.EcmaScriptStringLiteralEncode(Resources.GetString("VariationLabelAddEditSourceVariationSourceHierarchyCheckBoxPrompt0")),
			SPHttpUtility.EcmaScriptStringLiteralEncode(Resources.GetString("VariationLabelAddEditSourceVariationSourceHierarchyCheckBoxPrompt1"))
		});
		string postBackEventReference = ((Control)(object)this).Page.ClientScript.GetPostBackEventReference(sourceVariationSourceHierarchyCheckBox, string.Empty);
		StringBuilder stringBuilder2 = new StringBuilder();
		stringBuilder2.AppendFormat(CultureInfo.InvariantCulture, "\r\n                        function mso_SourceLabelCheckBoxClicked(checkbox)\r\n                        {{\r\n                            if (checkbox.checked && !confirm('{0}'))\r\n                            {{\r\n                                checkbox.checked = !checkbox.checked;\r\n                            }}\r\n                            else\r\n                            {{\r\n                                {1};\r\n                            }}\r\n                        }}", new object[2]
		{
			stringBuilder.ToString(),
			postBackEventReference
		});
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(VariationLabelPage), "mso_SourceLabelCheckBoxScript", stringBuilder2.ToString());
		sourceVariationSourceHierarchyCheckBox.Attributes["onclick"] = "mso_SourceLabelCheckBoxClicked(this);";
		bool visible = sourceVariationPublishingTemplateDropDownList.Items.Count > 0;
		sourceVariationPublishingTemplateDropDownList.Visible = visible;
		bool flag2 = false;
		if (((UnsecuredLayoutsPageBase)this).Site.CompatibilityLevel >= 15)
		{
			flag2 = true;
			sourceVariationSourceHierarchyCheckBox.Visible = false;
			sourceVariationSourceHierarchyCheckBox.Enabled = false;
			sourceVariationSourceHierarchyCheckBox.Checked = true;
		}
		else
		{
			flag2 = sourceVariationSourceHierarchyCheckBox.Enabled && sourceVariationSourceHierarchyCheckBox.Checked;
			sourceVariationPublishingTemplateLabel.Visible = visible;
			sourceVariationPublishingTemplateLabel.Enabled = flag2;
			sourceVariationWarning.Visible = visible;
		}
		sourceVariationPublishingTemplateDropDownList.Enabled = flag2;
		variationPublishingTemplateValidator.Enabled = sourceVariationPublishingTemplateDropDownList.Enabled;
		if (flag)
		{
			sourceVariationPublishingTemplateDropDownList.Enabled = false;
			if (SPUtility.ContextCompatibilityLevel < 15)
			{
				sourceVariationPublishingTemplateLabel.Enabled = false;
			}
		}
	}

	protected virtual void DisableEditing()
	{
		labelTextBox.Enabled = false;
		languageDropDownList.Enabled = false;
		localeDropDownList.Enabled = false;
		hierarchyCreationSitesAndPagesRadioButtonList.Enabled = false;
		sourceVariationSourceHierarchyCheckBox.Enabled = false;
		sourceVariationPublishingTemplateLabel.Enabled = false;
		sourceVariationWarning.Visible = false;
	}

	protected void OkayButtonClick(object sender, EventArgs args)
	{
		if (!SPUtility.ValidateFormDigest() || !((Control)(object)this).Page.IsPostBack)
		{
			throw new SecurityException(Resources.GetString("ErrorSecurityValidationFailed"));
		}
		if (!((Page)(object)this).IsValid)
		{
			return;
		}
		using (VariationSettings variationSettings = VariationSettingsFactory.CreateVariationSettings(SPContext.Current.Site))
		{
			SPList variationLabelsList = variationSettings.VariationLabelsList;
			if (!DuplicateLabelCheck(variationSettings) || (UIMode == PageUIMode.Add && !createNewRootArea(SPContext.Current.Site)))
			{
				return;
			}
			SPListItem val;
			try
			{
				if (UIMode == PageUIMode.Add)
				{
					val = variationLabelsList.AddItem();
					((SPItem)val)["Hierarchy Is Created"] = false;
				}
				else
				{
					val = variationLabelsList.GetItemById(ListItemId);
					if (!(bool)((SPItem)val)["Hierarchy Is Created"] && !createNewRootArea(SPContext.Current.Site))
					{
						return;
					}
				}
			}
			catch (ArgumentException innerException)
			{
				throw new InvalidOperationException(Resources.GetString("ErrorListItemNotFound"), innerException);
			}
			val[SPBuiltInFieldId.Title] = labelTextBox.Text;
			((SPItem)val)["Description"] = descriptionTextBox.Text;
			((SPItem)val)["Flag Control Display Name"] = flagControlTextBox.Text;
			((SPItem)val)["Language"] = languageDropDownList.SelectedItem.Value;
			((SPItem)val)["Locale"] = localeDropDownList.SelectedItem.Value;
			((SPItem)val)["Is Source"] = sourceVariationSourceHierarchyCheckBox.Checked;
			OnOkVersioned(val);
			if (sourceVariationSourceHierarchyCheckBox.Checked)
			{
				variationSettings.SourceRootWebTemplate = sourceVariationPublishingTemplateDropDownList.SelectedItem.Value;
				variationSettings.Update();
			}
			((SPItem)val).Update();
		}
		if (UIMode == PageUIMode.Edit || UIMode == PageUIMode.Display)
		{
			SPUtility.Redirect("VariationLabels.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context);
			return;
		}
		if (SPUtility.ContextCompatibilityLevel >= 15)
		{
			VariationLabelsPage.EnqueueCreateHierarchiesWorkItemAndRedirectToSubmitVariationsPage(this, pageError);
			return;
		}
		if (FinishUrl == null)
		{
			FinishUrl = SPUtility.GetWebLayoutsFolder(base.CurrentPublishingWeb.Web) + "VariationLabels.aspx";
		}
		RedirectToFinishUrl((SPRedirectFlags)0);
	}

	protected void CancelButtonClick(object sender, EventArgs args)
	{
		SPUtility.Redirect("VariationLabels.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context);
	}

	private bool DuplicateLabelCheck(VariationSettings variationSettings)
	{
		SPListItem variationLabelItem = VariationLabel.GetVariationLabelItem(variationSettings, labelTextBox.Text);
		if (variationLabelItem != null && ((SPItem)variationLabelItem).ID != ListItemId)
		{
			pageError.Text = SPHttpUtility.NoEncode(Resources.GetString("VariantLabelAddDuplicateError"));
			return false;
		}
		return true;
	}

	private void languageDropDownListSelectedIndexChanged(object sender, EventArgs e)
	{
		if (sourceVariationSourceHierarchyCheckBox.Checked)
		{
			populateTemplates();
		}
	}

	internal static IEnumerable GetAncestors(CultureInfo culture)
	{
		for (CultureInfo currentCulture = culture; currentCulture != CultureInfo.InvariantCulture; currentCulture = currentCulture.Parent)
		{
			yield return currentCulture;
		}
	}

	internal static IEnumerator<CultureInfo> Languages(SPLanguageCollection langs)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		List<CultureInfo> list = new List<CultureInfo>(((SPBaseCollection)langs).Count);
		foreach (SPLanguage item in (SPBaseCollection)langs)
		{
			SPLanguage val = item;
			list.Add(new CultureInfo(val.LCID));
		}
		return list.GetEnumerator();
	}

	internal static IEnumerable EnumerateLanguages(IEnumerator<CultureInfo> languages)
	{
		CommonUtilities.ConfirmNotNull(languages, "languages");
		while (languages.MoveNext())
		{
			yield return languages.Current;
		}
	}

	internal static List<KeyValuePair<int, string>> GetListOfInstalledSiteLanguages(IEnumerator<CultureInfo> enumeratedCultures, SPLanguageCollection availableLanguages)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		List<KeyValuePair<int, string>> list = new List<KeyValuePair<int, string>>();
		foreach (CultureInfo item in EnumerateLanguages(enumeratedCultures))
		{
			int lCID = item.LCID;
			bool flag = false;
			foreach (SPLanguage item2 in (SPBaseCollection)availableLanguages)
			{
				SPLanguage val = item2;
				foreach (CultureInfo ancestor in GetAncestors(CultureInfo.GetCultureInfo(val.LCID)))
				{
					if (ancestor.LCID == lCID)
					{
						flag = true;
						list.Add(new KeyValuePair<int, string>(ancestor.LCID, val.DisplayName));
						break;
					}
				}
				if (flag)
				{
					break;
				}
			}
			if (!flag)
			{
				list.Add(new KeyValuePair<int, string>(lCID, item.DisplayName));
			}
		}
		return list;
	}

	private void populateLanguages()
	{
		List<KeyValuePair<int, string>> list = new List<KeyValuePair<int, string>>();
		SPLanguageCollection globalLanguages = SPLanguageSettings.GetGlobalLanguages(SPContext.Current.Site.CompatibilityLevel);
		list = GetListOfInstalledSiteLanguages(Languages(((UnsecuredLayoutsPageBase)this).Web.RegionalSettings.InstalledLanguages), globalLanguages);
		checked
		{
			if (list.Count == 1)
			{
				CultureInfo cultureInfo = new CultureInfo(list[0].Key);
				languageDropDownList.Items.Add(new ListItem(list[0].Value.ToString(CultureInfo.InvariantCulture), cultureInfo.Name));
			}
			else if (list.Count > 1)
			{
				languageDropDownList.Items.Add(new ListItem(Resources.GetString("VariantLabelPleaseSelect"), string.Empty));
				SortedList sortedList = new SortedList(new Comparer(new CultureInfo(Convert.ToInt32(CommonUtilities.GetCurrentUserOrWebCollationLCID(SPContext.Current.Web)))));
				for (int i = 0; i < list.Count; i++)
				{
					CultureInfo cultureInfo2 = new CultureInfo(list[i].Key);
					ListItem value = new ListItem(list[i].Value.ToString(CultureInfo.InvariantCulture), cultureInfo2.Name);
					sortedList.Add(list[i].Value.ToString(CultureInfo.InvariantCulture), value);
				}
				for (int j = 0; j < sortedList.Count; j++)
				{
					languageDropDownList.Items.Add((ListItem)sortedList.GetByIndex(j));
				}
			}
		}
	}

	private void populateLocales()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		localeDropDownList.Items.Add(new ListItem(Resources.GetString("VariantLabelPleaseSelect"), string.Empty));
		SortedList sortedList = new SortedList(new Comparer(new CultureInfo(Convert.ToInt32(CommonUtilities.GetCurrentUserOrWebCollationLCID(SPContext.Current.Web)))));
		foreach (SPLocale item in (SPBaseCollection)Locales)
		{
			SPLocale val = item;
			ListItem value = new ListItem(val.DisplayName, val.LCID.ToString(CultureInfo.InvariantCulture));
			sortedList.Add(val.DisplayName, value);
		}
		for (int i = 0; i < sortedList.Count; i = checked(i + 1))
		{
			localeDropDownList.Items.Add((ListItem)sortedList.GetByIndex(i));
		}
	}

	private void populateTemplates()
	{
		sourceVariationPublishingTemplateDropDownList.Items.Clear();
		int num = 0;
		int selectedIndex = 0;
		foreach (KeyValuePair<string, string> publishingTemplate in PublishingTemplates)
		{
			if (string.Equals(publishingTemplate.Key, "BLANKINTERNET#2", StringComparison.Ordinal))
			{
				selectedIndex = num;
			}
			sourceVariationPublishingTemplateDropDownList.Items.Add(new ListItem(publishingTemplate.Value, publishingTemplate.Key));
			num = checked(num + 1);
		}
		if (PublishingTemplates.Count > 0)
		{
			sourceVariationPublishingTemplateDropDownList.Visible = true;
			if (UIMode == PageUIMode.Add)
			{
				sourceVariationPublishingTemplateDropDownList.SelectedIndex = selectedIndex;
			}
		}
	}

	private static bool SourceLabelExists()
	{
		using VariationSettings variationSettings = VariationSettingsFactory.CreateVariationSettings(SPContext.Current.Site);
		SPList variationLabelsList = variationSettings.VariationLabelsList;
		SPQuery camlQuery = CamlHelper.GetCamlQuery(CamlQueryHelper.OperationType.Eq, "Is_x0020_Source", (SPFieldType)8, Store.GetWssBooleanFieldValueFromBoolean(boolValue: true).ToString());
		camlQuery.RowLimit = 1u;
		SPListItemCollection items = variationLabelsList.GetItems(camlQuery);
		if (((SPBaseCollection)items).Count > 0)
		{
			return true;
		}
		return false;
	}

	protected void ValidateLabelUrl(object sender, ServerValidateEventArgs e)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected O, but got Unknown
		if (e == null)
		{
			return;
		}
		e.IsValid = true;
		string labelWebUrl = labelTextBox.Text;
		if (!labelTextBox.Enabled || string.IsNullOrEmpty(labelWebUrl))
		{
			return;
		}
		Guid siteID = ((UnsecuredLayoutsPageBase)this).Site.ID;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			SPSite val = new SPSite(siteID);
			try
			{
				CachedVariationSettings cachedVariationSettings = CachedVariationSettings.CreateVariationSettings(val);
				string rootPublishingWebUrl = cachedVariationSettings.RootPublishingWebUrl;
				if (!string.IsNullOrEmpty(rootPublishingWebUrl))
				{
					labelWebUrl = CommonUtilities.ConcatUrls(rootPublishingWebUrl, labelWebUrl);
					SPWeb val2 = val.OpenWeb(CommonUtilities.GetSiteRelativeUrlFromFullUrl(labelWebUrl));
					try
					{
						if (val2.Exists)
						{
							e.IsValid = false;
							((BaseValidator)(object)labelUrlValidator).ErrorMessage = SPHttpUtility.HtmlEncode(Resources.GetFormattedString("NewVariationSiteErrorTargetWebAlreadyExist", labelWebUrl));
						}
						return;
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
				if (SPUtility.ContextCompatibilityLevel < 15)
				{
					e.IsValid = false;
					((BaseValidator)(object)labelUrlValidator).ErrorMessage = SPHttpUtility.HtmlEncode(Resources.GetString("VariationLabelsCreateHierarchiesErrorNoRootVarWeb"));
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
	}

	protected virtual bool createNewRootArea(SPSite currentSite)
	{
		return true;
	}
}
