using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Design;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class CreateNewHtmlPage : BasePublishingPage
{
	private enum CreationMode
	{
		MasterPage,
		PageLayout
	}

	protected EncodedLiteral pageTitle;

	protected EncodedLiteral pageTitleInTitleArea;

	protected InputFormSection nameSection;

	protected InputFormSection masterPageSection;

	protected InputFormSection associatedContentTypeSection;

	protected InputFormSection associatedCatalogSection;

	protected Label associatedContentTypeSectionDescription;

	protected TextBox nameTextBox;

	protected DropDownListWithDetails masterPageSelectionControl;

	protected DropDownListWithDetails pageLayoutContentTypeSelectionControl;

	protected DropDownListWithDetails catalogSelectionControl;

	protected InputFormRadioButton associatedContentType;

	protected InputFormRadioButton associatedCatalog;

	protected Button buttonCancel;

	private static readonly SPBasePermissions RequiredRightsMask = (SPBasePermissions)131111;

	private DropDownListWithDetails.ItemInfo[] pageLayoutContentTypesDataList;

	private string nameWithoutExtension;

	protected CustomValidator masterValidation;

	protected InputFormCustomValidator fileDoesNotExist;

	private CreationMode CurrentCreationMode
	{
		get
		{
			string strA = ((Control)(object)this).Page.Request.QueryString["Mode"];
			CreationMode result = CreationMode.MasterPage;
			if (string.Compare(strA, "PL", StringComparison.OrdinalIgnoreCase) == 0)
			{
				result = CreationMode.PageLayout;
			}
			return result;
		}
	}

	protected override SPBasePermissions RightsRequired => RequiredRightsMask;

	private bool ShouldShowCatalogContentTypes
	{
		get
		{
			SPWeb rootWeb = ((UnsecuredLayoutsPageBase)this).Web.Site.RootWeb;
			List<CatalogConnectionSettings> list = (List<CatalogConnectionSettings>)CatalogConnectionManager.ReadFromPropertyBag(rootWeb.AllProperties, rootWeb.Url);
			if (list != null)
			{
				return list.Count > 0;
			}
			return false;
		}
	}

	private SPFile SourceMasterPageFile
	{
		get
		{
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			string text = "startermaster.html";
			CultureInfo cultureInfo = new CultureInfo(((UnsecuredLayoutsPageBase)this).Web.RegionalSettings.ServerLanguage.LCID);
			string text2 = CommonUtilities.ConcatUrls(((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl, string.Format(CultureInfo.InvariantCulture, "{0}/{1}/{2}", new object[3] { "_catalogs/masterpage", cultureInfo.Name, text }));
			SPFile file = ((UnsecuredLayoutsPageBase)this).Web.GetFile(text2);
			if (!file.Exists)
			{
				text2 = CommonUtilities.ConcatUrls(((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl, string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2] { "_catalogs/masterpage", text }));
				file = ((UnsecuredLayoutsPageBase)this).Web.GetFile(text2);
				if (!file.Exists)
				{
					throw new SPException(string.Format(CultureInfo.InvariantCulture, "{0} does not exist.", new object[1] { text }));
				}
			}
			return file;
		}
	}

	private string TargetFolder
	{
		get
		{
			string text = ((Control)(object)this).Page.Request.QueryString["RootFolder"];
			if (text == null)
			{
				return CommonUtilities.ConcatUrls(((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl, "_catalogs/masterpage");
			}
			return text;
		}
	}

	private string NameWithoutExtension
	{
		get
		{
			if (nameWithoutExtension == null)
			{
				nameWithoutExtension = nameTextBox.Text.Trim();
				nameWithoutExtension = nameWithoutExtension.Replace(".html", "").Replace(".htm", "").Replace(".aspx", "")
					.Replace(".master", "");
			}
			return nameWithoutExtension;
		}
	}

	private string PathToHtmlPage => CommonUtilities.ConcatUrls(TargetFolder, NameWithoutExtension + ".html");

	private string PathToAspNetMasterPage => CommonUtilities.ConcatUrls(TargetFolder, NameWithoutExtension + ".master");

	private string PathToPageLayout => CommonUtilities.ConcatUrls(TargetFolder, NameWithoutExtension + ".aspx");

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreInit(EventArgs e)
	{
		((LayoutsPageBase)this).OnPreInit(e);
	}

	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		((Control)(object)this).EnsureChildControls();
		if (!((Control)(object)this).Page.IsPostBack)
		{
			LoadValues();
			nameTextBox.Focus();
		}
	}

	private void LoadValues()
	{
		((Control)(object)this).EnsureChildControls();
		if (CurrentCreationMode == CreationMode.PageLayout)
		{
			((Literal)(object)pageTitle).Text = Resources.GetString("HtmlDesignCreateNewHtmlTitleForPageLayout");
			((Literal)(object)pageTitleInTitleArea).Text = Resources.GetString("HtmlDesignCreateNewHtmlTitleForPageLayout");
			List<DropDownListWithDetails.ItemInfo> masterPagesDataList = DesignUtilities.GetMasterPagesDataList(((UnsecuredLayoutsPageBase)this).Site, useAspNetMasterPageUrl: false);
			LoadContentTypes();
			LoadCatalogs();
			masterPageSelectionControl.DataList = masterPagesDataList.ToArray();
			pageLayoutContentTypeSelectionControl.DataList = pageLayoutContentTypesDataList;
			string url = SiteAdminUrls.GetUrl(SiteAdminPages.ManageContentTypes, SPContext.Current.Site);
			StringBuilder stringBuilder = new StringBuilder((string)((TemplateControl)(object)this).GetGlobalResourceObject("cms", "createnewhtml_associatedcontenttype_description"));
			bool flag = !((UnsecuredLayoutsPageBase)this).Site.IsSmallBusinessWebsite();
			if (flag)
			{
				stringBuilder.AppendFormat(CultureInfo.CurrentUICulture, (string)((TemplateControl)(object)this).GetGlobalResourceObject("cms", "createnewhtml_associatedcontenttype_description_managecontenttypes"), new object[1] { url });
			}
			if (catalogSelectionControl.DataList == null || catalogSelectionControl.DataList.Length <= 0)
			{
				((WebControl)(object)associatedContentType).Style.Add(HtmlTextWriterStyle.Display, "none");
				((Control)(object)associatedCatalog).Visible = false;
			}
			else
			{
				associatedContentTypeSection.Title = (string)((TemplateControl)(object)this).GetGlobalResourceObject("cms", "createnewhtml_associatedcontenttypeorcatalog_header");
				stringBuilder.Clear();
				stringBuilder.Append((string)((TemplateControl)(object)this).GetGlobalResourceObject("cms", "createnewhtml_associatedcontenttypeorcatalog_description"));
				if (flag)
				{
					stringBuilder.AppendFormat(CultureInfo.CurrentUICulture, (string)((TemplateControl)(object)this).GetGlobalResourceObject("cms", "createnewhtml_associatedcontenttypeorcatalog_description_managecontenttypes"), new object[1] { url });
				}
			}
			associatedContentTypeSectionDescription.Text = SPHttpUtility.NoEncode(stringBuilder.ToString());
		}
		else
		{
			((Literal)(object)pageTitle).Text = Resources.GetString("HtmlDesignCreateNewHtmlTitleForMasterPage");
			((Literal)(object)pageTitleInTitleArea).Text = Resources.GetString("HtmlDesignCreateNewHtmlTitleForMasterPage");
			((Control)(object)masterPageSection).Visible = false;
			((Control)(object)associatedContentTypeSection).Visible = false;
		}
		ConfigureCancelButton(buttonCancel);
	}

	private void LoadContentTypes()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		SPWeb rootWeb = ((UnsecuredLayoutsPageBase)this).Web.Site.RootWeb;
		SPContentTypeCollection availableContentTypes = rootWeb.AvailableContentTypes;
		List<DropDownListWithDetails.ItemInfo> list = new List<DropDownListWithDetails.ItemInfo>();
		int num = 0;
		foreach (SPContentType item in (SPBaseCollection)availableContentTypes)
		{
			SPContentType val = item;
			if (!((UnsecuredLayoutsPageBase)this).Site.IsSmallBusinessWebsite())
			{
				SPContentTypeId id = val.Id;
				if (((SPContentTypeId)(ref id)).IsChildOf(ContentTypeId.Page) && !((object)val.Id/*cast due to .constrained prefix*/).Equals((object)ContentTypeId.Page))
				{
					SPContentTypeId id2 = val.Id;
					if (!((SPContentTypeId)(ref id2)).IsChildOf(ContentTypeId.SearchBoundPage) || ShouldShowCatalogContentTypes)
					{
						goto IL_00c5;
					}
				}
			}
			if (!((UnsecuredLayoutsPageBase)this).Site.IsSmallBusinessWebsite())
			{
				continue;
			}
			SPContentTypeId id3 = val.Id;
			if (!((SPContentTypeId)(ref id3)).IsChildOf(SmallBusinessWebsiteContentTypeId.Page))
			{
				continue;
			}
			goto IL_00c5;
			IL_00c5:
			num = checked(num + 1);
			list.Add(new DropDownListWithDetails.ItemInfo
			{
				Value = ((object)val.Id/*cast due to .constrained prefix*/).ToString(),
				Name = val.Name,
				DescriptionHtml = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(val.Description),
				PreviewImageUrl = CommonUtilities.GetDefaultPageLayoutPreviewImageUrl(((UnsecuredLayoutsPageBase)this).Site)
			});
		}
		if (num == 0)
		{
			throw new SPException(Resources.GetString("ErrorNoContentTypeToSelect"));
		}
		pageLayoutContentTypesDataList = list.ToArray();
	}

	private void LoadCatalogs()
	{
		SPWeb rootWeb = ((UnsecuredLayoutsPageBase)this).Web.Site.RootWeb;
		List<CatalogConnectionSettings> list = (List<CatalogConnectionSettings>)CatalogConnectionManager.ReadFromPropertyBag(rootWeb.AllProperties, rootWeb.Url);
		if (list == null)
		{
			ULS.SendTraceTag(1352200u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "CreateNewHtmlPage: No catalogs were configured for site {0}.", rootWeb.Url);
			return;
		}
		List<DropDownListWithDetails.ItemInfo> list2 = new List<DropDownListWithDetails.ItemInfo>();
		foreach (CatalogConnectionSettings item in list)
		{
			list2.Add(new DropDownListWithDetails.ItemInfo
			{
				Value = item.CatalogUrl,
				Name = item.CatalogName,
				DescriptionHtml = item.CatalogDescription
			});
		}
		catalogSelectionControl.DataList = list2.ToArray();
	}

	protected void ButtonSaveSettings_Click(object sender, EventArgs e)
	{
		ULS.SendTraceTag(894788u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "CreateNewHtmlPage.ButtonSaveSettings_Click: start.");
		if (!SPUtility.ValidateFormDigest())
		{
			throw new InvalidOperationException();
		}
		if (((Control)(object)this).Page.IsValid)
		{
			if (CurrentCreationMode == CreationMode.MasterPage)
			{
				CreateHtmlMasterPage();
			}
			else
			{
				CreateHtmlPageLayout();
			}
			if (FinishUrl == null)
			{
				FinishUrl = base.CurrentPublishingWeb.Url;
			}
			ULS.SendTraceTag(894789u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "CreateNewHtmlPage.ButtonSaveSettings_Click: end.");
			CloseDialogOrRedirectToFinishUrl((SPRedirectFlags)16);
		}
	}

	protected void ValidateMaster(object sender, ServerValidateEventArgs e)
	{
		string selectedValue = masterPageSelectionControl.SelectedValue;
		SPListItem editableListItem = AssociatedFile.GetEditableListItem(((UnsecuredLayoutsPageBase)this).Web, selectedValue);
		string text = DesignUtilities.ValidateMasterPageFile(selectedValue, editableListItem);
		if (!string.IsNullOrEmpty(text))
		{
			masterValidation.ErrorMessage = Resources.GetString(text);
			e.IsValid = false;
		}
	}

	protected void ValidateFileDoesNotExist(object sender, ServerValidateEventArgs e)
	{
		if (CurrentCreationMode == CreationMode.MasterPage)
		{
			EnsureFileDoesNotExist(PathToAspNetMasterPage, e);
			return;
		}
		EnsureFileDoesNotExist(PathToPageLayout, e);
		EnsureFileDoesNotExist(PathToHtmlPage, e);
	}

	private void EnsureFileDoesNotExist(string fileUrl, ServerValidateEventArgs e)
	{
		SPFile file = ((UnsecuredLayoutsPageBase)this).Web.GetFile(fileUrl);
		if (file.Exists)
		{
			ULS.SendTraceTag(894790u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "CreateNewHtmlPage: File '{0}' already exists.", fileUrl);
			e.IsValid = false;
			((BaseValidator)(object)fileDoesNotExist).ErrorMessage = Resources.GetFormattedString("ErrorCreateNewHtmlFileAlreadyExists", fileUrl);
		}
	}

	private void CreateHtmlMasterPage()
	{
		//IL_0014: Expected O, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			SourceMasterPageFile.CopyTo(PathToHtmlPage);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(894791u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "CreateNewHtmlPage: Html Master Page could not be created: '{0}'", ((object)ex2).ToString());
			throw;
		}
		SPFile file = ((UnsecuredLayoutsPageBase)this).Web.GetFile(PathToHtmlPage);
		SetNewHTMLMasterPageFields(file, ContentTypeId.HtmlMasterPage);
	}

	private unsafe static void SetNewHTMLMasterPageFields(SPFile file, SPContentTypeId contentTypeId)
	{
		file.CheckOut();
		SPListItem item = file.Item;
		item[FieldId.ContentTypeId] = ((object)(*(SPContentTypeId*)(&contentTypeId))/*cast due to .constrained prefix*/).ToString();
		item[FieldId.Associated] = true.ToString();
		DesignUtilities.UnLockFile(item);
		((SPItem)item).Update();
		file.CheckIn(string.Empty);
	}

	private void CreateHtmlPageLayout()
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		string selectedValue = masterPageSelectionControl.SelectedValue;
		PageLayoutCreationInformation pageLayoutCreationInformation = new PageLayoutCreationInformation();
		pageLayoutCreationInformation.Web = ((UnsecuredLayoutsPageBase)this).Web;
		pageLayoutCreationInformation.MasterPageUrl = selectedValue;
		pageLayoutCreationInformation.NewPageLayoutEditablePath = PathToHtmlPage;
		pageLayoutCreationInformation.NewPageLayoutNameWithoutExtension = NameWithoutExtension;
		if (!((CheckBox)(object)associatedCatalog).Checked || string.IsNullOrEmpty(catalogSelectionControl.SelectedValue))
		{
			string selectedValue2 = pageLayoutContentTypeSelectionControl.SelectedValue;
			pageLayoutCreationInformation.AssociatedContentTypeId = selectedValue2;
			PublishingSite.CreatePageLayout(pageLayoutCreationInformation);
			return;
		}
		SPWeb rootWeb = ((UnsecuredLayoutsPageBase)this).Web.Site.RootWeb;
		List<CatalogConnectionSettings> source = (List<CatalogConnectionSettings>)CatalogConnectionManager.ReadFromPropertyBag(rootWeb.AllProperties, rootWeb.Url);
		CatalogConnectionSettings catalogConnectionSettings = source.Single((CatalogConnectionSettings info) => info.CatalogUrl == catalogSelectionControl.SelectedValue);
		if (catalogConnectionSettings != null)
		{
			pageLayoutCreationInformation.AssociatedContentTypeId = ((object)ContentTypeId.SearchBoundPage/*cast due to .constrained prefix*/).ToString();
			pageLayoutCreationInformation.AssociatedCatalog = catalogConnectionSettings;
			PublishingSite.CreatePageLayout(pageLayoutCreationInformation);
		}
	}
}
