using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ApplicationPages;

public class WebPartGalleryPickerPage : WebPartPage
{
	protected PlaceHolder PlaceHolderTitle;

	protected PlaceHolder PlaceHolderTitleInTitle;

	protected PlaceHolder PlaceHolderWebPartPickerControl;

	protected PlaceHolder PlaceHolderOpenToolPane;

	protected Table webPartsTable;

	protected HyperLink openWebPartGalleryButton;

	protected WebPartGalleryPicker webPartGalleryPicker;

	protected Literal maxWebPartExceededMessage;

	protected int numberOfWebPartsInZone;

	protected int maxWebPartsInZone = 50;

	protected bool IsIE55Up
	{
		get
		{
			HttpBrowserCapabilities browser = ((Control)(object)this).Page.Request.Browser;
			if (browser.Type.IndexOf("IE") >= 0 && browser.Win32 && (browser.MajorVersion >= 6 || (browser.MajorVersion >= 5 && browser.MinorVersion >= 0.5)))
			{
				return true;
			}
			return false;
		}
	}

	protected bool IsBidiWeb
	{
		get
		{
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			uint language = contextWeb.Language;
			if (1025 != language)
			{
				return 1037 == language;
			}
			return true;
		}
	}

	protected override void CreateChildControls()
	{
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Expected O, but got Unknown
		string value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "ZoneDisplayName");
		if (!string.IsNullOrEmpty(value))
		{
			PlaceHolderTitle.Controls.Add(new LiteralControl(SPResource.GetString("AddWebParts", new object[0])));
			PlaceHolderTitleInTitle.Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncode(string.Format(SPResource.GetString("AddWebPartsTo", new object[0]), value))));
		}
		else
		{
			ULS.SendTraceTag(926251621u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "{0}", new object[1] { "Why is there no ZoneDisplayName passed in to the webpart gallery popup??" });
		}
		openWebPartGalleryButton = new HyperLink();
		openWebPartGalleryButton.Attributes.Add("style", "font-weight:bold;font-size:8pt;font-family:tahoma;color:#345BA7");
		openWebPartGalleryButton.CssClass = "ms-webpartpickerpagetext";
		openWebPartGalleryButton.NavigateUrl = "javascript:SetOpenToolPane();";
		openWebPartGalleryButton.ID = "OpenWebPartGalleryInToolPaneButton";
		openWebPartGalleryButton.Text = SPResource.GetString("ClosePopUpAndOpenToolPane", new object[0]);
		Table table = new Table();
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		tableCell.Controls.Add(openWebPartGalleryButton);
		tableRow.Cells.Add(tableCell);
		table.Rows.Add(tableRow);
		PlaceHolderOpenToolPane.Controls.Add(table);
		string[] array = null;
		bool flag = true;
		if (!string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "Groups")))
		{
			array = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "Groups").Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = SPHttpUtility.UrlKeyValueDecode(array[i]);
			}
		}
		if (SPRequestParameterUtility.QueryStringEquals(((Control)(object)this).Page.Request, "ShowListsAndLibraries", "false", StringComparison.OrdinalIgnoreCase))
		{
			flag = false;
		}
		webPartGalleryPicker = new WebPartGalleryPicker(array, flag, value);
		PlaceHolderWebPartPickerControl.Controls.Add((Control)(object)webPartGalleryPicker);
	}

	protected override void OnLoad(EventArgs e)
	{
		int? value = SPRequestParameterUtility.GetValue<int?>(((Control)(object)this).Page.Request, "NumberOfWebPartsInZone");
		if (value.HasValue)
		{
			numberOfWebPartsInZone = value.Value;
		}
		int? value2 = SPRequestParameterUtility.GetValue<int?>(((Control)(object)this).Page.Request, "MaxWebPartsInZone");
		if (value2.HasValue)
		{
			maxWebPartsInZone = value2.Value;
		}
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "ReturnValueScript", getScriptBlock());
		string text = "function onenter(e)\r\n            {\r\n                var eventObj = window.event?window.event:e;\r\n                var keyCode = eventObj.keyCode?eventObj.keyCode:eventObj.which;\r\n                var obj = eventObj.target ? eventObj.target : eventObj.srcElement;\r\n                if (keyCode == 13 && obj.parentNode.className != \"ms-webpart-titleText\")\r\n                {\r\n                    " + ((Page)this).ClientScript.GetPostBackEventReference(((PickerDialogMaster)((Control)(object)this).Page.Master).BtnOk, "") + ";\r\n                }\r\n            }";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "KeyPressedScript", text);
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "PickerScriptHookUp", "document.onkeypress=onenter;window.onload=OnPickerDivResize;window.onresize=OnPickerDivResize;");
		((Control)this).OnLoad(e);
	}

	protected override void OnInit(EventArgs e)
	{
		((PickerDialogMaster)((Control)(object)this).Page.Master).BtnOk.Click += btnOk_Click;
		((PickerDialogMaster)((Control)(object)this).Page.Master).BtnOk.Attributes.Add("accesskey", "O");
		((PickerDialogMaster)((Control)(object)this).Page.Master).BtnOk.Text = SPResource.GetString("WebPartPopUpGalleryAddButton", new object[0]);
		((WebPartPage)this).OnInit(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoadComplete(EventArgs e)
	{
		((Page)this).OnLoadComplete(e);
		CheckRights();
	}

	protected void CheckRights()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		SPWeb web = SPContext.Current.Web;
		SPUser currentUser = SPContext.Current.Web.CurrentUser;
		bool flag = currentUser != null && currentUser.IsSiteAuditor;
		if (!flag)
		{
			SPBasePermissions defaultLayoutsRights = LayoutsPageBase.DefaultLayoutsRights;
			flag = ((SPSecurableObject)web).DoesUserHavePermissions(defaultLayoutsRights);
		}
		if (!flag)
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
	}

	protected void btnOk_Click(object sender, EventArgs e)
	{
		if (!((Control)(object)this).Page.IsValid)
		{
			return;
		}
		if (webPartGalleryPicker == null)
		{
			((Control)(object)this).EnsureChildControls();
		}
		string[] listOfSelectedWebParts = webPartGalleryPicker.GetListOfSelectedWebParts();
		if (listOfSelectedWebParts.Length == 0)
		{
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "CloseWindow", "window.close();");
			return;
		}
		if (listOfSelectedWebParts.Length + numberOfWebPartsInZone > maxWebPartsInZone)
		{
			maxWebPartExceededMessage.Text = string.Format(CultureInfo.CurrentCulture, SPResource.GetString("WebPartAdderMaxWebPartsExceededMsg", new object[0]), new object[1] { maxWebPartsInZone });
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < listOfSelectedWebParts.Length; i++)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(",");
			}
			stringBuilder.Append(SPHttpUtility.UrlPathEncode(listOfSelectedWebParts[i], false));
		}
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "ReturnValuesToCaller", GetReturnValueScript(stringBuilder.ToString()));
	}

	private static string GetReturnValueScript(string returnValue)
	{
		return "var ret ='" + SPHttpUtility.EcmaScriptStringLiteralEncode(returnValue) + "';\r\n                setModalDialogReturnValue(parent.window, ret);\r\n                parent.window.close()";
	}

	private string getScriptBlock()
	{
		return "\r\n\r\n            function SetOpenToolPane()\r\n            {\r\n                setModalDialogReturnValue(parent.window, 'OpenToolPane');\r\n                window.close();\r\n            }\r\n            ";
	}
}
