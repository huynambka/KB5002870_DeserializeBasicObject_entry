using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Spx.WebsiteCore;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Spx.WebSite.ApplicationPages;

public class PageTemplateProperties : SharepointLayoutsPageBase
{
	private const string CLID = "WebPages.PageTemplateProperties";

	private const string ChildNavFormat = "{0},{1},{2},{3};";

	private const string ChildNavValues = "<input type=\"hidden\" id=\"{0}\" value=\"{1}\" />";

	protected string helpHookupScript = string.Empty;

	protected SPWeb spWeb;

	protected SPFile spFile;

	protected bool isSaveMode = true;

	protected HtmlInputText templFilenameBox;

	protected HtmlInputText templTitleBox;

	protected TextBox tempDescArea;

	protected Label dateTimeCreated;

	protected Label dateTimeModified;

	protected Label fileSize;

	protected HtmlInputCheckBox chkOverwrite;

	protected string dialogTitle;

	private static string fileExistsMessageScript = "<script>alert(\"{0}\");</script>";

	private static string fileExistsMessageScriptGuid = "068529C3-8AAA-45b3-89DA-6030BD04E39C";

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)262144;

	protected string FileName { get; set; }

	protected string PageTitle
	{
		get
		{
			if (isSaveMode)
			{
				return Loc.Get("PageTemplates_SaveTitleHeader");
			}
			return PageManager.GetPagePropertyValue(spFile, "vti_title");
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		((Control)this).OnPreRender(e);
	}

	protected void ApplyBtn_Click(object sender, EventArgs e)
	{
		//IL_004b: Expected O, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		ValidatePageControls();
		if (isSaveMode)
		{
			try
			{
				FileManager val = new FileManager(spWeb);
				spFile = val.AddFileAsTemplate(spFile.Url, FileName, chkOverwrite.Checked);
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				if (ex2.ErrorCode == -2130575257 || ex2.ErrorCode == -2130245374)
				{
					((Page)this).ClientScript.RegisterClientScriptBlock(((object)this).GetType(), fileExistsMessageScriptGuid, string.Format(CultureInfo.CurrentUICulture, fileExistsMessageScript, new object[1] { Loc.Get("CP_ErrFileExists") }));
				}
				else
				{
					((Page)this).ClientScript.RegisterClientScriptBlock(((object)this).GetType(), fileExistsMessageScriptGuid, string.Format(CultureInfo.CurrentUICulture, fileExistsMessageScript, new object[1] { Loc.Get("L_SaveFailed_ReasonUnknown") }));
				}
				return;
			}
			catch
			{
				((Page)this).ClientScript.RegisterClientScriptBlock(((object)this).GetType(), fileExistsMessageScriptGuid, string.Format(CultureInfo.CurrentUICulture, fileExistsMessageScript, new object[1] { Loc.Get("L_SaveFailed_ReasonUnknown") }));
				return;
			}
		}
		if (templTitleBox.Value.Length > 0)
		{
			spFile.Properties["vti_title"] = templTitleBox.Value;
		}
		spFile.Properties["mswh_templateDescription"] = tempDescArea.Text;
		spFile.Update();
		((Page)this).ClientScript.RegisterClientScriptBlock(((object)this).GetType(), "closeWindow", "commitWindow();", addScriptTags: true);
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
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Expected O, but got Unknown
		spWeb = SPContext.Current.Web;
		FileName = ((Control)(object)this).Context.Request.QueryString["PBE"];
		FileName = (FileName.StartsWith("/", StringComparison.Ordinal) ? FileName : ("/" + FileName));
		spFile = spWeb.GetFile(FileName);
		FileName = spFile.Name;
		isSaveMode = ((Page)this).Request.QueryString["mode"] == null || string.Compare(((Page)this).Request.QueryString["mode"], "props", StringComparison.OrdinalIgnoreCase) != 0;
		if (!((Page)this).IsPostBack)
		{
			if (spFile.Exists)
			{
				templTitleBox.Value = ((Page)this).Server.HtmlDecode(PageManager.GetPagePropertyValue(spFile, "vti_title"));
				tempDescArea.Text = PageManager.GetPagePropertyValue(spFile, "mswh_templateDescription");
			}
			if (isSaveMode)
			{
				templFilenameBox.Value = FileName.Substring(0, FileName.IndexOf('.'));
			}
		}
		if (!isSaveMode)
		{
			PageManager val = new PageManager(spWeb, spFile.Url);
			dateTimeCreated.Text = SPHttpUtility.HtmlEncode(val.SpFile.TimeCreated.ToString("D", CultureInfo.CurrentUICulture));
			dateTimeModified.Text = SPHttpUtility.HtmlEncode(val.SpFile.TimeLastModified.ToString("D", CultureInfo.CurrentUICulture));
			fileSize.Text = SPHttpUtility.HtmlEncode(((double)val.SpFile.TotalLength / 1000.0).ToString(CultureInfo.CurrentUICulture) + "K");
			dialogTitle = Loc.Get("PageTemplates_PropertiesTitleHeader");
		}
		else
		{
			dialogTitle = Loc.Get("PageTemplates_SaveTitle");
		}
		((Control)(object)this).DataBind();
	}

	private void ValidatePageControls()
	{
		if (isSaveMode)
		{
			FileName = ((templFilenameBox.Value.Length > 123) ? templFilenameBox.Value.Substring(0, 123) : templFilenameBox.Value);
		}
		if (templTitleBox.Value.Length > 100)
		{
			templTitleBox.Value = templTitleBox.Value.Substring(0, 100);
		}
		if (tempDescArea.Text.Length > 250)
		{
			tempDescArea.Text = tempDescArea.Text.Substring(0, 250);
		}
		SPUtility.ValidateFormDigest();
	}
}
