using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Security.Application;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Spx.WebsiteCore;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Spx.WebSite.ApplicationPages;

public class CreatePage : SharepointLayoutsPageBase
{
	private const string CLID = "Microsoft.SharePoint.Spx.WebSite.ApplicationPages.CreatePage";

	private const string OptGroupHtml = "<optgroup label=\"{0}\">{1}</optgroup>";

	private const string OptionHtml = "<option value=\"{0}\" CustomTemplate=\"{2}\">{1}</option>";

	protected HtmlInputButton btnCancel;

	protected HtmlInputButton btnSubmit;

	protected HtmlInputButton prevBtn;

	protected HtmlInputButton nextBtn;

	protected HtmlInputHidden currentPageType;

	protected HtmlInputHidden currentNavPositionOldParent;

	protected HtmlInputHidden currentNavPositionOldRank;

	protected HtmlInputHidden currentNavId;

	protected HtmlInputHidden currentItemParent;

	protected HtmlInputCheckBox headerCheck;

	protected HtmlInputCheckBox footerCheck;

	protected HtmlInputCheckBox navigationCheck;

	protected HtmlInputCheckBox chkOverwrite;

	protected HtmlInputCheckBox needNav;

	protected HtmlInputText newPageTitle;

	protected HtmlInputText txtUrl;

	protected HtmlInputText navTitleText;

	protected Label litUrl;

	protected HtmlGenericControl pagePropDiv;

	protected HtmlGenericControl pageTempDiv;

	protected HtmlGenericControl webTemplatesHolder;

	protected HtmlSelect parentSelectBox;

	protected PlaceHolder hiddenInputsPlaceHolder;

	protected string helpHookupScript;

	protected FileManager fileManager;

	protected SPWeb web;

	private static string fileExistsMessageScript = "<script>alert(\"{0}\");</script>";

	private static string fileExistsMessageScriptGuid = "068529C3-8AAA-45b3-89DA-6030BD04E39C";

	private static string fileCreationSuccessScript = "<script>commitWindow('{0}');</script>";

