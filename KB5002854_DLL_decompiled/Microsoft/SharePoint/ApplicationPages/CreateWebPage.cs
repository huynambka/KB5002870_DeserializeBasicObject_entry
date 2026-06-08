using System;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class CreateWebPage : LayoutsPageBase
{
	protected Label NameDescLabel;

	protected TextBox Name;

	protected Label NameErrorLabel;

	protected Label TargetLibrary;

	protected Button btnCreate;

	protected Label nameLabel;

	protected TextBox nameInput;

	protected Panel errorPanel;

	protected Label errorMessageLabel;

	protected Label hiddenPageUrlLabelExtension;

	protected Label pageUrlLabel;

	protected Button createButton;

	private string ListId
	{
		get
		{
			return ((Control)(object)this).ViewState["ListId"] as string;
		}
		set
		{
			((Control)(object)this).ViewState["ListId"] = value;
		}
	}

	private string TargetFolder
	{
		get
		{
			return ((Control)(object)this).ViewState["TargetFolder"] as string;
		}
		set
		{
			((Control)(object)this).ViewState["TargetFolder"] = value;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		if (!SPUtility.IsCompatibilityLevel15Up)
		{
			Button button = (SPUtility.IsCompatibilityLevel15Up ? createButton : btnCreate);
			button.Attributes.Add("onclick", "SP.SOD.executeFunc('sp.ui.dialog.js', 'SP.UI.ModalDialog.showModalDialog', function() { wikiTopWindow = window.self._dlgWndTop(); wikiTopWindow.WikiLoadingDialogRef =  wikiTopWindow.SP.UI.ModalDialog.showWaitScreenWithNoClose(wikiTopWindow.SP.Res.dialogLoading, wikiTopWindow.SP.Res.dialogLoadingText, null, 300);" + button.Attributes["onclick"] + "});");
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Invalid comparison between Unknown and I4
		((LayoutsPageBase)this).OnLoad(e);
		if (((Control)(object)this).Page.IsPostBack)
		{
			return;
		}
		Label label = (SPUtility.IsCompatibilityLevel15Up ? errorMessageLabel : NameErrorLabel);
		Label label2 = (SPUtility.IsCompatibilityLevel15Up ? nameLabel : NameDescLabel);
		Button button = (SPUtility.IsCompatibilityLevel15Up ? createButton : btnCreate);
		TextBox textBox = (SPUtility.IsCompatibilityLevel15Up ? nameInput : Name);
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "Name");
		string text = SPRequestParameterUtility.TryGetValueCheckType<Guid>(((Page)this).Request, "List");
		SPList val = null;
		if (string.IsNullOrEmpty(text))
		{
			val = contextWeb.SitePagesLibrary;
			if (val == null)
			{
				string text2 = contextWeb.ServerRelativeUrl;
				if (text2.EndsWith("/", StringComparison.OrdinalIgnoreCase))
				{
					text2 = text2.Substring(0, text2.Length - 1);
				}
				StringBuilder stringBuilder = new StringBuilder(text2);
				stringBuilder.Append("/_layouts/CreateV4PagesLib.aspx");
				if (!string.IsNullOrEmpty(value))
				{
					stringBuilder.Append("?PageName=");
					stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(value));
				}
				SPUtility.Redirect(stringBuilder.ToString(), (SPRedirectFlags)1, ((Control)(object)this).Context);
				return;
			}
		}
		if (!string.IsNullOrEmpty(value))
		{
			textBox.Text = value;
			textBox.CssClass = "ms-hide";
			label2.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("CreateWebPageWithName", new object[1] { value }));
			button.Focus();
		}
		else
		{
			label2.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("CreateWebPageNewPageName", new object[0]));
			textBox.Focus();
		}
		textBox.MaxLength = SPGlobal.iMaxLengthOfFileNameNoSuffix;
		SPList doclib = null;
		string targetFolder = "";
		GetLibraryAndFolderPath(ref targetFolder, ref doclib, val);
		if (doclib == null)
		{
			if (!string.IsNullOrEmpty(text))
			{
				Guid guid = default(Guid);
				if (!SPUtility.TryParseGuid(text, ref guid))
				{
					doclib = contextWeb.SitePagesLibrary;
					if (!SPUtility.IsCompatibilityLevel15Up)
					{
						TargetLibrary.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("CreateWebPageTargetLibrary", new object[1] { doclib.Title }));
					}
					return;
				}
				doclib = contextWeb.Lists[guid];
			}
			if (doclib == null)
			{
				doclib = contextWeb.SitePagesLibrary;
			}
		}
		if ((doclib != null && (int)doclib.BaseTemplate != 119) || doclib == null)
		{
			doclib = contextWeb.SitePagesLibrary;
		}
		if (doclib != null)
		{
			if (!SPUtility.IsCompatibilityLevel15Up)
			{
				TargetLibrary.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("CreateWebPageTargetLibrary", new object[1] { doclib.Title }));
			}
		}
		else
		{
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				errorPanel.Visible = true;
			}
			label.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("CreateWebPageInvalidList", new object[0]));
		}
		string rootFolderUrl = doclib.RootFolderUrl;
		if (string.IsNullOrEmpty(targetFolder) || !targetFolder.StartsWith(rootFolderUrl, StringComparison.OrdinalIgnoreCase) || targetFolder.Equals(rootFolderUrl + "/Forms", StringComparison.OrdinalIgnoreCase))
		{
			string value2 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "RootFolder");
			if (!string.IsNullOrEmpty(value2))
			{
				targetFolder = value2;
			}
			else if (!string.IsNullOrEmpty(targetFolder) && targetFolder.EndsWith("/Forms", StringComparison.OrdinalIgnoreCase))
			{
				targetFolder = targetFolder.Substring(0, targetFolder.Length - "Forms".Length - 1);
			}
		}
		if (string.IsNullOrEmpty(targetFolder) || !targetFolder.StartsWith(doclib.RootFolderUrl, StringComparison.OrdinalIgnoreCase))
		{
			targetFolder = doclib.RootFolderUrl;
		}
		ListId = doclib.ID.ToString("B");
		TargetFolder = targetFolder;
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			hiddenPageUrlLabelExtension.Text = ".aspx";
			pageUrlLabel.Text = SPHttpUtility.HtmlEncode(SPUrlUtility.CombineUrl(contextWeb.Url, (!string.IsNullOrEmpty(TargetFolder)) ? contextWeb.GetWebRelativeUrlFromUrl(TargetFolder) : ""));
		}
	}

	protected void SubmitBtn_Click(object sender, EventArgs e)
	{
		CreateButton_Click(sender, e);
	}

	protected void CreateButton_Click(object sender, EventArgs e)
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Invalid comparison between Unknown and I4
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Expected O, but got Unknown
		Label label = (SPUtility.IsCompatibilityLevel15Up ? errorMessageLabel : NameErrorLabel);
		TextBox textBox = (SPUtility.IsCompatibilityLevel15Up ? nameInput : Name);
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		label.Text = string.Empty;
		((Control)(object)this).Page.Validate();
		if (!((Control)(object)this).Page.IsValid)
		{
			return;
		}
		string listId = ListId;
		string targetFolder = TargetFolder;
		if (string.IsNullOrEmpty(listId) || string.IsNullOrEmpty(targetFolder) || !SPUtility.IsGuid(listId))
		{
			throw new InvalidOperationException();
		}
		SPList val = contextWeb.Lists[new Guid(listId)];
		if ((int)val.BaseTemplate != 119)
		{
			throw new InvalidOperationException();
		}
		string text = textBox.Text.Trim();
		string text2 = text + (text.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase) ? "" : ".aspx");
		string text3 = targetFolder + '/' + text2;
		if (text3.Length > SPGlobal.MAX_FULL_URL_LENGTH)
		{
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				errorPanel.Visible = true;
			}
			label.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("AttachmentUrlTooLong", new object[0]));
			return;
		}
		string text4 = default(string);
		if (!SPUtility.ValidateWikiPageName(text3, text, contextWeb, ref text4))
		{
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				errorPanel.Visible = true;
			}
			label.Text = SPHttpUtility.HtmlEncode(text4);
			return;
		}
		SPLongOperation val2 = null;
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			val2 = new SPLongOperation((Page)(object)this);
			val2.Begin();
		}
		SPFile val3 = SPUtility.CreateNewWikiPage(val, text3);
		SPListItem item = val3.Item;
		((SPItem)item)["WikiField"] = "";
		item.UpdateOverwriteVersion();
		if ((val.ForceCheckout || item.MissingRequiredFields) && !SPUtility.IsCheckedOut((SPItem)(object)item))
		{
			val3.CheckOut();
		}
		SQM.DpIncrementOne((SQMDP)6520);
		string text5 = text3 + "?WikiPageMode=Edit&InitialTabId=Ribbon.EditingTools.CPEditTab&VisibilityContext=WSSWikiPage";
		string text6 = "window.frameElement.navigateParent('" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncode(text5, false)) + "'); window.frameElement.cancelPopUp();";
		if (!string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "IsDlg")))
		{
			if (val2 != null && SPUtility.IsCompatibilityLevel15Up)
			{
				val2.EndScript(text6);
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<script type='text/javascript'>");
			stringBuilder.Append(text6);
			stringBuilder.Append("</script>");
			((Control)(object)this).Context.Response.Write(stringBuilder);
			((Control)(object)this).Context.Response.Flush();
			((Control)(object)this).Context.Response.End();
		}
		else
		{
			SPUtility.Redirect(text5, (SPRedirectFlags)1, ((Control)(object)this).Context);
		}
	}

	private void GetLibraryAndFolderPath(ref string targetFolder, ref SPList doclib, SPList defaultPageList)
	{
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "Url");
		if (string.IsNullOrEmpty(value))
		{
			return;
		}
		Uri uri = new Uri(value);
		value = uri.GetComponents(UriComponents.Path, UriFormat.SafeUnescaped);
		value = "/" + value;
		value = ((UnsecuredLayoutsPageBase)this).Web.GetWebRelativeUrlFromUrl(value);
		int num = value.LastIndexOf('/');
		if (num != -1)
		{
			value = value.Substring(0, num);
		}
		char[] array = new char[1] { '/' };
		value = value.Trim(array);
		string[] array2 = value.Split(array);
		int num2 = array2.Length;
		while (num2 > 0)
		{
			try
			{
				string serverRelativeUrlFromUrl = contextWeb.GetServerRelativeUrlFromUrl(value);
				if (string.IsNullOrEmpty(targetFolder))
				{
					targetFolder = serverRelativeUrlFromUrl;
				}
				if (defaultPageList != null && string.Compare(defaultPageList.RootFolderUrl, serverRelativeUrlFromUrl, StringComparison.OrdinalIgnoreCase) == 0)
				{
					doclib = defaultPageList;
				}
				else
				{
					doclib = contextWeb.GetList(serverRelativeUrlFromUrl);
				}
				break;
			}
			catch (Exception)
			{
				doclib = null;
				targetFolder = "";
			}
			int num3 = value.LastIndexOf('/');
			if (num3 != -1)
			{
				value = value.Substring(0, num3);
				num2--;
				continue;
			}
			break;
		}
	}
}
