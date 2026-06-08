using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Security.Application;
using Microsoft.SharePoint.Spx.WebsiteCore;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Spx.WebSite.ApplicationPages;

public class PageProperties : SharepointLayoutsPageBase
{
	protected HtmlInputButton applyBtn;

	protected HtmlInputButton submitBtn;

	protected HtmlInputButton pageSettingsBtn;

	protected HtmlInputButton searchPropsBtn;

	protected HtmlInputButton helpBtn;

	protected HtmlGenericControl pageSettingsDiv;

	protected HtmlGenericControl searchOptimDiv;

	protected HtmlInputHidden pageUrl;

	protected HtmlInputText pageTitle;

	protected HtmlInputText navTitleText;

	protected Label txtUrl;

	protected Label dateTimeCreated;

	protected Label dateTimeModified;

	protected Label fileSize;

	protected Label isInNav;

	protected TextBox keywords;

	protected TextBox description;

	protected HtmlInputCheckBox needNav;

	protected HtmlInputCheckBox headerCheck;

	protected HtmlInputCheckBox footerCheck;

	protected HtmlInputCheckBox navigationCheck;

	protected string helpHookupScript = string.Empty;

	private string pageBeingEdited = string.Empty;

	public string PageTitleValue => pageTitle.Value;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)262144;

	protected override void OnPreRender(EventArgs e)
	{
		((Control)this).OnPreRender(e);
	}

	protected void PgSettingsBtn_OnClick(object sender, EventArgs e)
	{
		searchOptimDiv.Visible = false;
		pageSettingsDiv.Visible = true;
	}

	protected void SearchPropsBtn_OnClick(object sender, EventArgs e)
	{
		searchOptimDiv.Visible = true;
		pageSettingsDiv.Visible = false;
	}

	protected void SubmitBtn_Click(object sender, EventArgs e)
	{
		ApplyBtn_Click(sender, e);
		((Page)this).ClientScript.RegisterClientScriptBlock(((object)this).GetType(), "closeWindow", "commitWindow();", addScriptTags: true);
	}

	protected void ApplyBtn_Click(object sender, EventArgs e)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		SPUtility.ValidateFormDigest();
		SPWeb web = SPContext.Current.Web;
		PageManager val = new PageManager(web, pageBeingEdited);
		if (pageTitle.Value.Length > 123)
		{
			pageTitle.Value = pageTitle.Value.Substring(0, 123);
		}
		if (navTitleText.Value.Length > 100)
		{
			navTitleText.Value = navTitleText.Value.Substring(0, 100);
		}
		if (keywords.Text.Length > 1024)
		{
			keywords.Text = keywords.Text.Substring(0, 1024);
		}
		if (description.Text.Length > 250)
		{
			description.Text = description.Text.Substring(0, 250);
		}
		val.NavTitle = navTitleText.Value;
		val.Description = description.Text;
		val.Keywords = keywords.Text;
		val.Title = pageTitle.Value;
		val.HeaderEnabled = headerCheck.Checked;
		val.FooterEnabled = footerCheck.Checked;
		val.NavEnabled = navigationCheck.Checked;
		val.InNav = needNav.Checked;
		isInNav.Text = AntiXss.HtmlEncode(val.InNav ? Loc.Get("Yes") : Loc.Get("No"));
		if ((needNav.Checked && val.ParentPageId == null) || (val.ParentPageId != null && val.ParentPageId.Length <= 0))
		{
			val.ParentPageId = "0";
		}
		val.UpdatePageNavigation();
		val.UpdatePageMetaInfo();
		PublicSite.UpdateSiteMapHtml(web);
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
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		pageBeingEdited = ((Control)(object)this).Context.Request.QueryString["PBE"];
		SPWeb web = SPContext.Current.Web;
		pageBeingEdited = (pageBeingEdited.StartsWith("/", StringComparison.Ordinal) ? pageBeingEdited : ("/" + pageBeingEdited));
		PageManager val = new PageManager(web, pageBeingEdited);
		if (!((Page)this).IsPostBack)
		{
			pageTitle.Value = ((Page)this).Server.HtmlDecode(val.Title);
			searchOptimDiv.Visible = false;
			pageSettingsDiv.Visible = true;
			keywords.Text = ((Page)this).Server.HtmlDecode(val.Keywords);
			description.Text = ((Page)this).Server.HtmlDecode(val.Description);
			navTitleText.Value = val.NavTitle;
			txtUrl.Text = AntiXss.HtmlEncode(val.SpFile.Name);
			pageUrl.Value = val.SpFile.ServerRelativeUrl;
			dateTimeCreated.Text = SPUtility.FormatDate(web, val.SpFile.TimeCreated, (SPDateFormat)0);
			dateTimeModified.Text = SPUtility.FormatDate(web, val.SpFile.TimeLastModified, (SPDateFormat)0);
			headerCheck.Checked = val.HeaderEnabled;
			footerCheck.Checked = val.FooterEnabled;
			navigationCheck.Checked = val.NavEnabled;
			fileSize.Text = AntiXss.HtmlEncode(string.Format(CultureInfo.CurrentCulture, Loc.Get("FileSizeKilobytesFormat"), new object[1] { (double)val.SpFile.TotalLength / 1000.0 }));
			isInNav.Text = AntiXss.HtmlEncode(val.InNav ? Loc.Get("Yes") : Loc.Get("No"));
			needNav.Checked = val.InNav;
			((Control)(object)this).DataBind();
		}
	}
}
