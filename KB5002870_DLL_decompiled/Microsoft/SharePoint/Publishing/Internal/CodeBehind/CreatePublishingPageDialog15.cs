using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class CreatePublishingPageDialog15 : BasePublishingPage
{
	private string folderUrl;

	private string originalRequestedName;

	protected System.Web.UI.WebControls.Label nameLabel;

	protected TextBox nameInput;

	protected System.Web.UI.WebControls.Label hiddenPageUrlLabelExtension;

	protected System.Web.UI.WebControls.Label pageUrlLabel;

	protected DocumentLibraryFileExistValidator fileExistValidator;

	protected UrlNameValidator urlNameValidator;

	protected System.Web.UI.WebControls.Label hiddenContextTermStoreId;

	protected System.Web.UI.WebControls.Label hiddenContextTermSetId;

	protected System.Web.UI.WebControls.Label hiddenContextParentTermId;

	protected System.Web.UI.WebControls.Label hiddenNavigationProvider;

	protected System.Web.UI.WebControls.Label hiddenContextLcid;

	protected Panel mainPanel;

	protected Panel errorPanel;

	protected System.Web.UI.WebControls.Label errorMessageLabel;

	protected Button createButton;

	protected GoBackButton cancelButton;

	private TaxonomySession taxonomySession;

	private TaxonomySession TaxonomySession
	{
		get
		{
			if (taxonomySession == null)
			{
				taxonomySession = TaxonomyNavigation.CreateTaxonomySessionForEdit(((UnsecuredLayoutsPageBase)this).Web);
			}
			return taxonomySession;
		}
	}

	private void GetManagedNavigationSettings(out bool doAddToNav, out bool doCreateFriendlyUrl)
	{
		doAddToNav = false;
		doCreateFriendlyUrl = false;
		TaxonomyNavigationContext current = TaxonomyNavigationContext.Current;
		if ((current == null || current.NavigationTerm == null) && !TaxonomyNavigation.AreFriendlyUrlsEnabledForWeb(base.CurrentPublishingWeb.Web))
		{
			return;
		}
		WebNavigationSettings webNavigationSettings = new WebNavigationSettings(base.CurrentPublishingWeb.Web);
		doAddToNav = webNavigationSettings.AddNewPagesToNavigation;
		doCreateFriendlyUrl = webNavigationSettings.CreateFriendlyUrlsForNewPages;
		if (!doCreateFriendlyUrl && !doAddToNav)
		{
			return;
		}
		NavigationTermSetItem contextTermOrTermSet = FriendlyUrlUtilities.GetContextTermOrTermSet(nullIfMissing: true);
		if (contextTermOrTermSet != null)
		{
			NavigationTermSet navigationTermSet = contextTermOrTermSet as NavigationTermSet;
			if (navigationTermSet == null)
			{
				NavigationTerm navigationTerm = contextTermOrTermSet as NavigationTerm;
				navigationTermSet = navigationTerm.TermSet;
			}
			if (!TaxonomyNavigation.DoesUserHaveNavigationAuthorPermissions(navigationTermSet, base.CurrentPublishingWeb.Web))
			{
				doCreateFriendlyUrl = false;
				doAddToNav = false;
			}
		}
		else
		{
			doCreateFriendlyUrl = false;
			doAddToNav = false;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Expected O, but got Unknown
		base.OnLoad(e);
		bool doAddToNav = false;
		bool doCreateFriendlyUrl = false;
		GetManagedNavigationSettings(out doAddToNav, out doCreateFriendlyUrl);
		if (doCreateFriendlyUrl || doAddToNav)
		{
			NavigationTermSetItem contextTermOrTermSet = FriendlyUrlUtilities.GetContextTermOrTermSet(nullIfMissing: true);
			if (contextTermOrTermSet != null)
			{
				using (TaxonomyNavigation.BeginElevationIfAuthorized(TaxonomySession))
				{
					contextTermOrTermSet = contextTermOrTermSet.GetAsEditable(TaxonomySession);
					if (contextTermOrTermSet.GetTaxonomyTermSetItem() is Term { IsPinned: not false } term)
					{
						mainPanel.Visible = false;
						createButton.Visible = false;
						((FormComponent)cancelButton).ControlMode = (SPControlMode)1;
						errorPanel.Visible = true;
						errorMessageLabel.Text = SPHttpUtility.HtmlEncode(Resources.GetFormattedString("CannotCreatePageInPinnedItem", term.Name));
						return;
					}
				}
			}
		}
		bool value = SPRequestParameterUtility.GetValue<bool>(((Page)(object)this).Request, "ValidateName", (SPRequestParameterSource)2);
		string value2 = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "Name", (SPRequestParameterSource)2);
		folderUrl = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "RootFolder", (SPRequestParameterSource)2);
		if (!doCreateFriendlyUrl)
		{
			((WebControl)(object)urlNameValidator).Enabled = true;
			fileExistValidator.Enabled = true;
			fileExistValidator.DocumentLibrary = (SPDocumentLibrary)base.CurrentPublishingWeb.PagesList;
			hiddenPageUrlLabelExtension.Text = ".aspx";
		}
		else
		{
			((WebControl)(object)urlNameValidator).Enabled = value;
			fileExistValidator.Enabled = false;
			hiddenPageUrlLabelExtension.Text = "";
		}
		if (!((Control)(object)this).Page.IsPostBack)
		{
			if (!string.IsNullOrEmpty(value2))
			{
				nameInput.Text = value2;
				nameInput.CssClass = "ms-hide";
				nameLabel.Text = SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "CreateWebPageWithName", new object[1] { value2 }));
				createButton.Focus();
			}
			else
			{
				nameLabel.Text = SPHttpUtility.HtmlEncode(Resources.GetString("CreatePageNameEntryLabel"));
				nameInput.Focus();
				pageUrlLabel.Visible = true;
			}
			hiddenContextLcid.Text = CultureInfo.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture);
			if (doCreateFriendlyUrl)
			{
				NavigationTermSetItem contextTermOrTermSet2 = FriendlyUrlUtilities.GetContextTermOrTermSet(nullIfMissing: true);
				if (contextTermOrTermSet2 != null)
				{
					NavigationTermSetItem newFriendlyUrlParent = FriendlyUrlUtilities.GetNewFriendlyUrlParent(contextTermOrTermSet2, doAddAsSibling: true);
					pageUrlLabel.Text = SPHttpUtility.HtmlEncode(FriendlyUrlUtilities.GetFullyQualifiedFriendlyUrl(newFriendlyUrlParent, ((UnsecuredLayoutsPageBase)this).Site));
					hiddenContextTermStoreId.Text = newFriendlyUrlParent.GetTermSet().TermStoreId.ToString();
					NavigationTermSet navigationTermSet = null;
					if (newFriendlyUrlParent is NavigationTerm)
					{
						navigationTermSet = newFriendlyUrlParent.GetTermSet();
						hiddenContextTermSetId.Text = navigationTermSet.Id.ToString();
						hiddenContextParentTermId.Text = newFriendlyUrlParent.Id.ToString();
					}
					else
					{
						navigationTermSet = newFriendlyUrlParent as NavigationTermSet;
						hiddenContextTermSetId.Text = navigationTermSet.Id.ToString();
						hiddenContextParentTermId.Text = "";
					}
					hiddenContextLcid.Text = TaxonomyNavigation.GetNavigationLcidForWeb(base.CurrentPublishingWeb.Web).ToString(CultureInfo.InvariantCulture);
					hiddenNavigationProvider.Text = FriendlyUrlUtilities.GetNavProviderNameAssociatedWithTermSet(navigationTermSet, base.CurrentPublishingWeb.Web);
				}
			}
			else
			{
				pageUrlLabel.Text = SPHttpUtility.HtmlEncode(SPUrlUtility.CombineUrl(base.CurrentPublishingWeb.Url, base.CurrentPublishingWeb.PagesListName.ToLowerInvariant()));
			}
			nameInput.MaxLength = 123;
		}
		else
		{
			originalRequestedName = nameInput.Text;
			if (originalRequestedName.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase))
			{
				originalRequestedName = originalRequestedName.Remove(checked(originalRequestedName.Length - ".aspx".Length));
			}
			if (!base.CurrentPublishingWeb.GetBooleanProperty("__AllowSpacesInNewPageName", defaultValue: false) && nameInput.Visible)
			{
				nameInput.Text = nameInput.Text.Replace(' ', '-');
			}
		}
	}

	private PublishingPage CreatePublishingPage(string newPageName, PageLayout pageLayout, SPFolder folder, bool doCreateFriendlyUrl)
	{
		//IL_0083: Expected O, but got Unknown
		PublishingPage publishingPage = null;
		bool tryNakedToken = true;
		do
		{
			try
			{
				if (doCreateFriendlyUrl)
				{
					newPageName = PublishingPage.GetUniquePageName(newPageName, tryNakedToken, base.CurrentPublishingWeb, doRemoveInvalidUrlChars: true, folder);
				}
				if (!newPageName.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase))
				{
					newPageName += ".aspx";
				}
				publishingPage = ((folder != null) ? base.CurrentPublishingWeb.AddPublishingPage(newPageName, pageLayout, folder) : base.CurrentPublishingWeb.AddPublishingPage(newPageName, pageLayout));
				if (publishingPage != null && doCreateFriendlyUrl && publishingPage.ListItem.ParentList.ForceCheckout)
				{
					publishingPage.CheckIn(string.Empty);
					publishingPage.CheckOut();
				}
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				if (doCreateFriendlyUrl && (ex2.ErrorCode == -2130575306 || ex2.ErrorCode == -2130575257))
				{
					tryNakedToken = false;
					continue;
				}
				throw;
			}
		}
		while (doCreateFriendlyUrl && publishingPage == null);
		return publishingPage;
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	protected void CreateButton_Click(object sender, EventArgs e)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		BeginOperation val = null;
		ULS.SendTraceTag(3539584u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Smooth Page Creation: add page");
		bool doAddToNav = false;
		bool doCreateFriendlyUrl = false;
		GetManagedNavigationSettings(out doAddToNav, out doCreateFriendlyUrl);
		if (!((Control)(object)this).Page.IsValid)
		{
			return;
		}
		if (val == null)
		{
			val = (BeginOperation)delegate(SPLongOperation longOperation)
			{
				PublishingWeb currentPublishingWeb = base.CurrentPublishingWeb;
				PublishingPage publishingPage = null;
				SPFolder val2 = null;
				if (!string.IsNullOrEmpty(folderUrl))
				{
					val2 = currentPublishingWeb.Web.GetFolder(folderUrl);
					if (!val2.Exists)
					{
						string text = CommonUtilities.ConcatUrls(folderUrl, nameInput.Text);
						SPUtility.CreateParentFoldersForFile(currentPublishingWeb.PagesList, text, false);
						val2 = currentPublishingWeb.Web.GetFolder(folderUrl);
					}
				}
				PageLayout pageLayout = null;
				string text2 = ((Page)(object)this).Request.QueryString.Get("PLUrl");
				if (string.IsNullOrEmpty(text2))
				{
					pageLayout = currentPublishingWeb.DefaultPageLayout;
				}
				else
				{
					try
					{
						pageLayout = new PageLayout(((UnsecuredLayoutsPageBase)this).Web.GetListItem(text2));
					}
					catch (Exception)
					{
						ULS.SendTraceTag(1901012u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Unable to create PageLayout from listitem of path : {0}", text2);
						pageLayout = currentPublishingWeb.DefaultPageLayout;
					}
				}
				publishingPage = CreatePublishingPage(nameInput.Text, pageLayout, val2, doCreateFriendlyUrl);
				if (publishingPage != null && originalRequestedName != null)
				{
					publishingPage.Title = originalRequestedName;
					publishingPage.IsFriendlyUrlPage = doCreateFriendlyUrl;
					publishingPage.Update();
				}
				string text3 = string.Empty;
				if (doCreateFriendlyUrl || doAddToNav)
				{
					NavigationTermSetItem contextTermOrTermSet = FriendlyUrlUtilities.GetContextTermOrTermSet(nullIfMissing: true);
					if (contextTermOrTermSet != null)
					{
						try
						{
							using (TaxonomyNavigation.BeginElevationIfAuthorized(TaxonomySession))
							{
								contextTermOrTermSet = contextTermOrTermSet.GetAsEditable(TaxonomySession);
								text3 = FriendlyUrlUtilities.CreateTermAndFriendlyUrl(originalRequestedName, contextTermOrTermSet, publishingPage, doCreateFriendlyUrl, doAddToNav, doAddAsSibling: true);
							}
							SPUserEngagement.WriteLog("Taxonomy_NewPageWithTermCreated", (Dictionary<string, object>)null);
						}
						catch (UnauthorizedAccessException)
						{
							ULS.SendTraceTag(1869143u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "UnauthorizedAccessException: Skipping friendly URL creation for newly created page {0}.", publishingPage.Url);
						}
						catch (TermStoreOperationException ex3)
						{
							ULS.SendTraceTag(2885761u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "TermStoreOperationException: failed to create friendly URL for newly created page {0}. {1}", publishingPage.Url, ex3.ToString());
							((SPItem)publishingPage.ListItem).Delete();
							throw;
						}
					}
					else
					{
						ULS.SendTraceTag(1869144u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Missing navigation context: Skipping friendly URL creation for newly created page {0}.", publishingPage.Url);
					}
				}
				if (string.IsNullOrEmpty(text3))
				{
					text3 = SPHttpUtility.UrlPathEncode(publishingPage.ListItem.File.ServerRelativeUrl, false);
				}
				FinishUrl = ConsoleUtilities.DesignModeUrl(text3);
				if (!string.IsNullOrEmpty(((Page)(object)this).Request.QueryString.Get("IsDlg")))
				{
					if (((Page)(object)this).Request.QueryString["shouldRedirectPage"] == "0")
					{
						string text4 = CommonUtilities.ConvertToAbsoluteUrl(FinishUrl, currentPublishingWeb.Web.Site);
						longOperation.EndScript("window.frameElement.commitPopup('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text4) + "');");
					}
					else
					{
						longOperation.EndScript("window.frameElement.navigateParent('" + SPHttpUtility.EcmaScriptStringLiteralEncode(FinishUrl) + "');");
					}
				}
				else
				{
					longOperation.End(FinishUrl);
				}
			};
		}
		SPLongOperation.Begin(val);
	}
}