	private static string fileCreationSuccessScriptGuid = "CB36F4A3-BB0C-4602-9514-E01DC8214834";

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)262144;

	protected override void OnPreRender(EventArgs e)
	{
		((Control)this).OnPreRender(e);
	}

	protected void SubmitBtn_ServerClick(object sender, EventArgs e)
	{
		//IL_015c: Expected O, but got Unknown
		ValidatePageControls();
		string value = newPageTitle.Value;
		string value2 = txtUrl.Value;
		string value3 = currentPageType.Value;
		string value4 = navTitleText.Value;
		SPFile val = null;
		try
		{
			if (value3.StartsWith("TemplateGallery", StringComparison.OrdinalIgnoreCase))
			{
				if (!value3.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase))
				{
					throw new InvalidOperationException("Invalid file template specified");
				}
				val = fileManager.AddPageFromCustomTemplate(value3, value2, value, chkOverwrite.Checked, value4, int.Parse(currentItemParent.Value, CultureInfo.InvariantCulture), needNav.Checked);
			}
			else
			{
				val = fileManager.AddStandardPage(Loc.Culture, value2, value, value4, int.Parse(currentItemParent.Value, CultureInfo.InvariantCulture), value3, chkOverwrite.Checked, needNav.Checked);
			}
			val.Properties["mswh_HeaderEnabled"] = headerCheck.Checked.ToString();
			val.Properties["mswh_FooterEnabled"] = footerCheck.Checked.ToString();
			val.Properties["mswh_NavEnabled"] = navigationCheck.Checked.ToString();
			val.Update();
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			if (ex2.ErrorCode == -2130575257)
			{
				((Page)this).ClientScript.RegisterClientScriptBlock(((object)this).GetType(), fileExistsMessageScriptGuid, string.Format(CultureInfo.InvariantCulture, fileExistsMessageScript, new object[1] { Loc.Get("CP_ErrFileExists") }));
				return;
			}
			if (ex2.ErrorCode == -2147023080)
			{
				((Page)this).ClientScript.RegisterClientScriptBlock(((object)this).GetType(), fileExistsMessageScriptGuid, string.Format(CultureInfo.InvariantCulture, fileExistsMessageScript, new object[1] { Loc.Get("CP_SiteQuotaExceeded") }));
				return;
			}
			ULS.SendTraceTag(1731606839u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Medium, SPXDiagnosticCategory.GetLogFormatString("Microsoft.SharePoint.Spx.WebSite.ApplicationPages.CreatePage", "SubmitBtn_ServerClick", string.Concat(" fileName=", value2, " newPageTitle=", newPageTitle, " overwrite=", chkOverwrite.Checked.ToString())), SPXDiagnosticCategory.GetExceptionString((Exception)(object)ex2));
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(1731606840u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Medium, SPXDiagnosticCategory.GetLogFormatString("Microsoft.SharePoint.Spx.WebSite.ApplicationPages.CreatePage", "SubmitBtn_ServerClick", string.Concat(" fileName=", value2, " newPageTitle=", newPageTitle, " overwrite=", chkOverwrite.Checked.ToString(), " templateName=", value3)), SPXDiagnosticCategory.GetExceptionString(ex3));
			return;
		}
		((Page)this).ClientScript.RegisterClientScriptBlock(((object)this).GetType(), fileCreationSuccessScriptGuid, string.Format(CultureInfo.InvariantCulture, fileCreationSuccessScript, new object[1] { val.ServerRelativeUrl }));
	}

	protected void NextBtn_ServerClick(object sender, EventArgs e)
	{
		((Control)(object)this).ViewState["Template"] = currentPageType.Value;
		pagePropDiv.Visible = true;
		pageTempDiv.Visible = false;
		HtmlInputButton htmlInputButton = btnSubmit;
		bool visible = (nextBtn.Disabled = true);
		htmlInputButton.Visible = visible;
		HtmlInputButton htmlInputButton2 = nextBtn;
		HtmlInputButton htmlInputButton3 = prevBtn;
		bool flag2 = (btnSubmit.Disabled = false);
		bool visible2 = (htmlInputButton3.Disabled = flag2);
		htmlInputButton2.Visible = visible2;
		string value = currentPageType.Value;
		if (value.StartsWith("TemplateGallery", StringComparison.OrdinalIgnoreCase))
		{
			SPFile file = web.GetFile(value);
			string value2 = file.Properties["mswh_HeaderEnabled"] as string;
			string value3 = file.Properties["mswh_FooterEnabled"] as string;
			string value4 = file.Properties["mswh_NavEnabled"] as string;
			headerCheck.Checked = string.IsNullOrEmpty(value2) || bool.Parse(value2);
			footerCheck.Checked = string.IsNullOrEmpty(value3) || bool.Parse(value3);
			navigationCheck.Checked = string.IsNullOrEmpty(value4) || bool.Parse(value4);
		}
	}

	protected void PrevBtn_ServerClick(object sender, EventArgs e)
	{
		pagePropDiv.Visible = false;
		pageTempDiv.Visible = true;
		HtmlInputButton htmlInputButton = nextBtn;
		HtmlInputButton htmlInputButton2 = prevBtn;
		bool flag = (btnSubmit.Disabled = true);
		bool visible = (htmlInputButton2.Disabled = flag);
		htmlInputButton.Visible = visible;
		HtmlInputButton htmlInputButton3 = btnSubmit;
		bool visible2 = (nextBtn.Disabled = false);
		htmlInputButton3.Visible = visible2;
	}

	protected override void OnInit(EventArgs e)
	{
		InitializeComponent();
		((AdminPageBase)this).OnInit(e);
	}

	private void InitializeComponent()
	{
		((Control)this).Load += Page_Load;
	}

	private void Page_Load(object sender, EventArgs e)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected O, but got Unknown
		SPUserEngagement.WriteLog("SiteDesigner_CreatePageAspxPageLoad", (Dictionary<string, object>)null);
		CultureInfo culture = Loc.Culture;
		btnCancel.Value = Loc.Get("Cancel");
		btnSubmit.Value = Loc.Get("Finish");
		prevBtn.Value = Loc.Get("BackAngleBkt");
		nextBtn.Value = Loc.Get("NextAngleBkt");
		web = SPContext.Current.Web;
		SPUtility.EnsureAuthentication(web);
		fileManager = new FileManager(web);
		((Control)(object)this).ViewState["Template"] = currentPageType.Value;
		BindThemeSelectorControls(culture);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			HtmlInputCheckBox htmlInputCheckBox = headerCheck;
			HtmlInputCheckBox htmlInputCheckBox2 = footerCheck;
			bool flag = (navigationCheck.Checked = true);
			bool flag3 = (htmlInputCheckBox2.Checked = flag);
			htmlInputCheckBox.Checked = flag3;
			BindNavigationControls();
			litUrl.Text = AntiXss.HtmlEncode(web.Url + "/" + FileManager.PublicSitePathValue + "/");
			HtmlGenericControl htmlGenericControl = pagePropDiv;
			bool visible = (btnSubmit.Visible = false);
			htmlGenericControl.Visible = visible;
			HtmlGenericControl htmlGenericControl2 = pageTempDiv;
			bool visible2 = (nextBtn.Visible = true);
			htmlGenericControl2.Visible = visible2;
		}
	}

	private void BindThemeSelectorControls(CultureInfo culture)
	{
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Expected O, but got Unknown
		PageType[] values = PageTypeList.GetValues(culture);
		StringBuilder stringBuilder = new StringBuilder();
		string empty = string.Empty;
		string text = string.Empty;
		foreach (PageType val in values)
		{
			if (!val.Name.StartsWith("_internal_", StringComparison.OrdinalIgnoreCase))
			{
				stringBuilder.AppendFormat("<option value=\"{0}\" CustomTemplate=\"{2}\">{1}</option>", AntiXss.JavaScriptEncode(AntiXss.HtmlEncode(val.Name), false), AntiXss.HtmlEncode(val.Description), "false");
				if (text.Length == 0)
				{
					text = val.Name;
				}
				HtmlInputHidden htmlInputHidden = new HtmlInputHidden();
				htmlInputHidden.ID = "HidDescription" + val.Name;
				htmlInputHidden.Value = val.LongDescription;
				hiddenInputsPlaceHolder.Controls.Add(htmlInputHidden);
				htmlInputHidden = new HtmlInputHidden();
				htmlInputHidden.ID = "HidImage" + val.Name;
				string text2 = ResourceUtility.GetResourceUrl((ResourceType)2, val.ImageName, true, false).ToString();
				htmlInputHidden.Value = text2 + ":" + val.ImageClassName;
				hiddenInputsPlaceHolder.Controls.Add(htmlInputHidden);
			}
		}
		empty += string.Format(CultureInfo.InvariantCulture, "<optgroup label=\"{0}\">{1}</optgroup>", new object[2]
		{
			Loc.Get("CP_OfficeLiveTemplates"),
			stringBuilder.ToString()
		});
		stringBuilder.Remove(0, stringBuilder.Length);
		SPFolder folder = web.GetFolder("TemplateGallery");
		if (folder.Exists && folder.ItemCount > 0)
		{
			foreach (SPFile item in (SPBaseCollection)folder.Files)
			{
				SPFile val2 = item;
				if (val2.Name.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase))
				{
					string arg = HttpUtility.HtmlEncode(PageManager.GetPagePropertyValue(val2, "vti_title"));
					stringBuilder.AppendFormat("<option value=\"{0}\" CustomTemplate=\"{2}\">{1}</option>", val2.Url, arg, "true");
					HtmlInputHidden htmlInputHidden2 = new HtmlInputHidden();
					htmlInputHidden2.ID = "HidDescription" + val2.Url;
					htmlInputHidden2.Value = PageManager.GetPagePropertyValue(val2, "mswh_templateDescription");
					hiddenInputsPlaceHolder.Controls.Add(htmlInputHidden2);
				}
			}
			empty += string.Format(CultureInfo.InvariantCulture, "<optgroup label=\"{0}\">{1}</optgroup>", new object[2]
			{
				Loc.Get("CP_MyTemplates"),
				stringBuilder.ToString()
			});
		}
		webTemplatesHolder.InnerHtml = string.Format(CultureInfo.InvariantCulture, "<select style=\"width:290px;\" id=\"lbWebTemplate\" size=\"20\" class=\"MSG_StandardText\" onchange=\"OnWebTemplateChange()\">{0}</select>", new object[1] { empty });
		if (((Control)(object)this).ViewState["Template"] != null && !string.IsNullOrEmpty((string)((Control)(object)this).ViewState["Template"]))
		{
			currentPageType.Value = (string)((Control)(object)this).ViewState["Template"];
		}
		else
		{
			currentPageType.Value = text;
		}
	}

	private void BindNavigationControls()
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		parentSelectBox.Items.Clear();
		parentSelectBox.Items.Add(new ListItem(Loc.Get("CP_RootNode"), "0"));
		string value = "new";
		string value2 = "new";
		int num = -1;
		SPNavigationNodeCollection globalNodes = web.Navigation.GlobalNodes;
		foreach (SPNavigationNode item2 in (SPBaseCollection)globalNodes)
		{
			SPNavigationNode val = item2;
			if (Navigation.IsNavNodeVisible(val))
			{
				ListItem item = new ListItem(val.Title, val.Id.ToString(CultureInfo.InvariantCulture));
				parentSelectBox.Items.Add(item);
			}
		}
		currentNavPositionOldParent.Value = value;
		currentNavPositionOldRank.Value = num.ToString(CultureInfo.InvariantCulture);
		parentSelectBox.Value = value;
		currentNavId.Value = value2;
	}

	private void ValidatePageControls()
	{
		if (txtUrl.Value.Length > 123)
		{
			txtUrl.Value = txtUrl.Value.Substring(0, 123);
		}
		if (newPageTitle.Value.Length > 100)
		{
			newPageTitle.Value = newPageTitle.Value.Substring(0, 100);
		}
		if (navTitleText.Value.Length > 25)
		{
			navTitleText.Value = navTitleText.Value.Substring(0, 25);
		}
		SPUtility.ValidateFormDigest();
	}
}
