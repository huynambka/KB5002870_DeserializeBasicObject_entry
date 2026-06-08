using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.TranslationServices;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Internal.CodeBehind;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Translation.CodeBehind;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class VariationLabelWizard : BasePublishingPage
{
	private enum StageId
	{
		None,
		LocaleAndLanguageStage,
		LabelNameStage,
		TranslationPreferencesStage,
		AutomationStage,
		SummaryStage
	}

	private enum WizardMode
	{
		Create,
		Edit,
		View
	}

	protected sealed class NavigationSection : IDisposable
	{
		private bool? enabled;

		private PublishingWeb SourceWeb { get; set; }

		private PublishingWeb TargetWeb { get; set; }

		private VariationLabelWizard Parent { get; set; }

		internal bool ShouldEnable
		{
			get
			{
				if (!enabled.HasValue)
				{
					enabled = ShouldEnableNavigation();
				}
				return enabled.Value;
			}
		}

		private bool Disposed { get; set; }

		internal NavigationSection(VariationLabelWizard parent)
		{
			CommonUtilities.ConfirmNotNull((object)parent, "parent");
			Parent = parent;
		}

		private bool ShouldEnableNavigation()
		{
			if (Parent.ListItemId < 0)
			{
				return false;
			}
			VariationLabel sourceLabel = null;
			VariationLabel targetLabel = null;
			if (!TryGetLabels(out sourceLabel, out targetLabel))
			{
				return false;
			}
			if (TargetWeb == null)
			{
				string siteRelativeUrlFromFullUrl = CommonUtilities.GetSiteRelativeUrlFromFullUrl(targetLabel.TopWebUrl);
				SPWeb val = ((UnsecuredLayoutsPageBase)Parent).Site.OpenWeb(siteRelativeUrlFromFullUrl);
				TargetWeb = PublishingWeb.GetPublishingWeb(val);
			}
			Dictionary<string, NavigationTermSet> cachedNavigationTermSets = TargetWeb.GetCachedNavigationTermSets(false, false, false);
			if (cachedNavigationTermSets != null && cachedNavigationTermSets.Count != 0)
			{
				return false;
			}
			if (SourceWeb == null)
			{
				string siteRelativeUrlFromFullUrl2 = CommonUtilities.GetSiteRelativeUrlFromFullUrl(sourceLabel.TopWebUrl);
				SPWeb val2 = ((UnsecuredLayoutsPageBase)Parent).Site.OpenWeb(siteRelativeUrlFromFullUrl2);
				SourceWeb = PublishingWeb.GetPublishingWeb(val2);
			}
			cachedNavigationTermSets = SourceWeb.GetCachedNavigationTermSets(false, false, false);
			if (cachedNavigationTermSets == null || cachedNavigationTermSets.Count == 0)
			{
				return false;
			}
			return true;
		}

		private bool TryGetLabels(out VariationLabel sourceLabel, out VariationLabel targetLabel)
		{
			sourceLabel = null;
			targetLabel = null;
			ReadOnlyCollection<VariationLabel> labels = Variations.GetLabels(((UnsecuredLayoutsPageBase)Parent).Site);
			foreach (VariationLabel item in labels)
			{
				if (item.BackingItemID == Parent.ListItemId)
				{
					targetLabel = item;
				}
				else if (item.IsSource)
				{
					sourceLabel = item;
				}
				if (sourceLabel != null && targetLabel != null)
				{
					break;
				}
			}
			if (sourceLabel != null && sourceLabel.IsHierarchyCreated && targetLabel != null)
			{
				return targetLabel.IsHierarchyCreated;
			}
			return false;
		}

		private void InitializeNavigationSection(bool enable)
		{
			if (enable)
			{
				Parent.literalNavigationSection.Visible = true;
				Parent.labelNavigationDescription.Visible = true;
				Parent.buttonCopyNavigation.Visible = true;
				Parent.buttonCopyNavigation.Enabled = true;
			}
			else
			{
				Parent.literalNavigationSection.Visible = false;
				Parent.labelNavigationDescription.Visible = false;
				Parent.buttonCopyNavigation.Visible = false;
				Parent.buttonCopyNavigation.Enabled = false;
			}
		}

		internal void InitializeNavigationSection()
		{
			InitializeNavigationSection(ShouldEnable);
		}

		internal void CopyNavigation()
		{
			if (!ShouldEnable)
			{
				throw new InvalidOperationException();
			}
			SourceWeb.ReuseSourceTaxonomyNavigationDeep(TargetWeb, TargetWeb.Label);
			InitializeNavigationSection(enable: false);
		}

		private void Dispose(bool disposing)
		{
			if (Disposed)
			{
				return;
			}
			if (disposing)
			{
				if (SourceWeb != null)
				{
					SourceWeb.Web.Close();
					SourceWeb = null;
				}
				if (TargetWeb != null)
				{
					TargetWeb.Web.Close();
					TargetWeb = null;
				}
			}
			Disposed = true;
		}

		public void Dispose()
		{
			Dispose(disposing: true);
			GC.SuppressFinalize(this);
		}
	}

	private const char LoginNameSeparator = ',';

	private const char NameSeparator = ';';

	protected bool isSourceVariation;

	private string variationsWizardUrl = "VariationLabelWizard.aspx";

	protected Button buttonPreviousStep;

	protected Button buttonNextStep;

	protected Button buttonCancel;

	protected Label labelErrors;

	protected Literal browserWindowTitle;

	protected Literal pageTitle;

	protected LinkButton linkButtonSkip;

	protected ButtonSection buttonSectionSkip;

	protected Panel navigationPanel;

	protected Panel mainTablePanel;

	protected LinkButton leftNavigationLocaleStage;

	protected LinkButton leftNavigationNameStage;

	protected LinkButton leftNavigationTranslationStage;

	protected LinkButton leftNavigationAutomationStage;

	protected LinkButton leftNavigationSummaryStage;

	protected InputFormSection idLanguageSection;

	protected InputFormSection idLocaleSection;

	protected DropDownList languageDropDownList;

	protected DropDownList localeDropDownList;

	protected InputFormSection idLabelAndDescriptionSection;

	protected InputFormSection idDisplayNameSection;

	protected InputFormTextBox textBoxLabelName;

	protected InputFormTextBox textBoxDescription;

	protected InputFormTextBox textBoxDisplayName;

	protected UrlValidator displayNameUrlValidator;

	protected InputFormSection idHierarchyCreationSection;

	protected InputFormRadioButton creationModeSitesAndPagesButton;

	protected InputFormRadioButton creationModeSitesOnlyButton;

	protected InputFormRadioButton creationModeRootSiteOnlyButton;

	protected Label pageUrlLabelPrefix;

	protected Label pageUrlLabelSuffix;

	protected InputFormSection idMachineTranslationSection;

	protected InputFormSection idHumanTranslationSection;

	protected RadioButton machineTranslationTrue;

	protected RadioButton machineTranslationFalse;

	protected RadioButton humanTranslationTrue;

	protected RadioButton humanTranslationFalse;

	protected DropDownList machineLanguageDropDownList;

	protected DropDownList humanLanguageDropDownList;

	protected InputFormSection idPageUpdateBehaviorSection;

	protected InputFormSection idOwnerSection;

	protected InputFormRadioButton automaticUpdateTrue;

	protected PeopleEditor ownerPicker;

	protected InputFormCustomValidator ownerValidator;

	protected Label updateSectionDescription;

	protected Literal literalReviewStageLanguage;

	protected Literal literalReviewStageNaming;

	protected Literal literalReviewStageTranslation;

	protected Literal literalReviewStageAutomation;

	protected HtmlGenericControl idReviewSection;

	protected HyperLink linkReviewLanguage;

	protected HyperLink linkReviewLocale;

	protected HtmlGenericControl permanentSettingsForLanguageStageSection;

	protected Label literalPermSettingsLanguage;

	protected HyperLink linkReviewDisplayName;

	protected HyperLink linkReviewLabel;

	protected HyperLink linkReviewDescription;

	protected Literal reviewCreationModeHeader;

	protected HyperLink linkHierarchyCreationMode;

	protected HtmlGenericControl permanentSettingsForNameStageSection;

	protected Label literalPermSettingsName;

	protected HyperLink linkHumanTranslation;

	protected HyperLink linkMachineTranslation;

	protected HyperLink linkAutoUpdate;

	protected HyperLink linkOwners;

	protected Label labelErrorLanguage;

	protected Label labelErrorLocale;

	protected Label labelErrorDescription;

	protected Label labelErrorDisplayName;

	protected Label labelErrorLabel;

	protected Label labelErrorHumanTranslation;

	protected Label labelErrorMachineTranslation;

	protected Label labelErrorAutoUpdate;

	protected NavigationSection navigation;

	protected Literal literalNavigationSection;

	protected Label labelNavigationDescription;

	protected Button buttonCopyNavigation;

	private string argId = "id";

	private string argMode = "mode";

	private string argStage = "stage";

	private string argLanguage = "language";

	private string argLocale = "locale";

	private string argLabel = "label";

	private string argDisplayName = "dn";

	private string argDescription = "des";

	private string argHumanTranslationLanguage = "htl";

	private string argMachineTranslationLanguage = "mtl";

	private string argAutomaticUpdate = "autoupdate";

	private string argOwner = "owner";

	private string argHierarchyCreationMode = "hcm";

	private string redirectPage = "VariationLabels.aspx";

	private int listItemIdCached = -1;

	private SPListItem labelListItemCached;

	private bool? isHierarchyCreatedCached = null;

	private bool? isSourceLabelCached = null;

	protected override bool RequireSiteAdministrator => true;

	private IEnumerator<CultureInfo> MTLanguages
	{
		get
		{
			IEnumerator<CultureInfo> result = null;
			if (((UnsecuredLayoutsPageBase)this).Site.WebApplication.UseClaimsAuthentication)
			{
				try
				{
					SPServiceContext current = SPServiceContext.Current;
					if (TranslationJob.IsServiceEnabled(current))
					{
						result = TranslationJob.EnumerateSupportedLanguages(current).GetEnumerator();
					}
					else
					{
						DisableMachineTranslationUI();
					}
				}
				catch (SPException)
				{
					DisableMachineTranslationUI();
				}
			}
			else
			{
				DisableMachineTranslationUI(TranslationResources.GetString("VariationLabelWizardMTServiceNotConfigured"));
			}
			return result;
		}
	}

	private bool IsSourceLocaleSupportedByMachineTranslation
	{
		get
		{
			CachedVariationSettings val = CachedVariationSettings.CreateVariationSettings(SPContext.Current.Site);
			VariationLabel sourceLabel = val.SourceLabel;
			int result = 0;
			IEnumerator<CultureInfo> mTLanguages = MTLanguages;
			if (sourceLabel != null && mTLanguages != null && int.TryParse(sourceLabel.Locale, out result))
			{
				try
				{
					CultureInfo cultureInfo = new CultureInfo(result);
					foreach (CultureInfo item in VariationLabelPage.EnumerateLanguages(mTLanguages))
					{
						foreach (CultureInfo ancestor in VariationLabelPage.GetAncestors(cultureInfo))
						{
							if (item.LCID == ancestor.LCID)
							{
								return true;
							}
						}
					}
					return false;
				}
				catch (ArgumentOutOfRangeException)
				{
					return false;
				}
				catch (CultureNotFoundException)
				{
					return false;
				}
			}
			return false;
		}
	}

	private SPLocaleCollection Locales => ((UnsecuredLayoutsPageBase)this).Web.RegionalSettings.Locales;

	private int ListItemId
	{
		get
		{
			if (listItemIdCached == -1 && !string.IsNullOrEmpty(((Page)this).Request.QueryString[argId]) && !int.TryParse(((Page)this).Request.QueryString[argId], out listItemIdCached))
			{
				listItemIdCached = -1;
			}
			return listItemIdCached;
		}
	}

	private SPListItem LabelListItem
	{
		get
		{
			if (labelListItemCached == null && ListItemId != -1)
			{
				SPList variationLabelsList = CachedVariationSettings.GetVariationLabelsList(SPContext.Current.Web);
				try
				{
					labelListItemCached = variationLabelsList.GetItemById(ListItemId);
				}
				catch (ArgumentException)
				{
				}
			}
			return labelListItemCached;
		}
	}

	private static int SourceLabelLocaleLCID
	{
		get
		{
			string locale = SourceLabel.Locale;
			return int.Parse(locale, CultureInfo.InvariantCulture);
		}
	}

	private static int SourceLabelLanguageLCID
	{
		get
		{
			int sourceLabelLocaleLCID = SourceLabelLocaleLCID;
			CultureInfo cultureInfo = new CultureInfo(sourceLabelLocaleLCID);
			int num = -1;
			if (cultureInfo.IsNeutralCulture || cultureInfo.Parent == CultureInfo.InvariantCulture)
			{
				return cultureInfo.LCID;
			}
			return cultureInfo.Parent.LCID;
		}
	}

	private static VariationLabel SourceLabel
	{
		get
		{
			CachedVariationSettings val = CachedVariationSettings.CreateVariationSettings(SPContext.Current.Site.ID);
			if (val.SourceLabel == null)
			{
				ULS.SendTraceTag(1638789u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "VariationLabelWizard: SourceLabel: Source Label not created.");
				throw new InvalidOperationException();
			}
			return val.SourceLabel;
		}
	}

	private bool IsHierarchyCreated
	{
		get
		{
			if (!isHierarchyCreatedCached.HasValue)
			{
				SPListItem labelListItem = LabelListItem;
				if (labelListItem != null)
				{
					isHierarchyCreatedCached = bool.Parse(((SPItem)labelListItem)["Hierarchy Is Created"].ToString());
				}
				else
				{
					isHierarchyCreatedCached = false;
				}
			}
			return isHierarchyCreatedCached.Value;
		}
	}

	private bool IsSourceLabel
	{
		get
		{
			if (!isSourceLabelCached.HasValue)
			{
				if (LabelListItem != null)
				{
					isSourceLabelCached = bool.Parse(((SPItem)LabelListItem)["Is_x0020_Source"].ToString());
				}
				else
				{
					isSourceLabelCached = false;
				}
			}
			return isSourceLabelCached.Value;
		}
	}

	private WizardMode CurrentMode
	{
		get
		{
			if (ListItemId == -1)
			{
				return WizardMode.Create;
			}
			if (string.IsNullOrEmpty(((Page)this).Request.QueryString[argMode]))
			{
				return WizardMode.View;
			}
			return WizardMode.Edit;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		if (SPContext.Current != null && ((Page)this).Request.QueryString != null && !string.IsNullOrEmpty(((Page)this).Request.QueryString[argId]))
		{
			bool flag = false;
			SPList variationLabelsList = CachedVariationSettings.GetVariationLabelsList(SPContext.Current.Site.RootWeb);
			SPListItem val = null;
			try
			{
				val = variationLabelsList.GetItemById(int.Parse(((Page)this).Request.QueryString[argId], CultureInfo.InvariantCulture));
			}
			catch (ArgumentException)
			{
				labelErrors.Text = Resources.GetString("VariationLabelsListAlreadyDeleted");
				navigationPanel.Visible = false;
				mainTablePanel.Visible = false;
				buttonPreviousStep.Visible = false;
				buttonNextStep.Visible = false;
				buttonCancel.Text = SPResource.GetString(CultureInfo.CurrentCulture, "PageStateOkButton", new object[0]);
				linkButtonSkip.Visible = false;
				return;
			}
			if (CommonUtilities.GetBoolProperty(((SPItem)val)["Is Source"], false))
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("VariationLabel.aspx?");
				stringBuilder.Append(((Page)this).Request.QueryString);
				((BasePublishingPage)this).FinishUrl = "VariationLabels.aspx";
				SPUtility.Redirect(stringBuilder.ToString(), (SPRedirectFlags)5, ((Control)(object)this).Context);
				return;
			}
		}
		if (((Control)(object)this).Page.IsPostBack)
		{
			return;
		}
		idReviewSection.Visible = false;
		((Control)(object)idPageUpdateBehaviorSection).Visible = false;
		((Control)(object)idMachineTranslationSection).Visible = false;
		((Control)(object)idHumanTranslationSection).Visible = false;
		((Control)(object)idLabelAndDescriptionSection).Visible = false;
		((Control)(object)idDisplayNameSection).Visible = false;
		((Control)(object)idLanguageSection).Visible = false;
		((Control)(object)idLocaleSection).Visible = false;
		((Control)(object)idHierarchyCreationSection).Visible = false;
		((Control)(object)idOwnerSection).Visible = false;
		((WebControl)(object)ownerValidator).Enabled = false;
		if (SPContext.Current == null)
		{
			return;
		}
		StageId currentStage = StageId.LocaleAndLanguageStage;
		if (((Page)this).Request.QueryString != null)
		{
			if (!string.IsNullOrEmpty(((Page)this).Request.QueryString[argStage]))
			{
				currentStage = (StageId)Enum.Parse(typeof(StageId), ((Page)this).Request.QueryString[argStage]);
			}
			else if (!string.IsNullOrEmpty(((Page)this).Request.QueryString[argId]))
			{
				currentStage = StageId.SummaryStage;
				if (!string.IsNullOrEmpty(((Page)this).Request.QueryString[argMode]))
				{
					browserWindowTitle.Text = TranslationResources.GetString("VariationWizardEditTitle");
					pageTitle.Text = TranslationResources.GetString("VariationWizardEditTitle");
				}
				else
				{
					browserWindowTitle.Text = TranslationResources.GetString("VariationWizardViewTitle");
					pageTitle.Text = TranslationResources.GetString("VariationWizardViewTitle");
				}
			}
		}
		SetupUIForWizardStage(currentStage);
	}

	protected override void OnUnload(EventArgs e)
	{
		((Control)this).OnUnload(e);
		if (navigation != null)
		{
			navigation.Dispose();
			navigation = null;
		}
	}

	protected void ButtonBackClicked(object sender, EventArgs e)
	{
		ChangeStage(advanceStage: false);
	}

	protected void ButtonContinueClicked(object sender, EventArgs e)
	{
		ChangeStage(advanceStage: true);
	}

	private static string GetTargetStage(StageId currentStage, bool advanceStage)
	{
		return Enum.GetName(value: currentStage switch
		{
			StageId.LocaleAndLanguageStage => advanceStage ? StageId.LabelNameStage : StageId.None, 
			StageId.LabelNameStage => (!advanceStage) ? StageId.LocaleAndLanguageStage : (IsTranslationFeatureEnabled() ? StageId.TranslationPreferencesStage : StageId.AutomationStage), 
			StageId.TranslationPreferencesStage => advanceStage ? StageId.AutomationStage : StageId.LabelNameStage, 
			StageId.AutomationStage => advanceStage ? StageId.SummaryStage : (IsTranslationFeatureEnabled() ? StageId.TranslationPreferencesStage : StageId.LabelNameStage), 
			StageId.SummaryStage => (!advanceStage) ? StageId.AutomationStage : StageId.None, 
			_ => throw new InvalidOperationException(), 
		}, enumType: typeof(StageId));
	}

	private void ChangeStage(bool advanceStage)
	{
		NameValueCollection queryString = CopyQueryString(((Page)this).Request.QueryString);
		StageId currentStage = StageId.LocaleAndLanguageStage;
		if (!string.IsNullOrEmpty(((Page)this).Request.QueryString[argStage]))
		{
			currentStage = (StageId)Enum.Parse(typeof(StageId), ((Page)this).Request.QueryString[argStage]);
		}
		else if (!string.IsNullOrEmpty(((Page)this).Request.QueryString[argId]))
		{
			currentStage = StageId.SummaryStage;
		}
		AddQueryArgumentToCollection(queryString, argStage, GetTargetStage(currentStage, advanceStage));
		string pageToRedirectTo = null;
		if (ShouldTransition(currentStage, advanceStage, queryString, out pageToRedirectTo))
		{
			SPUtility.Redirect(pageToRedirectTo, (SPRedirectFlags)5, ((Control)(object)this).Context, CreateQueryString(queryString));
		}
	}

	private bool ShouldTransition(StageId currentStage, bool advanceStage, NameValueCollection queryString, out string pageToRedirectTo)
	{
		bool result = true;
		pageToRedirectTo = variationsWizardUrl;
		switch (currentStage)
		{
		case StageId.LocaleAndLanguageStage:
			result = ShouldTransitionFromLocaleAndLanguageStage(queryString);
			break;
		case StageId.LabelNameStage:
			result = ShouldTransitionFromLabelNameStage(queryString);
			break;
		case StageId.TranslationPreferencesStage:
			result = ShouldTransitionFromTranslationPreferencesStage(queryString);
			break;
		case StageId.AutomationStage:
			result = ShouldTransitionFromAutomationStage(queryString);
			break;
		case StageId.SummaryStage:
			if (advanceStage)
			{
				if (!ValidateAndSubmit())
				{
					result = false;
					break;
				}
				pageToRedirectTo = redirectPage;
				queryString = null;
			}
			break;
		default:
			throw new InvalidOperationException();
		}
		return result;
	}

	private bool ShouldTransitionFromLocaleAndLanguageStage(NameValueCollection queryString)
	{
		bool flag = true;
		if (languageDropDownList.SelectedIndex == 0 && languageDropDownList.Items.Count > 1)
		{
			labelErrors.Text = TranslationResources.GetString("VariationLabelWizardSelectValidSiteTemplateLanguage");
			flag = false;
		}
		if (localeDropDownList.SelectedIndex == 0 && localeDropDownList.Items.Count > 1)
		{
			labelErrors.Text = TranslationResources.GetString("VariationLabelWizardSelectValidLocale");
			flag = false;
		}
		if (flag && IsValidLcid(languageDropDownList.SelectedValue, allowNullOrEmpty: false, labelErrors) && IsValidLcid(localeDropDownList.SelectedValue, allowNullOrEmpty: false, labelErrors))
		{
			if (!string.IsNullOrWhiteSpace(queryString[argLocale]) && ListItemId == -1 && queryString[argLocale] != localeDropDownList.SelectedValue)
			{
				queryString.Remove(argLabel);
				queryString.Remove(argDisplayName);
				queryString.Remove(argHumanTranslationLanguage);
				queryString.Remove(argMachineTranslationLanguage);
			}
			AddQueryArgumentToCollection(queryString, argLanguage, languageDropDownList.SelectedValue);
			AddQueryArgumentToCollection(queryString, argLocale, localeDropDownList.SelectedValue);
		}
		else
		{
			flag = false;
		}
		return flag;
	}

	private bool ShouldTransitionFromLabelNameStage(NameValueCollection queryString)
	{
		bool result = true;
		if (((CheckBox)(object)creationModeRootSiteOnlyButton).Checked)
		{
			AddQueryArgumentToCollection(queryString, argHierarchyCreationMode, ((Enum)(HierarchyCreation)0).ToString("d"));
		}
		else if (((CheckBox)(object)creationModeSitesOnlyButton).Checked)
		{
			AddQueryArgumentToCollection(queryString, argHierarchyCreationMode, ((Enum)(HierarchyCreation)1).ToString("d"));
		}
		else
		{
			AddQueryArgumentToCollection(queryString, argHierarchyCreationMode, ((Enum)(HierarchyCreation)2).ToString("d"));
		}
		if (IsValidString(((TextBox)(object)textBoxLabelName).Text, allowNullOrEmpty: false, labelErrors) && IsValidString(((TextBox)(object)textBoxDisplayName).Text, allowNullOrEmpty: false, labelErrors) && IsValidString(((TextBox)(object)textBoxDescription).Text, allowNullOrEmpty: false, labelErrors, 256))
		{
			AddQueryArgumentToCollection(queryString, argLabel, ((TextBox)(object)textBoxLabelName).Text);
			AddQueryArgumentToCollection(queryString, argDisplayName, ((TextBox)(object)textBoxDisplayName).Text);
			AddQueryArgumentToCollection(queryString, argDescription, ((TextBox)(object)textBoxDescription).Text);
		}
		else
		{
			result = false;
		}
		return result;
	}

	private bool ShouldTransitionFromTranslationPreferencesStage(NameValueCollection queryString)
	{
		bool result = true;
		if (humanTranslationTrue.Checked)
		{
			if (IsValidLcid(humanLanguageDropDownList.SelectedValue, allowNullOrEmpty: false, labelErrors))
			{
				AddQueryArgumentToCollection(queryString, argHumanTranslationLanguage, humanLanguageDropDownList.SelectedValue);
			}
			else
			{
				labelErrors.Text = TranslationResources.GetString("VariationWizardInvalidHTSelection");
				result = false;
			}
		}
		else
		{
			AddQueryArgumentToCollection(queryString, argHumanTranslationLanguage, string.Empty);
		}
		if (machineTranslationTrue.Enabled && machineTranslationTrue.Checked)
		{
			if (IsValidLcid(machineLanguageDropDownList.SelectedValue, allowNullOrEmpty: false, labelErrors))
			{
				AddQueryArgumentToCollection(queryString, argMachineTranslationLanguage, machineLanguageDropDownList.SelectedValue);
			}
			else
			{
				labelErrors.Text = TranslationResources.GetString("VariationWizardInvalidMTSelection");
				result = false;
			}
		}
		else
		{
			AddQueryArgumentToCollection(queryString, argMachineTranslationLanguage, string.Empty);
		}
		return result;
	}

	private bool ShouldTransitionFromAutomationStage(NameValueCollection queryString)
	{
		if (((CheckBox)(object)automaticUpdateTrue).Checked)
		{
			AddQueryArgumentToCollection(queryString, argAutomaticUpdate, "1");
		}
		else
		{
			AddQueryArgumentToCollection(queryString, argAutomaticUpdate, "0");
		}
		AddQueryArgumentToCollection(queryString, argOwner, SPHttpUtility.UrlKeyValueEncode(ownerPicker.CommaSeparatedAccounts));
		((EntityEditor)ownerPicker).Validate();
		return ((Control)(object)this).Page.IsValid;
	}

	private static string CreateQueryString(NameValueCollection queryString)
	{
		if (queryString == null)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string key in queryString.Keys)
		{
			stringBuilder.AppendFormat("{0}={1}&", key, queryString[key]);
		}
		stringBuilder.Remove(checked(stringBuilder.Length - 1), 1);
		return stringBuilder.ToString();
	}

	private static NameValueCollection CopyQueryString(NameValueCollection queryString)
	{
		NameValueCollection nameValueCollection = new NameValueCollection(queryString.Count);
		foreach (string key in queryString.Keys)
		{
			nameValueCollection.Add(key, HttpUtility.UrlEncode(queryString[key]));
		}
		return nameValueCollection;
	}

	protected void ValidateOwner(object sender, ServerValidateEventArgs e)
	{
		VariationLabelPage15.ValidateOwner(e, ownerValidator, ownerPicker, ((UnsecuredLayoutsPageBase)this).Site);
	}

	private bool ValidateAndSubmit()
	{
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest() || !((Control)(object)this).Page.IsPostBack)
		{
			throw new SecurityException(Resources.GetString("ErrorSecurityValidationFailed"));
		}
		if (!((Control)(object)this).Page.IsValid)
		{
			return false;
		}
		NameValueCollection nameValueCollection = new NameValueCollection();
		foreach (string key in ((Page)this).Request.QueryString.Keys)
		{
			nameValueCollection.Add(key, HttpUtility.UrlDecode(((Page)this).Request.QueryString[key]));
		}
		if (IsValidQueryString(nameValueCollection))
		{
			VariationSettings val = VariationSettingsFactory.CreateVariationSettings(SPContext.Current.Site);
			try
			{
				SPList variationLabelsList = val.VariationLabelsList;
				SPListItem val2 = null;
				bool flag = ListItemId != -1;
				WizardMode currentMode = CurrentMode;
				if (!DuplicateLabelCheck(val, nameValueCollection))
				{
					return false;
				}
				val2 = ((currentMode != WizardMode.Create) ? LabelListItem : variationLabelsList.AddItem());
				if (!flag || (currentMode == WizardMode.Edit && !IsHierarchyCreated))
				{
					if (!string.IsNullOrEmpty(nameValueCollection[argLabel]))
					{
						val2[SPBuiltInFieldId.Title] = nameValueCollection[argLabel];
					}
					if (!string.IsNullOrEmpty(nameValueCollection[argDisplayName]))
					{
						((SPItem)val2)["Flag Control Display Name"] = nameValueCollection[argDisplayName];
					}
					if (!string.IsNullOrEmpty(nameValueCollection[argLanguage]))
					{
						((SPItem)val2)["Language"] = new CultureInfo(int.Parse(nameValueCollection[argLanguage], CultureInfo.InvariantCulture)).Name;
					}
					if (!string.IsNullOrEmpty(nameValueCollection[argLocale]))
					{
						((SPItem)val2)["Locale"] = nameValueCollection[argLocale];
					}
					((SPItem)val2)["Hierarchy Is Created"] = false;
					HierarchyCreation val3 = (HierarchyCreation)2;
					if (!string.IsNullOrEmpty(nameValueCollection[argHierarchyCreationMode]))
					{
						val3 = GetCreationModeFromQueryString(nameValueCollection[argHierarchyCreationMode]);
					}
					((SPItem)val2)["Hierarchy Creation Mode"] = VariationLabel.GetHierarchyCreationStringFromMode(val3);
					((SPItem)val2)["Is Source"] = false;
				}
				if (!string.IsNullOrEmpty(nameValueCollection[argDescription]))
				{
					((SPItem)val2)["Description"] = nameValueCollection[argDescription];
				}
				if (nameValueCollection[argAutomaticUpdate] != null)
				{
					((SPItem)val2)["NotificationMode"] = string.CompareOrdinal(nameValueCollection[argAutomaticUpdate], "1") != 0;
				}
				if (IsTranslationFeatureEnabled())
				{
					if (nameValueCollection[argMachineTranslationLanguage] != null)
					{
						val2[TranslationFieldIds.IsMachineTranslationEnabledFieldId] = !string.IsNullOrEmpty(nameValueCollection[argMachineTranslationLanguage]);
						val2[TranslationFieldIds.MachineTranslationLanguageFieldId] = nameValueCollection[argMachineTranslationLanguage];
					}
					if (nameValueCollection[argHumanTranslationLanguage] != null)
					{
						val2[TranslationFieldIds.IsHumanTranslationEnabledFieldId] = !string.IsNullOrEmpty(nameValueCollection[argHumanTranslationLanguage]);
						val2[TranslationFieldIds.HumanTranslationLanguageFieldId] = nameValueCollection[argHumanTranslationLanguage];
					}
				}
				val2.Properties["LabelOwner"] = SPHttpUtility.UrlKeyValueDecode(nameValueCollection[argOwner]);
				((SPItem)val2).Update();
				return true;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		return false;
	}

	private bool IsValidQueryString(NameValueCollection queryString)
	{
		bool flag;
		bool flag2;
		bool flag3;
		bool flag4;
		bool flag5;
		bool flag6;
		bool flag7;
		bool result;
		if (string.IsNullOrEmpty(queryString[argId]))
		{
			flag = IsValidLcid(queryString[argLocale], allowNullOrEmpty: false, labelErrorLocale);
			flag2 = IsValidLcid(queryString[argLanguage], allowNullOrEmpty: false, labelErrorLanguage);
			flag3 = IsValidString(queryString[argDisplayName], allowNullOrEmpty: false, labelErrorDisplayName);
			flag4 = IsValidString(queryString[argDescription], allowNullOrEmpty: false, labelErrorDescription, 256);
			flag5 = IsValidString(queryString[argLabel], allowNullOrEmpty: false, labelErrorLabel);
			flag6 = IsValidLcid(queryString[argHumanTranslationLanguage], allowNullOrEmpty: true, labelErrorHumanTranslation);
			flag7 = IsValidLcid(queryString[argMachineTranslationLanguage], allowNullOrEmpty: true, labelErrorMachineTranslation);
			result = IsValidBooleanInteger(queryString[argAutomaticUpdate], allowNullOrEmpty: true, labelErrorAutoUpdate);
		}
		else
		{
			flag = IsValidLcid(queryString[argLocale], allowNullOrEmpty: true, labelErrorLocale);
			flag2 = IsValidLcid(queryString[argLanguage], allowNullOrEmpty: true, labelErrorLanguage);
			flag3 = IsValidString(queryString[argDisplayName], allowNullOrEmpty: true, labelErrorDisplayName);
			flag4 = IsValidString(queryString[argDescription], allowNullOrEmpty: true, labelErrorDescription, 256);
			flag5 = IsValidString(queryString[argLabel], allowNullOrEmpty: true, labelErrorLabel);
			flag6 = IsValidLcid(queryString[argHumanTranslationLanguage], allowNullOrEmpty: true, labelErrorHumanTranslation);
			flag7 = IsValidLcid(queryString[argMachineTranslationLanguage], allowNullOrEmpty: true, labelErrorMachineTranslation);
			result = IsValidBooleanInteger(queryString[argAutomaticUpdate], allowNullOrEmpty: true, labelErrorAutoUpdate);
		}
		if (flag7 && !string.IsNullOrEmpty(queryString[argMachineTranslationLanguage]))
		{
			int num = int.Parse(queryString[argMachineTranslationLanguage], CultureInfo.InvariantCulture);
			if (num == SourceLabelLanguageLCID)
			{
				labelErrorMachineTranslation.Text = TranslationResources.GetString("VariationWizardErrorInvalidLcid");
				return false;
			}
		}
		if (flag6 && !string.IsNullOrEmpty(queryString[argHumanTranslationLanguage]))
		{
			int num2 = int.Parse(queryString[argHumanTranslationLanguage], CultureInfo.InvariantCulture);
			if (num2 == SourceLabelLocaleLCID)
			{
				labelErrorHumanTranslation.Text = TranslationResources.GetString("VariationWizardErrorInvalidLcid");
				return false;
			}
		}
		if (flag && flag2 && flag3 && flag4 && flag5 && flag6 && flag7)
		{
			return result;
		}
		return false;
	}

	private static bool IsValidBooleanInteger(string val, bool allowNullOrEmpty, Label outputLabel)
	{
		try
		{
			if (allowNullOrEmpty && string.IsNullOrEmpty(val))
			{
				return true;
			}
			int num = int.Parse(val, CultureInfo.InvariantCulture);
			if (num == 0 || num == 1)
			{
				return true;
			}
			throw new InvalidOperationException();
		}
		catch (ArgumentNullException)
		{
			outputLabel.Text = TranslationResources.GetString("VariationWizardErrorInvalidBoolean");
			return false;
		}
		catch (FormatException)
		{
			outputLabel.Text = TranslationResources.GetString("VariationWizardErrorInvalidBoolean");
			return false;
		}
		catch (OverflowException)
		{
			outputLabel.Text = TranslationResources.GetString("VariationWizardErrorInvalidBoolean");
			return false;
		}
		catch (InvalidOperationException)
		{
			outputLabel.Text = TranslationResources.GetString("VariationWizardErrorInvalidBoolean");
			return false;
		}
	}

	private static bool IsValidString(string val, bool allowNullOrEmpty, Label outputLabel, int maxLength = 128)
	{
		if (allowNullOrEmpty && string.IsNullOrEmpty(val))
		{
			return true;
		}
		if (val.Length > maxLength)
		{
			outputLabel.Text = TranslationResources.GetString("VariationWizardErrorStringTooLarge");
			return false;
		}
		return true;
	}

	private static bool IsValidLcid(string lcid, bool allowNullOrEmpty, Label outputLabel)
	{
		try
		{
			if (allowNullOrEmpty && string.IsNullOrEmpty(lcid))
			{
				return true;
			}
			int culture = int.Parse(lcid, CultureInfo.InvariantCulture);
			CultureInfo cultureInfo = new CultureInfo(culture);
			if (cultureInfo == CultureInfo.InvariantCulture)
			{
				throw new InvalidOperationException("");
			}
			return true;
		}
		catch (FormatException)
		{
			outputLabel.Text = TranslationResources.GetString("VariationWizardErrorInvalidLcid");
			return false;
		}
		catch (OverflowException)
		{
			outputLabel.Text = TranslationResources.GetString("VariationWizardErrorInvalidLcid");
			return false;
		}
		catch (CultureNotFoundException)
		{
			outputLabel.Text = TranslationResources.GetString("VariationWizardErrorInvalidLcid");
			return false;
		}
		catch (ArgumentOutOfRangeException)
		{
			outputLabel.Text = TranslationResources.GetString("VariationWizardErrorInvalidLcid");
			return false;
		}
		catch (InvalidOperationException)
		{
			outputLabel.Text = TranslationResources.GetString("VariationWizardErrorCannotUseInvariantCulture");
			return false;
		}
	}

	private bool DuplicateLabelCheck(VariationSettings variationSettings, NameValueCollection queryString)
	{
		SPListItem variationLabelItem = VariationLabel.GetVariationLabelItem(variationSettings, queryString[argLabel]);
		if (variationLabelItem != null && ((SPItem)variationLabelItem).ID != ListItemId)
		{
			labelErrors.Text = SPHttpUtility.NoEncode(Resources.GetString("VariantLabelAddDuplicateError"));
			return false;
		}
		return true;
	}

	protected void ButtonCancelClicked(object sender, EventArgs e)
	{
		SPUtility.Redirect(redirectPage, (SPRedirectFlags)5, ((Control)(object)this).Context);
	}

	protected void LinkButtonSkipClicked(object sender, CommandEventArgs eventArgs)
	{
		CommonUtilities.ConfirmNotNull((object)eventArgs, "eventArgs");
		StageId targetStage = (StageId)Enum.Parse(typeof(StageId), eventArgs.CommandArgument as string);
		SkipToStage(targetStage);
	}

	private void SkipToStage(StageId targetStage)
	{
		StageId stageId = StageId.LocaleAndLanguageStage;
		if (!string.IsNullOrEmpty(((Page)this).Request.QueryString[argStage]))
		{
			stageId = (StageId)Enum.Parse(typeof(StageId), ((Page)this).Request.QueryString[argStage]);
		}
		else if (!string.IsNullOrEmpty(((Page)this).Request.QueryString[argId]))
		{
			stageId = StageId.SummaryStage;
		}
		NameValueCollection nameValueCollection = CopyQueryString(((Page)this).Request.QueryString);
		SPListItem labelListItem = LabelListItem;
		string pageToRedirectTo = null;
		bool flag = ShouldTransition(stageId, targetStage > stageId, nameValueCollection, out pageToRedirectTo);
		bool skipNonQueryStringValues = labelListItem != null;
		if (flag)
		{
			if (targetStage > StageId.LabelNameStage)
			{
				InsertIntoNameValueCollection(nameValueCollection, GetValuesForLabelDescriptionDisplayNameStage(nameValueCollection, labelListItem, skipNonQueryStringValues));
			}
			if (targetStage > StageId.TranslationPreferencesStage)
			{
				InsertIntoNameValueCollection(nameValueCollection, GetValuesForTranslationOptionsStage(nameValueCollection, labelListItem, skipNonQueryStringValues));
			}
			if (targetStage >= StageId.AutomationStage)
			{
				InsertIntoNameValueCollection(nameValueCollection, GetValuesForPageUpdateBehaviorAndMTStage(nameValueCollection, labelListItem, skipNonQueryStringValues));
			}
			nameValueCollection[argStage] = Enum.GetName(typeof(StageId), targetStage);
			SPUtility.Redirect(pageToRedirectTo, (SPRedirectFlags)5, ((Control)(object)this).Context, CreateQueryString(nameValueCollection));
		}
	}

	private static void InsertIntoNameValueCollection(NameValueCollection to, NameValueCollection from)
	{
		string[] allKeys = from.AllKeys;
		foreach (string name in allKeys)
		{
			to[name] = from[name];
		}
	}

	protected void ButtonCopyNavigationClicked(object sender, EventArgs e)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		if (navigation == null)
		{
			navigation = new NavigationSection(this);
		}
		SPLongOperation.Begin((BeginOperation)delegate(SPLongOperation longOperation)
		{
			navigation.CopyNavigation();
			longOperation.End(redirectPage, (SPRedirectFlags)5, ((Control)(object)this).Context, string.Empty);
		});
	}

	private static void AddQueryArgumentToCollection(NameValueCollection queryString, string name, string value)
	{
		if (queryString[name] == null)
		{
			queryString.Add(name, HttpUtility.UrlEncode(value));
		}
		else
		{
			queryString[name] = HttpUtility.UrlEncode(value);
		}
	}

	private void SetupLeftNavigation()
	{
		leftNavigationLocaleStage.Text = TranslationResources.GetString("VariationWizardStep1PageTitle");
		leftNavigationNameStage.Text = TranslationResources.GetString("VariationWizardStep2PageTitle");
		leftNavigationTranslationStage.Text = TranslationResources.GetString("VariationWizardStep3PageTitle");
		leftNavigationAutomationStage.Text = TranslationResources.GetString("VariationWizardStep4PageTitle");
		leftNavigationSummaryStage.Text = TranslationResources.GetString("VariationWizardStep5PageTitle");
		if (string.IsNullOrEmpty(((Page)this).Request.QueryString[argMode]) && LabelListItem != null)
		{
			DisableLeftNavigationLink(leftNavigationLocaleStage);
			DisableLeftNavigationLink(leftNavigationNameStage);
			DisableLeftNavigationLink(leftNavigationTranslationStage);
			DisableLeftNavigationLink(leftNavigationAutomationStage);
			DisableLeftNavigationLink(leftNavigationSummaryStage);
		}
		else if (IsHierarchyCreated)
		{
			DisableLeftNavigationLink(leftNavigationLocaleStage);
		}
	}

	private static void DisableLeftNavigationLink(LinkButton link)
	{
		link.CssClass = "ms-soften";
		link.Style.Add("text-decoration", "none");
		link.Enabled = false;
	}

	private void SetupUIForWizardStage(StageId currentStage)
	{
		SetupLeftNavigation();
		switch (currentStage)
		{
		case StageId.LocaleAndLanguageStage:
			SetupLocaleAndLanguageStage();
			break;
		case StageId.LabelNameStage:
			SetupLabelDescriptionAndDisplayNameStage();
			break;
		case StageId.TranslationPreferencesStage:
			SetupTranslationOptionsStage();
			break;
		case StageId.AutomationStage:
			SetupPageUpdateBehaviorAndMTStage();
			break;
		case StageId.SummaryStage:
			SetupReviewStage();
			break;
		default:
			throw new InvalidOperationException();
		}
	}

	private string GetOwnersNames(string commaSeparatedLogins)
	{
		//IL_0076: Expected O, but got Unknown
		string empty = string.Empty;
		if (!string.IsNullOrEmpty(commaSeparatedLogins))
		{
			StringBuilder stringBuilder = new StringBuilder();
			string[] array = commaSeparatedLogins.Split(',');
			string[] array2 = array;
			foreach (string text in array2)
			{
				try
				{
					SPUser val = ((UnsecuredLayoutsPageBase)this).Site.RootWeb.AllUsers[text];
					if (val != null)
					{
						stringBuilder.Append(((SPPrincipal)val).Name);
						stringBuilder.Append(';');
					}
				}
				catch (SPException ex)
				{
					SPException ex2 = ex;
					ULS.SendTraceTag(1638784u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "owner login {0} was not found in {1}: {2}", text, ((UnsecuredLayoutsPageBase)this).Web.Url, ((Exception)(object)ex2).Message);
				}
			}
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Remove(checked(stringBuilder.Length - 1), 1);
			}
			return stringBuilder.ToString();
		}
		return TranslationResources.GetString("VariationWizardNoOwnerLinkText");
	}

	private void SetupReviewStage()
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		idReviewSection.Visible = true;
		buttonNextStep.Text = TranslationResources.GetString("VariationWizardCompletedButton");
		((Control)(object)buttonSectionSkip).Visible = false;
		leftNavigationSummaryStage.CssClass = "ms-accentText";
		SetTitle(TranslationResources.GetString("VariationWizardStep5PageTitle"));
		literalReviewStageLanguage.Text = TranslationResources.GetString("VariationWizardStep1PageTitle");
		literalReviewStageNaming.Text = TranslationResources.GetString("VariationWizardStep2PageTitle");
		literalReviewStageTranslation.Text = TranslationResources.GetString("VariationWizardStep3PageTitle");
		literalReviewStageAutomation.Text = TranslationResources.GetString("VariationWizardStep4PageTitle");
		string empty = string.Empty;
		bool flag = false;
		HierarchyCreation val = (HierarchyCreation)2;
		NameValueCollection valuesForLocaleAndLanguageStage = GetValuesForLocaleAndLanguageStage(((Page)this).Request.QueryString, LabelListItem);
		InsertIntoNameValueCollection(valuesForLocaleAndLanguageStage, GetValuesForLabelDescriptionDisplayNameStage(((Page)this).Request.QueryString, LabelListItem));
		InsertIntoNameValueCollection(valuesForLocaleAndLanguageStage, GetValuesForTranslationOptionsStage(((Page)this).Request.QueryString, LabelListItem));
		InsertIntoNameValueCollection(valuesForLocaleAndLanguageStage, GetValuesForPageUpdateBehaviorAndMTStage(((Page)this).Request.QueryString, LabelListItem));
		string stringLCID = valuesForLocaleAndLanguageStage[argHumanTranslationLanguage];
		string stringLCID2 = valuesForLocaleAndLanguageStage[argMachineTranslationLanguage];
		flag = string.CompareOrdinal(valuesForLocaleAndLanguageStage[argAutomaticUpdate], "1") == 0;
		empty = SPHttpUtility.UrlKeyValueDecode(valuesForLocaleAndLanguageStage[argOwner]);
		string stringLCID3 = valuesForLocaleAndLanguageStage[argLocale];
		string text = valuesForLocaleAndLanguageStage[argDisplayName];
		string text2 = valuesForLocaleAndLanguageStage[argLabel];
		string text3 = valuesForLocaleAndLanguageStage[argDescription];
		val = GetCreationModeFromQueryString(valuesForLocaleAndLanguageStage[argHierarchyCreationMode]);
		SetupReviewLinks();
		string cultureName;
		if (CurrentMode == WizardMode.Create)
		{
			permanentSettingsForLanguageStageSection.Visible = true;
			permanentSettingsForNameStageSection.Visible = true;
			literalPermSettingsLanguage.Text = TranslationResources.GetString("VariationWizardPageSubtitle");
			literalPermSettingsName.Text = TranslationResources.GetString("VariationWizardPageSubtitle");
			cultureName = new CultureInfo(int.Parse(valuesForLocaleAndLanguageStage[argLanguage], CultureInfo.InvariantCulture)).Name;
		}
		else
		{
			SPListItem labelListItem = LabelListItem;
			bool isHierarchyCreated = IsHierarchyCreated;
			if (VariationLabel.IsMarkedAsPendingDeletion(labelListItem))
			{
				labelErrors.Text = TranslationResources.GetString("VariationLabelIsPendingDeletion");
			}
			buttonPreviousStep.Visible = false;
			if (CurrentMode == WizardMode.View)
			{
				buttonNextStep.Visible = false;
			}
			else
			{
				if (IsSourceLabel)
				{
					reviewCreationModeHeader.Visible = false;
					if (isHierarchyCreated)
					{
						buttonNextStep.Visible = false;
					}
				}
				if (!isHierarchyCreated)
				{
					literalPermSettingsLanguage.Text = TranslationResources.GetString("VariationWizardPageSubtitle");
					literalPermSettingsName.Text = TranslationResources.GetString("VariationWizardPageSubtitle");
				}
			}
			cultureName = ((isHierarchyCreated || string.IsNullOrEmpty(((Page)this).Request.QueryString[argLanguage])) ? valuesForLocaleAndLanguageStage[argLanguage] : new CultureInfo(int.Parse(valuesForLocaleAndLanguageStage[argLanguage], CultureInfo.InvariantCulture)).Name);
		}
		NameValueCollection queryString = new NameValueCollection(((Page)this).Request.QueryString);
		SetupAspHyperlink(linkReviewLanguage, queryString, GetDisplayNameFromCultureName(cultureName), StageId.LocaleAndLanguageStage);
		SetupAspHyperlink(linkReviewLocale, queryString, GetDisplayNameFromLCID(stringLCID3), StageId.LocaleAndLanguageStage);
		SetupAspHyperlink(linkReviewDisplayName, queryString, SPHttpUtility.HtmlEncode(text), StageId.LabelNameStage);
		SetupAspHyperlink(linkReviewLabel, queryString, SPHttpUtility.HtmlEncode(text2), StageId.LabelNameStage);
		SetupAspHyperlink(linkReviewDescription, queryString, string.IsNullOrEmpty(text3) ? TranslationResources.GetString("VariationLabelWizardNoDescription") : SPHttpUtility.HtmlEncode(text3), StageId.LabelNameStage);
		SetupAspHyperlink(linkHierarchyCreationMode, queryString, GetCreationModeDisplayString(val), StageId.LabelNameStage);
		SetupAspHyperlink(linkHumanTranslation, queryString, GetDisplayNameFromLCID(stringLCID), StageId.TranslationPreferencesStage);
		SetupAspHyperlink(linkMachineTranslation, queryString, GetDisplayNameFromLCID(stringLCID2), StageId.TranslationPreferencesStage);
		SetupAspHyperlink(linkAutoUpdate, queryString, flag ? TranslationResources.GetString("VariationWizardExportAutomaticallyPull") : TranslationResources.GetString("VariationWizardExportManuallyPull"), StageId.AutomationStage);
		SetupAspHyperlink(linkOwners, queryString, SPHttpUtility.HtmlEncode(GetOwnersNames(empty)), StageId.AutomationStage);
		navigation = new NavigationSection(this);
		navigation.InitializeNavigationSection();
	}

	private void SetupReviewLinks()
	{
		if (IsSourceLabel || CurrentMode == WizardMode.View)
		{
			linkReviewLanguage.Enabled = false;
			linkReviewLocale.Enabled = false;
			linkReviewDisplayName.Enabled = false;
			linkReviewLabel.Enabled = false;
			linkReviewDescription.Enabled = false;
			linkHierarchyCreationMode.Enabled = false;
			linkHumanTranslation.Enabled = false;
			linkMachineTranslation.Enabled = false;
			linkAutoUpdate.Enabled = false;
			linkOwners.Enabled = false;
			return;
		}
		if (IsHierarchyCreated)
		{
			linkReviewLanguage.Enabled = false;
			linkReviewLocale.Enabled = false;
			linkReviewDisplayName.Enabled = false;
			linkReviewLabel.Enabled = false;
			linkHierarchyCreationMode.Enabled = false;
			linkReviewDescription.Enabled = true;
			linkHumanTranslation.Enabled = true;
			linkMachineTranslation.Enabled = true;
			linkAutoUpdate.Enabled = true;
			linkOwners.Enabled = true;
		}
		else
		{
			linkReviewLanguage.Enabled = true;
			linkReviewLocale.Enabled = true;
			linkReviewDisplayName.Enabled = true;
			linkReviewLabel.Enabled = true;
			linkReviewDescription.Enabled = true;
			linkHierarchyCreationMode.Enabled = true;
			linkHumanTranslation.Enabled = true;
			linkMachineTranslation.Enabled = true;
			linkAutoUpdate.Enabled = true;
			linkOwners.Enabled = true;
		}
		if (!IsTranslationFeatureEnabled())
		{
			linkHumanTranslation.Enabled = false;
			linkMachineTranslation.Enabled = false;
		}
	}

	private static HierarchyCreation GetCreationModeFromQueryString(string queryString)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (!Enum.TryParse<HierarchyCreation>(queryString, out HierarchyCreation result))
		{
			return (HierarchyCreation)2;
		}
		return result;
	}

	private string GetCreationModeDisplayString(HierarchyCreation mode)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected I4, but got Unknown
		string result = string.Empty;
		switch ((int)mode)
		{
		case 2:
			result = creationModeSitesAndPagesButton.LabelText;
			break;
		case 1:
			result = creationModeSitesOnlyButton.LabelText;
			break;
		case 0:
			result = creationModeRootSiteOnlyButton.LabelText;
			break;
		}
		return result;
	}

	private void SetupAspHyperlink(HyperLink link, NameValueCollection queryString, string linkText, StageId stage)
	{
		if (link.Enabled)
		{
			queryString.Set(argStage, Enum.GetName(typeof(StageId), stage));
			link.NavigateUrl = variationsWizardUrl + "?" + CreateQueryString(queryString);
		}
		else
		{
			link.Style.Add("text-decoration", "none");
		}
		link.Text = linkText;
	}

	private static string GetDisplayName(CultureInfo info)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected O, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		string text = string.Empty;
		if (!info.IsNeutralCulture)
		{
			SPRegionalSettings regionalSettings = SPContext.Current.Web.RegionalSettings;
			foreach (SPLocale item in (SPBaseCollection)regionalSettings.Locales)
			{
				SPLocale val = item;
				if (val.LCID == info.LCID)
				{
					text = val.DisplayName;
					break;
				}
			}
		}
		else
		{
			SPLanguageCollection globalLanguages = SPLanguageSettings.GetGlobalLanguages(SPContext.Current.Site.CompatibilityLevel);
			foreach (SPLanguage item2 in (SPBaseCollection)globalLanguages)
			{
				SPLanguage val2 = item2;
				CultureInfo cultureInfo = CultureInfo.GetCultureInfo(val2.LCID);
				if (cultureInfo != CultureInfo.InvariantCulture && cultureInfo.Parent.LCID == info.LCID)
				{
					text = val2.DisplayName;
				}
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			text = info.DisplayName;
		}
		return text;
	}

	private static string GetDisplayNameFromCultureName(string cultureName)
	{
		if (string.IsNullOrEmpty(cultureName))
		{
			return TranslationResources.GetString("VariationWizardDisabledLabelText");
		}
		try
		{
			CultureInfo info = new CultureInfo(cultureName);
			return GetDisplayName(info);
		}
		catch (CultureNotFoundException)
		{
			ULS.SendTraceTag(1638785u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "VariationLabelWizard.GetDisplayNameFromLCID: Specified string must be a valid Lcid: {0}", cultureName);
			return TranslationResources.GetString("VariationWizardInvalidLocale");
		}
	}

	private static string GetDisplayNameFromLCID(string stringLCID)
	{
		if (string.IsNullOrEmpty(stringLCID))
		{
			return TranslationResources.GetString("VariationWizardDisabledLabelText");
		}
		try
		{
			int culture = int.Parse(stringLCID, CultureInfo.InvariantCulture);
			CultureInfo info = new CultureInfo(culture);
			return GetDisplayName(info);
		}
		catch (FormatException)
		{
			ULS.SendTraceTag(1638786u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "VariationLabelWizard.GetDisplayNameFromLCID: Invalid LCID format: {0}", stringLCID);
			return TranslationResources.GetString("VariationWizardInvalidLocale");
		}
		catch (CultureNotFoundException)
		{
			ULS.SendTraceTag(1638787u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "VariationLabelWizard.GetDisplayNameFromLCID: Specified string must be a valid Lcid: {0}", stringLCID);
			return TranslationResources.GetString("VariationWizardInvalidLocale");
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(1638788u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "VariationLabelWizard.GetDisplayNameFromLCID: Specified string Lcid cannot be negative: {0}", stringLCID);
			return TranslationResources.GetString("VariationWizardInvalidLocale");
		}
	}

	private void SetupPageUpdateBehaviorAndMTStage()
	{
		((Control)(object)idPageUpdateBehaviorSection).Visible = true;
		((Control)(object)idOwnerSection).Visible = true;
		((WebControl)(object)ownerValidator).Enabled = true;
		leftNavigationAutomationStage.CssClass = "ms-accentText";
		string text = SPUtility.ConcatUrls(((UnsecuredLayoutsPageBase)this).Site.Url, SPUtility.ConcatUrls(SPUtility.GetLayoutsFolder(((UnsecuredLayoutsPageBase)this).Site), "VariationSettings.aspx"));
		updateSectionDescription.Text = string.Format(CultureInfo.CurrentUICulture, HttpContext.GetGlobalResourceObject("sms", "variationlabelwizard_pageupdate_subtitle", CultureInfo.CurrentCulture).ToString(), new object[1] { text });
		NameValueCollection valuesForPageUpdateBehaviorAndMTStage = GetValuesForPageUpdateBehaviorAndMTStage(((Page)this).Request.QueryString, LabelListItem);
		SetTitle(TranslationResources.GetString("VariationWizardStep4PageTitle"));
		if (!string.IsNullOrEmpty(valuesForPageUpdateBehaviorAndMTStage[argAutomaticUpdate]) && string.CompareOrdinal(valuesForPageUpdateBehaviorAndMTStage[argAutomaticUpdate], "1") == 0)
		{
			((CheckBox)(object)automaticUpdateTrue).Checked = true;
		}
		if (!string.IsNullOrEmpty(valuesForPageUpdateBehaviorAndMTStage[argOwner]))
		{
			ownerPicker.CommaSeparatedAccounts = SPHttpUtility.UrlKeyValueDecode(valuesForPageUpdateBehaviorAndMTStage[argOwner]);
		}
	}

	private NameValueCollection GetValuesForPageUpdateBehaviorAndMTStage(NameValueCollection currentCollection, SPListItem variationLabelItem = null, bool skipNonQueryStringValues = false)
	{
		NameValueCollection nameValueCollection = new NameValueCollection(2);
		if (!string.IsNullOrEmpty(currentCollection[argAutomaticUpdate]))
		{
			nameValueCollection[argAutomaticUpdate] = currentCollection[argAutomaticUpdate];
		}
		else if (!skipNonQueryStringValues)
		{
			if (variationLabelItem != null && ((SPItem)variationLabelItem)["NotificationMode"] != null)
			{
				if (CommonUtilities.GetBoolProperty(((SPItem)variationLabelItem)["NotificationMode"], false))
				{
					nameValueCollection[argAutomaticUpdate] = "0";
				}
				else
				{
					nameValueCollection[argAutomaticUpdate] = "1";
				}
			}
			else if (variationLabelItem == null)
			{
				nameValueCollection[argAutomaticUpdate] = "1";
			}
		}
		if (!string.IsNullOrEmpty(currentCollection[argOwner]))
		{
			nameValueCollection[argOwner] = currentCollection[argOwner];
		}
		else if (!skipNonQueryStringValues)
		{
			if (variationLabelItem != null && string.IsNullOrEmpty(ownerPicker.CommaSeparatedAccounts) && variationLabelItem.Properties.ContainsKey("LabelOwner"))
			{
				string value = variationLabelItem.Properties["LabelOwner"] as string;
				if (!string.IsNullOrEmpty(value))
				{
					nameValueCollection[argOwner] = value;
				}
			}
			else if (variationLabelItem == null)
			{
				nameValueCollection[argOwner] = string.Empty;
			}
		}
		return nameValueCollection;
	}

	private void SetupTranslationOptionsStage()
	{
		bool flag = IsTranslationFeatureEnabled();
		NameValueCollection valuesForTranslationOptionsStage = GetValuesForTranslationOptionsStage(((Page)this).Request.QueryString, LabelListItem);
		SetTitle(TranslationResources.GetString("VariationWizardStep3PageTitle"));
		leftNavigationTranslationStage.CssClass = "ms-accentText";
		if (flag)
		{
			((Control)(object)idMachineTranslationSection).Visible = true;
			((Control)(object)idHumanTranslationSection).Visible = true;
		}
		populateLocales(humanLanguageDropDownList, excludeSourceLocale: true);
		populateLanguages(machineLanguageDropDownList, MTLanguages, excludeSourceLanguage: true);
		string text = valuesForTranslationOptionsStage[argHumanTranslationLanguage];
		string text2 = valuesForTranslationOptionsStage[argMachineTranslationLanguage];
		if (!string.IsNullOrEmpty(text))
		{
			humanTranslationTrue.Checked = true;
			humanLanguageDropDownList.SelectedValue = text;
		}
		else
		{
			humanTranslationFalse.Checked = true;
		}
		if (!string.IsNullOrEmpty(text2) && MTLanguages != null)
		{
			if (!IsSourceLocaleSupportedByMachineTranslation)
			{
				DisableMachineTranslationUI(TranslationResources.GetString("VariationsLabelWizardSouceLabelLanguageNotSupportedByMT"));
				return;
			}
			machineTranslationTrue.Checked = true;
			machineLanguageDropDownList.SelectedValue = text2;
		}
		else
		{
			machineTranslationTrue.Checked = false;
			machineTranslationFalse.Checked = true;
			machineLanguageDropDownList.Enabled = false;
		}
	}

	private NameValueCollection GetValuesForTranslationOptionsStage(NameValueCollection currentCollection, SPListItem variationLabelItem = null, bool skipNonQueryStringValues = false)
	{
		NameValueCollection nameValueCollection = new NameValueCollection(2);
		CultureInfo targetLabelLocaleInfo = GetTargetLabelLocaleInfo(currentCollection, variationLabelItem);
		if (!IsTranslationFeatureEnabled())
		{
			nameValueCollection[argHumanTranslationLanguage] = string.Empty;
			nameValueCollection[argMachineTranslationLanguage] = string.Empty;
		}
		else
		{
			if (currentCollection[argHumanTranslationLanguage] != null)
			{
				nameValueCollection[argHumanTranslationLanguage] = currentCollection[argHumanTranslationLanguage];
			}
			else if (!skipNonQueryStringValues)
			{
				if (variationLabelItem != null)
				{
					nameValueCollection[argHumanTranslationLanguage] = CommonUtilities.GetTextFieldValue(variationLabelItem, TranslationFieldIds.HumanTranslationLanguageFieldId);
				}
				else if (targetLabelLocaleInfo != null)
				{
					nameValueCollection[argHumanTranslationLanguage] = targetLabelLocaleInfo.LCID.ToString(CultureInfo.InvariantCulture);
				}
			}
			if (currentCollection[argMachineTranslationLanguage] != null)
			{
				nameValueCollection[argMachineTranslationLanguage] = currentCollection[argMachineTranslationLanguage];
			}
			else if (!skipNonQueryStringValues)
			{
				if (variationLabelItem != null)
				{
					nameValueCollection[argMachineTranslationLanguage] = CommonUtilities.GetTextFieldValue(variationLabelItem, TranslationFieldIds.MachineTranslationLanguageFieldId);
				}
				else if (targetLabelLocaleInfo != null)
				{
					IEnumerator<CultureInfo> mTLanguages = MTLanguages;
					if (mTLanguages != null && IsSourceLocaleSupportedByMachineTranslation)
					{
						bool flag = false;
						foreach (CultureInfo item in VariationLabelPage.EnumerateLanguages(mTLanguages))
						{
							foreach (CultureInfo ancestor in VariationLabelPage.GetAncestors(targetLabelLocaleInfo))
							{
								if (item.LCID == ancestor.LCID)
								{
									nameValueCollection[argMachineTranslationLanguage] = ancestor.LCID.ToString(CultureInfo.InvariantCulture);
									flag = true;
									break;
								}
							}
							if (flag)
							{
								break;
							}
						}
					}
					else
					{
						nameValueCollection[argMachineTranslationLanguage] = string.Empty;
					}
				}
				else
				{
					nameValueCollection[argMachineTranslationLanguage] = string.Empty;
				}
			}
		}
		return nameValueCollection;
	}

	private void SetupLabelDescriptionAndDisplayNameStage()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Expected I4, but got Unknown
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		((Control)(object)idLabelAndDescriptionSection).Visible = true;
		((Control)(object)idDisplayNameSection).Visible = true;
		((Control)(object)idHierarchyCreationSection).Visible = true;
		leftNavigationNameStage.CssClass = "ms-accentText";
		NameValueCollection valuesForLabelDescriptionDisplayNameStage = GetValuesForLabelDescriptionDisplayNameStage(((Page)this).Request.QueryString, LabelListItem);
		HierarchyCreation val = (HierarchyCreation)2;
		SetTitle(TranslationResources.GetString("VariationWizardStep2PageTitle"));
		pageUrlLabelPrefix.Text = TranslationResources.GetFormattedString("VariationLabelWizardUrlPreviewPrefix", ((UnsecuredLayoutsPageBase)this).Web.Url + "/");
		if (!string.IsNullOrEmpty(valuesForLabelDescriptionDisplayNameStage[argLabel]))
		{
			((TextBox)(object)textBoxLabelName).Text = SPHttpUtility.HtmlEncode(valuesForLabelDescriptionDisplayNameStage[argLabel]);
			pageUrlLabelSuffix.Text = SPHttpUtility.HtmlEncode(valuesForLabelDescriptionDisplayNameStage[argLabel]);
		}
		if (!string.IsNullOrEmpty(valuesForLabelDescriptionDisplayNameStage[argDisplayName]))
		{
			((TextBox)(object)textBoxDisplayName).Text = SPHttpUtility.HtmlEncode(valuesForLabelDescriptionDisplayNameStage[argDisplayName]);
		}
		if (!string.IsNullOrEmpty(valuesForLabelDescriptionDisplayNameStage[argDescription]))
		{
			((TextBox)(object)textBoxDescription).Text = SPHttpUtility.HtmlEncode(valuesForLabelDescriptionDisplayNameStage[argDescription]);
		}
		if (!string.IsNullOrEmpty(valuesForLabelDescriptionDisplayNameStage[argHierarchyCreationMode]))
		{
			val = GetCreationModeFromQueryString(valuesForLabelDescriptionDisplayNameStage[argHierarchyCreationMode]);
		}
		HierarchyCreation val2 = val;
		switch ((int)val2)
		{
		case 0:
			((CheckBox)(object)creationModeRootSiteOnlyButton).Checked = true;
			break;
		case 1:
			((CheckBox)(object)creationModeSitesOnlyButton).Checked = true;
			break;
		default:
			val = (HierarchyCreation)2;
			((CheckBox)(object)creationModeSitesAndPagesButton).Checked = true;
			break;
		}
		if (IsHierarchyCreated)
		{
			((WebControl)(object)textBoxDisplayName).Enabled = false;
			((WebControl)(object)textBoxLabelName).Enabled = false;
			((WebControl)(object)creationModeRootSiteOnlyButton).Enabled = false;
			((WebControl)(object)creationModeSitesOnlyButton).Enabled = false;
			((WebControl)(object)creationModeSitesAndPagesButton).Enabled = false;
			buttonPreviousStep.Visible = false;
		}
	}

	private CultureInfo GetTargetLabelLocaleInfo(NameValueCollection currentCollection, SPListItem variationLabelItem)
	{
		CultureInfo cultureInfo = null;
		if (!string.IsNullOrEmpty(currentCollection[argLocale]))
		{
			return new CultureInfo(int.Parse(currentCollection[argLocale], CultureInfo.InvariantCulture));
		}
		if (variationLabelItem != null)
		{
			return new CultureInfo(int.Parse(((SPItem)variationLabelItem)["Locale"] as string, CultureInfo.InvariantCulture));
		}
		ULS.SendTraceTag(1672007u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "VariationLabelWizard: GetTargetLabelLocaleInfo: Invalid Query String, missing locale parameter.");
		throw new InvalidOperationException();
	}

	private NameValueCollection GetValuesForLabelDescriptionDisplayNameStage(NameValueCollection currentCollection, SPListItem variationLabelItem = null, bool skipNonQueryStringValues = false)
	{
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		NameValueCollection nameValueCollection = new NameValueCollection(4);
		CultureInfo targetLabelLocaleInfo = GetTargetLabelLocaleInfo(currentCollection, variationLabelItem);
		if (!string.IsNullOrEmpty(currentCollection[argLabel]))
		{
			nameValueCollection[argLabel] = currentCollection[argLabel];
		}
		else if (!skipNonQueryStringValues)
		{
			if (variationLabelItem != null)
			{
				nameValueCollection[argLabel] = CommonUtilities.GetTextFieldValue(variationLabelItem, SPBuiltInFieldId.Title);
			}
			else
			{
				nameValueCollection[argLabel] = targetLabelLocaleInfo.Name.ToLower(CultureInfo.CurrentUICulture);
			}
		}
		if (!string.IsNullOrEmpty(currentCollection[argDisplayName]))
		{
			nameValueCollection[argDisplayName] = currentCollection[argDisplayName];
		}
		else if (!skipNonQueryStringValues)
		{
			if (variationLabelItem != null)
			{
				nameValueCollection[argDisplayName] = CommonUtilities.GetStringProperty((SPItem)(object)variationLabelItem, "Flag Control Display Name");
			}
			else
			{
				nameValueCollection[argDisplayName] = GetDisplayName(targetLabelLocaleInfo);
			}
		}
		if (!string.IsNullOrEmpty(currentCollection[argDescription]))
		{
			nameValueCollection[argDescription] = currentCollection[argDescription];
		}
		else if (!skipNonQueryStringValues)
		{
			if (variationLabelItem != null)
			{
				nameValueCollection[argDescription] = CommonUtilities.GetStringProperty((SPItem)(object)variationLabelItem, "Description");
			}
			else
			{
				nameValueCollection[argDescription] = string.Empty;
			}
		}
		if (!string.IsNullOrEmpty(currentCollection[argHierarchyCreationMode]))
		{
			nameValueCollection[argHierarchyCreationMode] = currentCollection[argHierarchyCreationMode];
		}
		else if (!skipNonQueryStringValues)
		{
			if (variationLabelItem != null)
			{
				HierarchyCreation hierarchyCreationFromString = VariationLabel.GetHierarchyCreationFromString(((SPItem)variationLabelItem)["Hierarchy Creation Mode"] as string);
				nameValueCollection[argHierarchyCreationMode] = Enum.GetName(typeof(HierarchyCreation), hierarchyCreationFromString);
			}
			else
			{
				nameValueCollection[argHierarchyCreationMode] = Enum.GetName(typeof(HierarchyCreation), (object)(HierarchyCreation)2);
			}
		}
		return nameValueCollection;
	}

	private void SetupLocaleAndLanguageStage()
	{
		((Control)(object)idLanguageSection).Visible = true;
		((Control)(object)idLocaleSection).Visible = true;
		buttonPreviousStep.Visible = false;
		populateLanguages(languageDropDownList, VariationLabelPage.Languages(((UnsecuredLayoutsPageBase)this).Web.RegionalSettings.InstalledLanguages));
		populateLocales(localeDropDownList);
		SetTitle(TranslationResources.GetString("VariationWizardStep1PageTitle"));
		leftNavigationLocaleStage.CssClass = "ms-accentText";
		NameValueCollection valuesForLocaleAndLanguageStage = GetValuesForLocaleAndLanguageStage(((Page)this).Request.QueryString, LabelListItem);
		if (!string.IsNullOrEmpty(valuesForLocaleAndLanguageStage[argLanguage]))
		{
			languageDropDownList.SelectedValue = valuesForLocaleAndLanguageStage[argLanguage];
		}
		if (!string.IsNullOrEmpty(valuesForLocaleAndLanguageStage[argLocale]))
		{
			localeDropDownList.SelectedValue = valuesForLocaleAndLanguageStage[argLocale];
		}
		if (IsHierarchyCreated)
		{
			localeDropDownList.Enabled = false;
			languageDropDownList.Enabled = false;
		}
	}

	private void SetTitle(string title)
	{
		CommonUtilities.ConfirmNotNullOrEmptyString(title, "title");
		pageTitle.Text = title;
		browserWindowTitle.Text = title;
	}

	private NameValueCollection GetValuesForLocaleAndLanguageStage(NameValueCollection currentCollection, SPListItem variationLabelItem = null, bool skipNonQueryStringValues = false)
	{
		NameValueCollection nameValueCollection = new NameValueCollection(2);
		if (!string.IsNullOrEmpty(currentCollection[argLocale]))
		{
			nameValueCollection[argLocale] = currentCollection[argLocale];
		}
		else if (!skipNonQueryStringValues && variationLabelItem != null)
		{
			nameValueCollection[argLocale] = CommonUtilities.GetStringProperty((SPItem)(object)variationLabelItem, "Locale");
		}
		if (!string.IsNullOrEmpty(currentCollection[argLocale]))
		{
			nameValueCollection[argLanguage] = currentCollection[argLanguage];
		}
		else if (!skipNonQueryStringValues && variationLabelItem != null)
		{
			nameValueCollection[argLanguage] = CommonUtilities.GetStringProperty((SPItem)(object)variationLabelItem, "Language");
		}
		return nameValueCollection;
	}

	private void DisableMachineTranslationUI(string message = null)
	{
		if (string.IsNullOrEmpty(message))
		{
			labelErrors.Text = TranslationResources.GetString("VariationWizardTranslationServiceUnavailable");
		}
		else
		{
			labelErrors.Text = message;
		}
		machineTranslationTrue.Enabled = false;
		machineTranslationFalse.Enabled = false;
		machineTranslationFalse.Checked = true;
		machineLanguageDropDownList.Enabled = false;
	}

	protected static bool IsTranslationFeatureEnabled()
	{
		return TranslatableSite.IsTranslatableSite(SPContext.Current.Site);
	}

	private void populateLanguages(DropDownList listToPopulate, IEnumerator<CultureInfo> availableCultures, bool excludeSourceLanguage = false)
	{
		if (availableCultures == null)
		{
			listToPopulate.Enabled = false;
			return;
		}
		List<KeyValuePair<int, string>> list = new List<KeyValuePair<int, string>>();
		try
		{
			SPLanguageCollection globalLanguages = SPLanguageSettings.GetGlobalLanguages(SPContext.Current.Site.CompatibilityLevel);
			list = VariationLabelPage.GetListOfInstalledSiteLanguages(availableCultures, globalLanguages);
		}
		catch (InvalidOperationException)
		{
			DisableMachineTranslationUI();
		}
		catch (SPException)
		{
			DisableMachineTranslationUI();
		}
		checked
		{
			if (list.Count == 1)
			{
				listToPopulate.Items.Add(new ListItem(list[0].Value, list[0].Key.ToString(CultureInfo.InvariantCulture)));
			}
			else
			{
				if (list.Count <= 1)
				{
					return;
				}
				languageDropDownList.Items.Add(new ListItem(Resources.GetString("VariantLabelPleaseSelect"), string.Empty));
				CultureInfo culture = new CultureInfo(Convert.ToInt32(CommonUtilities.GetCurrentUserOrWebCollationLCID(SPContext.Current.Web)));
				SortedList sortedList = new SortedList(new Comparer(culture));
				int sourceLabelLanguageLCID = SourceLabelLanguageLCID;
				for (int i = 0; i < list.Count; i++)
				{
					int key = list[i].Key;
					if (!excludeSourceLanguage || key != sourceLabelLanguageLCID)
					{
						ListItem value = new ListItem(list[i].Value, key.ToString(CultureInfo.InvariantCulture));
						sortedList.Add(list[i].Value, value);
					}
				}
				for (int j = 0; j < sortedList.Count; j++)
				{
					listToPopulate.Items.Add((ListItem)sortedList.GetByIndex(j));
				}
			}
		}
	}

	private void populateLocales(DropDownList listToPopulate, bool excludeSourceLocale = false)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		listToPopulate.Items.Add(new ListItem(Resources.GetString("VariantLabelPleaseSelect"), string.Empty));
		CultureInfo culture = new CultureInfo(Convert.ToInt32(CommonUtilities.GetCurrentUserOrWebCollationLCID(SPContext.Current.Web)));
		SortedList sortedList = new SortedList(new Comparer(culture));
		int sourceLabelLocaleLCID = SourceLabelLocaleLCID;
		foreach (SPLocale item in (SPBaseCollection)Locales)
		{
			SPLocale val = item;
			int lCID = val.LCID;
			if (!excludeSourceLocale || lCID != sourceLabelLocaleLCID)
			{
				ListItem value = new ListItem(val.DisplayName, lCID.ToString(CultureInfo.InvariantCulture));
				sortedList.Add(val.DisplayName, value);
			}
		}
		for (int i = 0; i < sortedList.Count; i = checked(i + 1))
		{
			listToPopulate.Items.Add((ListItem)sortedList.GetByIndex(i));
		}
	}
}
