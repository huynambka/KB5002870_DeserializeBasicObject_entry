using System;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class SeoProperties : BaseListItemPublishingPage
{
	protected TextBox browserTitleTextBox;

	protected TextBox keywordsTextBox;

	protected RadioButton robotsNoIndexFalse;

	protected RadioButton robotsNoIndexTrue;

	protected HyperLink termPageLink;

	protected InputFormSection itemUrlInputSection;

	protected InputFormSection itemTitleInputSection;

	protected InputFormSection itemTermInputSection;

	protected DelegateValidationControl changeFrequencyValidator;

	protected DelegateValidationControl generalValidator;

	public static readonly SPBasePermissions RequiredRightsMask = (SPBasePermissions)4;

	public SPDocumentLibrary PagesLibrary => (SPDocumentLibrary)base.CurrentPublishingWeb.PagesList;

	internal override string AlternateUrl => SPUrlUtility.CombineUrl(((UnsecuredLayoutsPageBase)this).Web.Url, GetCurrentPublishingPage().Url);

	protected SPListItem ListItem => GetCurrentPublishingPage().ListItem;

	protected override SPBasePermissions RightsRequired => RequiredRightsMask;

	private static bool HasTerm()
	{
		TaxonomyNavigationContext current = TaxonomyNavigationContext.Current;
		if (current != null)
		{
			return current.FriendlyUrlTerm != null;
		}
		return false;
	}

	protected override bool NameChanged(string originalName, out string newName)
	{
		newName = base.PageName;
		return true;
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		CancelUrl = null;
		if (HasTerm())
		{
			((Control)(object)itemTitleInputSection).Visible = false;
			((Control)(object)itemUrlInputSection).Visible = false;
		}
		if (PageHasSingleFriendlyUrl())
		{
			termPageLink.NavigateUrl = FriendlyUrlUtilities.GetAdminPageUrlForCurrentTerm(SiteAdminPages.EditTermProperties, includeSourceUrls: true, preserveExistingUrls: false).ToString(HttpUrlEncoding.Uri);
			termPageLink.Text = HttpContext.GetGlobalResourceObject("cms", "seoproperties_term_value", CultureInfo.CurrentUICulture).ToString();
		}
		else
		{
			((Control)(object)itemTermInputSection).Visible = false;
		}
	}

	protected bool PageHasSingleFriendlyUrl()
	{
		if (TaxonomyNavigationContext.Current != null && TaxonomyNavigationContext.Current.NavigationTerm != null)
		{
			string resolvedTargetUrlWithoutQuery = TaxonomyNavigationContext.Current.NavigationTerm.GetResolvedTargetUrlWithoutQuery();
			SPListItem listItem = ((UnsecuredLayoutsPageBase)this).Web.GetListItem(resolvedTargetUrlWithoutQuery);
			if (listItem != null)
			{
				return !TaxonomyNavigation.DoesTargetUrlHaveMultipleFriendlyUrls(listItem, includeInheritedSettings: true);
			}
		}
		return false;
	}

	internal override void LoadValues()
	{
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Expected O, but got Unknown
		if (HasTerm())
		{
			browserTitleTextBox.Text = SearchEngineOptimization.GetTaxonomySeoProperty("_Sys_Seo_PropBrowserTitle");
			if (string.IsNullOrEmpty(browserTitleTextBox.Text))
			{
				browserTitleTextBox.Text = TaxonomyNavigationContext.Current.FriendlyUrlTerm.TaxonomyName;
			}
			descriptionTextBox.Text = SearchEngineOptimization.GetTaxonomySeoProperty("_Sys_Seo_PropDescription");
			keywordsTextBox.Text = SearchEngineOptimization.GetTaxonomySeoProperty("_Sys_Seo_PropKeywords");
			bool result = false;
			if (!bool.TryParse(SearchEngineOptimization.GetTaxonomySeoProperty("_Sys_Seo_PropSitemapNoIndex"), out result))
			{
				result = false;
			}
			robotsNoIndexTrue.Checked = result;
			robotsNoIndexFalse.Checked = !result;
			return;
		}
		SPListItem listItem = ListItem;
		if (listItem == null)
		{
			throw new InvalidPublishingWebException(Resources.GetString("ErrorInvalidPageIdentifier"));
		}
		if (!((SPItem)listItem).Fields.Contains(FieldId.BrowserTitle) || !((SPItem)listItem).Fields.Contains(FieldId.MetaDescription) || !((SPItem)listItem).Fields.Contains(FieldId.SeoKeywords) || !((SPItem)listItem).Fields.Contains(FieldId.RobotsNoIndex))
		{
			throw new InvalidPublishingWebException(Resources.GetString("SeoInvalidListItemException"));
		}
		string name = listItem.Name;
		string fileNameWithoutExtension = string.Empty;
		CommonUtilities.GetFileNameWithOutExtension(name, ".aspx", out fileNameWithoutExtension);
		urlNameTextBox.Text = fileNameWithoutExtension;
		titleTextBox.Text = GetListItemString(listItem, FieldId.Title);
		browserTitleTextBox.Text = GetListItemString(listItem, FieldId.BrowserTitle);
		descriptionTextBox.Text = GetListItemString(listItem, FieldId.MetaDescription);
		keywordsTextBox.Text = GetListItemString(listItem, FieldId.SeoKeywords);
		SPFieldBoolean val = (SPFieldBoolean)((SPItem)listItem).Fields[FieldId.RobotsNoIndex];
		robotsNoIndexTrue.Checked = (bool)((SPField)val).GetFieldValue(GetListItemString(listItem, FieldId.RobotsNoIndex));
		robotsNoIndexFalse.Checked = !robotsNoIndexTrue.Checked;
	}

	protected override string GetNameFromPage(PublishingPage page)
	{
		if (HasTerm())
		{
			return string.Empty;
		}
		return base.GetNameFromPage(page);
	}

	protected override PublishingPage GetCurrentPublishingPage()
	{
		if (HasTerm())
		{
			return null;
		}
		PublishingPage publishingPage = base.GetCurrentPublishingPage();
		if (publishingPage == null && TaxonomyNavigationContext.Current != null && TaxonomyNavigationContext.Current.NavigationTerm != null)
		{
			string resolvedTargetUrlWithoutQuery = TaxonomyNavigationContext.Current.NavigationTerm.GetResolvedTargetUrlWithoutQuery();
			SPListItem listItem = ((UnsecuredLayoutsPageBase)this).Web.GetListItem(resolvedTargetUrlWithoutQuery);
			if (listItem != null)
			{
				publishingPage = new PublishingPage(listItem);
			}
		}
		return publishingPage;
	}

	private static string GetListItemString(SPListItem listItem, Guid fieldName)
	{
		if (listItem[fieldName] == null)
		{
			return string.Empty;
		}
		if (listItem[fieldName] is double)
		{
			return (listItem[fieldName] as double?).ToString();
		}
		if (listItem[fieldName] is bool)
		{
			return (listItem[fieldName] as bool?).ToString();
		}
		return listItem[fieldName] as string;
	}

	protected sealed override bool SavePage(PublishingPage page, bool nameChanged, string newName)
	{
		ULS.SendTraceTag(405850u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "SeoProperties.SavePage");
		if (!SPUtility.ValidateFormDigest() || !((Control)(object)this).Page.IsPostBack)
		{
			ULS.SendTraceTag(405851u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "SeoProperties.HandleOkayButton; Failed validate form: {0}", ((Control)(object)this).Page.IsPostBack.ToString());
			throw new SecurityException(Resources.GetString("ErrorSecurityValidationFailed"));
		}
		try
		{
			if (HasTerm())
			{
				try
				{
					NavigationTerm friendlyUrlTerm = TaxonomyNavigationContext.Current.FriendlyUrlTerm;
					TaxonomySession taxonomySession = TaxonomyNavigation.CreateTaxonomySessionForEdit(((UnsecuredLayoutsPageBase)this).Web);
					using (TaxonomyNavigation.BeginElevationIfAuthorized(taxonomySession))
					{
						Term taxonomyTerm = friendlyUrlTerm.GetTaxonomyTerm(taxonomySession);
						SearchEngineOptimization.SetTaxonomySeoProperty(taxonomyTerm, "_Sys_Seo_PropBrowserTitle", browserTitleTextBox.Text.Trim());
						SearchEngineOptimization.SetTaxonomySeoProperty(taxonomyTerm, "_Sys_Seo_PropDescription", descriptionTextBox.Text.Trim());
						SearchEngineOptimization.SetTaxonomySeoProperty(taxonomyTerm, "_Sys_Seo_PropKeywords", keywordsTextBox.Text.Trim());
						SearchEngineOptimization.SetTaxonomySeoProperty(taxonomyTerm, "_Sys_Seo_PropSitemapNoIndex", Convert.ToString(robotsNoIndexTrue.Checked, CultureInfo.InvariantCulture));
						taxonomyTerm.TermStore.CommitAll();
					}
				}
				catch (UnauthorizedAccessException ex)
				{
					generalValidator.ErrorMessage = ex.Message;
					generalValidator.IsValid = false;
					return false;
				}
			}
			else
			{
				if (nameChanged)
				{
					page = PublishingPage.RenamePage(page, newName);
				}
				SPListItem listItem = page.ListItem;
				CommonUtilities.SetTextFieldValue(listItem, FieldId.Title, titleTextBox.Text.Trim());
				CommonUtilities.SetTextFieldValue(listItem, FieldId.BrowserTitle, browserTitleTextBox.Text.Trim());
				CommonUtilities.SetTextFieldValue(listItem, FieldId.MetaDescription, descriptionTextBox.Text.Trim());
				CommonUtilities.SetTextFieldValue(listItem, FieldId.SeoKeywords, keywordsTextBox.Text.Trim());
				CommonUtilities.SetTextFieldValue(listItem, FieldId.RobotsNoIndex, Convert.ToString(robotsNoIndexTrue.Checked, CultureInfo.InvariantCulture));
				((SPItem)listItem).Update();
				page.Update();
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(405853u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "SeoProperties.SavePage; Exception: {0}.", ex2.ToString());
			throw;
		}
		return true;
	}
}
