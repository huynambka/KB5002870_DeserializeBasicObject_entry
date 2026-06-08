using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class RteUploadDialogPage : RteDialogPageBase
{
	protected Literal PageTitle;

	protected Literal ListOfUniquePerms;

	protected Literal WikiLibHasUniquePerms;

	protected Label InputFileLabel;

	protected HtmlInputFile InputFile;

	protected Label ErrorLabel;

	protected DropDownList TargetList;

	protected CheckBox OverwriteFile;

	protected Button btnOk;

	private bool m_asImage;

	private bool m_asImageSet;

	internal bool AsImage
	{
		get
		{
			if (!m_asImageSet)
			{
				m_asImage = SPRequestParameterUtility.QueryStringEquals(((Page)(object)this).Request, "Dialog", "uploadimage", StringComparison.OrdinalIgnoreCase);
				m_asImageSet = true;
			}
			return m_asImage;
		}
	}

	protected string CreateNewDocLibLink
	{
		get
		{
			string text = "/" + SPUtility.ContextLayoutsFolder + "/new.aspx?FeatureId={00bfea71-e717-4e80-aa17-d0c71b360101}&ListTemplate=101";
			if (((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl != "/")
			{
				return ((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl + text;
			}
			return text;
		}
	}

	protected override void OnLoad(EventArgs args)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Invalid comparison between I4 and Unknown
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Invalid comparison between I4 and Unknown
		base.OnLoad(args);
		if (((Control)(object)this).Page.IsPostBack)
		{
			return;
		}
		WikiLibHasUniquePerms.Text = "true";
		SortedList<string, SPList> sortedList = new SortedList<string, SPList>();
		SortedList<string, SPList> sortedList2 = new SortedList<string, SPList>();
		StringBuilder stringBuilder = new StringBuilder("{");
		using (new SuppressAccessDeniedRedirectInScope())
		{
			SPListCollection lists = ((UnsecuredLayoutsPageBase)this).Web.Lists;
			foreach (SPList item in (SPBaseCollection)lists)
			{
				SPList val = item;
				try
				{
					if (val.Hidden || 1 != (int)val.BaseType || 119 == (int)val.BaseTemplate || !(val is SPDocumentLibrary) || !val.DoesUserHavePermissionsForUI((SPBasePermissions)2, false))
					{
						continue;
					}
					SPDocumentLibrary val2 = (SPDocumentLibrary)(object)((val is SPDocumentLibrary) ? val : null);
					if (!val2.IsCatalog)
					{
						if (val.IsSiteAssetsLibrary)
						{
							sortedList.Add(val.Title, val);
						}
						else
						{
							sortedList2.Add(val.Title, val);
						}
						if (((SPSecurableObject)val).HasUniqueRoleAssignments)
						{
							StringBuilder stringBuilder2 = new StringBuilder("'");
							stringBuilder2.Append(val.ID.ToString());
							stringBuilder2.Append("':'',");
							stringBuilder.Append(stringBuilder2.ToString());
						}
					}
				}
				catch (UnauthorizedAccessException)
				{
				}
				catch (SPException)
				{
				}
			}
		}
		if (stringBuilder.Length > 1)
		{
			stringBuilder = new StringBuilder(stringBuilder.ToString().Substring(0, stringBuilder.Length - 1));
		}
		stringBuilder.Append("}");
		ListOfUniquePerms.Text = stringBuilder.ToString();
		foreach (KeyValuePair<string, SPList> item2 in sortedList)
		{
			SPList value = item2.Value;
			if (value != null)
			{
				TargetList.Items.Add(new ListItem(item2.Key, Convert.ToString(value.ID, CultureInfo.InvariantCulture), enabled: true));
			}
		}
		foreach (KeyValuePair<string, SPList> item3 in sortedList2)
		{
			SPList value2 = item3.Value;
			if (value2 != null)
			{
				TargetList.Items.Add(new ListItem(item3.Key, Convert.ToString(value2.ID, CultureInfo.InvariantCulture), enabled: true));
			}
		}
		if (AsImage)
		{
			PageTitle.Text = ((UnsecuredLayoutsPageBase)this).GetResourceString("upload_pagetitle_imglib", new object[0]);
			InputFile.Accept = "image/*";
		}
		if (TargetList.Items.Count == 0)
		{
			TargetList.Enabled = false;
			InputFile.Disabled = true;
			OverwriteFile.Enabled = false;
			btnOk.Enabled = false;
		}
		string value3 = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "Source");
		if (string.IsNullOrEmpty(value3))
		{
			return;
		}
		try
		{
			Uri uri = new Uri(value3);
			value3 = uri.GetComponents(UriComponents.Path, UriFormat.Unescaped);
			value3 = "/" + value3;
		}
		catch (UriFormatException ex3)
		{
			ErrorLabel.Text = SPHttpUtility.HtmlEncode(ex3.Message);
			return;
		}
		int num = value3.LastIndexOf('/');
		if (num != -1)
		{
			value3 = value3.Substring(0, num);
		}
		SPFolder val3 = (SPKillSwitch.IsActivated(new Guid("C6DF83D0-2FA2-47B9-B3FD-F5299A8EE77F"), "09/05/2016", "Use SPResourcePath KillSwitch") ? ((UnsecuredLayoutsPageBase)this).Web.GetFolder(value3) : ((UnsecuredLayoutsPageBase)this).Web.GetFolder(SPResourcePath.FromDecodedUrl(value3)));
		if (val3.Exists)
		{
			Guid parentListId = val3.ParentListId;
			if (parentListId != Guid.Empty && !((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web.Lists[parentListId]).HasUniqueRoleAssignments)
			{
				WikiLibHasUniquePerms.Text = "false";
			}
		}
	}

	protected override void OnInit(EventArgs e)
	{
		btnOk.Attributes.Add("accesskey", "O");
		btnOk.Attributes.Add("onclick", "SP.SOD.executeFunc('sp.ui.dialog.js', 'SP.UI.ModalDialog.showModalDialog', function() { wikiTopWindow = window.self._dlgWndTop(); wikiTopWindow.WikiLoadingDialogRef =  wikiTopWindow.SP.UI.ModalDialog.showWaitScreenWithNoClose(wikiTopWindow.SP.Res.dialogLoading, wikiTopWindow.SP.Res.dialogLoadingText, null, 300);" + btnOk.Attributes["onclick"] + "});");
		((UnsecuredLayoutsPageBase)this).OnInit(e);
	}

	protected void btnOk_Click(object sender, EventArgs e)
	{
		//IL_0432: Expected O, but got Unknown
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Invalid comparison between Unknown and I4
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Invalid comparison between Unknown and I4
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Expected O, but got Unknown
		HttpPostedFile postedFile = InputFile.PostedFile;
		if (postedFile == null)
		{
			ErrorLabel.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("upload_document_file_missing", new object[0]));
			return;
		}
		string text = postedFile.FileName;
		int num = text.LastIndexOf('\\');
		if (num >= 0)
		{
			text = text.Substring(num + 1);
		}
		if (!SPUrlUtility.IsLegalFileName(text) || postedFile.ContentLength <= 0)
		{
			ErrorLabel.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("upload_document_file_invalid", new object[0]));
			return;
		}
		SPList val = null;
		try
		{
			val = ((UnsecuredLayoutsPageBase)this).Web.Lists[new Guid(TargetList.SelectedItem.Value)];
		}
		catch (ArgumentException)
		{
			ErrorLabel.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("ListGone", new object[0]));
			return;
		}
		if ((int)val.BaseType != 1 || (int)val.BaseTemplate == 119 || !(val is SPDocumentLibrary) || !val.DoesUserHavePermissionsForUI((SPBasePermissions)2, false))
		{
			ErrorLabel.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("CouldNotUploadFile", new object[1] { postedFile.FileName }));
			return;
		}
		string text2 = "";
		string text3 = "";
		if (val.IsSiteAssetsLibrary)
		{
			text2 = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "Source");
			if (string.IsNullOrEmpty(text2))
			{
				ErrorLabel.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("CouldNotUploadFile", new object[1] { postedFile.FileName }));
				return;
			}
			try
			{
				Uri uri = new Uri(text2);
				text2 = uri.GetComponents(UriComponents.Path, UriFormat.Unescaped);
				text2 = "/" + text2;
			}
			catch (UriFormatException ex2)
			{
				ErrorLabel.Text = SPHttpUtility.HtmlEncode(ex2.Message);
				return;
			}
			string extension = Path.GetExtension(text2);
			if (!string.IsNullOrEmpty(extension))
			{
				text2 = text2.Substring(0, text2.LastIndexOf(extension, StringComparison.Ordinal));
			}
			text2 = ((UnsecuredLayoutsPageBase)this).Web.GetWebRelativeUrlFromUrl(text2);
			text2 = val.RootFolderUrl + ((!string.IsNullOrEmpty(text2)) ? ("/" + text2) : string.Empty);
			text3 = text2 + '/' + text;
		}
		else
		{
			text3 = val.RootFolder.ServerRelativeUrl + '/' + text;
		}
		if (text3.Length > SPGlobal.MAX_FULL_URL_LENGTH)
		{
			ErrorLabel.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("AttachmentUrlTooLong", new object[0]));
			return;
		}
		if (!OverwriteFile.Checked)
		{
			SPFile val2 = (SPKillSwitch.IsActivated(new Guid("C6DF83D0-2FA2-47B9-B3FD-F5299A8EE77F"), "09/05/2016", "Use SPResourcePath KillSwitch") ? ((UnsecuredLayoutsPageBase)this).Web.GetFile(text3) : ((UnsecuredLayoutsPageBase)this).Web.GetFile(SPResourcePath.FromDecodedUrl(text3)));
			if (val2.Exists)
			{
				ErrorLabel.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("FileAlreadyExistsError", new object[3] { val2.Name, val2.ModifiedBy, val2.TimeLastModified }));
				return;
			}
		}
		SPFile val3 = null;
		SPFolder val4 = null;
		text2 = ((UnsecuredLayoutsPageBase)this).Web.GetWebRelativeUrlFromUrl(text2);
		try
		{
			if (val.IsSiteAssetsLibrary && !string.IsNullOrEmpty(text2))
			{
				if (text2.StartsWith("/"))
				{
					text2 = text2.Substring(1);
				}
				string[] array = text2.Split('/');
				SPFolder val5 = null;
				string text4 = null;
				string[] array2 = array;
				foreach (string text5 in array2)
				{
					text4 = ((!string.IsNullOrEmpty(text4)) ? (text4 + "/" + text5) : text5);
					val5 = new SPFolder(((UnsecuredLayoutsPageBase)this).Web, text4);
					if (!val5.Exists)
					{
						val5.ParentFolder.SubFolders.Add(val5.Url);
					}
				}
				val4 = val5;
			}
			else
			{
				val4 = val.RootFolder;
			}
			val3 = val4.Files.Add(text3, postedFile.InputStream, OverwriteFile.Checked, string.Empty, false);
		}
		catch (SPException ex3)
		{
			SPException ex4 = ex3;
			if (!string.IsNullOrEmpty(((Exception)(object)ex4).Message))
			{
				ErrorLabel.Text = SPHttpUtility.HtmlEncode(((Exception)(object)ex4).Message);
				return;
			}
		}
		if (val3 == null)
		{
			ErrorLabel.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("CouldNotUploadFile", new object[1] { postedFile.FileName }));
		}
		else
		{
			ReturnData(text3, text, val, val4, val3);
		}
	}

	private void ReturnData(string targetFileUrl, string filename, SPList myList, SPFolder uploadedFolder, SPFile uploadedFile)
	{
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		StringBuilder stringBuilder = new StringBuilder();
		if (AsImage)
		{
			stringBuilder.Append("<img src=\"");
			stringBuilder.Append(SPHttpUtility.UrlPathEncode(targetFileUrl, false));
			stringBuilder.Append("\" alt=\"");
			stringBuilder.Append(SPHttpUtility.HtmlEncode(filename));
			stringBuilder.Append("\" />");
		}
		else
		{
			string text = ((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl;
			if (text.EndsWith("/", StringComparison.OrdinalIgnoreCase))
			{
				text = text.Substring(0, text.Length - 1);
			}
			string text2 = text + "/" + SPUtility.GetLayoutsFolder(((UnsecuredLayoutsPageBase)this).Web) + "/images/" + SPUtility.MapToIcon(((UnsecuredLayoutsPageBase)this).Web, filename, string.Empty, (IconSize)0);
			string embeddedDocumentHTML = SPWikiUtility.GetEmbeddedDocumentHTML(SPHttpUtility.UrlPathEncode(targetFileUrl, false), SPHttpUtility.UrlPathEncode(text2, true), filename, true);
			stringBuilder.Append(embeddedDocumentHTML);
		}
		string text3 = SPHttpUtility.EcmaScriptStringLiteralEncode(stringBuilder.ToString());
		string text4;
		if (base.UseDivDialog)
		{
			InputFileLabel.Enabled = false;
			ErrorLabel.Enabled = false;
			TargetList.Enabled = false;
			btnOk.Enabled = false;
			ScriptLink.RegisterScriptAfterUI((Control)(object)this, ((Control)(object)this).Page, "SP.UI.Dialog.js", false, false);
			string editFormUrl = UploadPage.GetEditFormUrl(((UnsecuredLayoutsPageBase)this).Web, myList, uploadedFolder, SPContentTypeId.Empty, null, uploadedFile, null, ((Page)(object)this).Request);
			text4 = "\r\n                    function SearchAndReplaceHtml(html, oldValue, newValue)\r\n                    {\r\n                        var lastIndex = html.indexOf(oldValue);\r\n                        while (lastIndex != -1)\r\n                        {\r\n                            var newhtml = html.substring(0, lastIndex);\r\n                            newhtml += newValue;\r\n                            newhtml += html.substring(lastIndex + oldValue.length);\r\n                            html = newhtml;\r\n                                      \r\n                            lastIndex = html.indexOf(oldValue, (lastIndex + oldValue.length));\r\n                        }\r\n                        return html;\r\n                    }\r\n\r\n                    var openPropertyPanel = function()\r\n                    {\r\n                        var dlg = window.top.g_childDialog;\r\n\r\n                        var propCallback = function(dialogResult, dialogReturnValue)\r\n                        {\r\n\r\n                            if (dlg)\r\n                            {\r\n                                var html = '" + text3 + "';\r\n                                if(dialogReturnValue != null)\r\n                                {\r\n                                    var oldUrl = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncode(targetFileUrl, false)) + "';\r\n                                    var newUrl = dialogReturnValue['newFileUrl'];\r\n\r\n                                    if (newUrl != null && oldUrl != newUrl)\r\n                                    {\r\n                                        newUrl = STSHtmlEncode(newUrl);\r\n                                        html = SearchAndReplaceHtml(html, oldUrl, newUrl);\r\n                                        oldHtmlEncodedUrl = STSHtmlEncode(oldUrl);\r\n                                        if (oldHtmlEncodedUrl != oldUrl)\r\n                                        {                                        \r\n                                            html = SearchAndReplaceHtml(html, oldUrl, newUrl);\r\n                                        }\r\n                                    }\r\n                                }\r\n                                commonModalDialogClose(1, html);\r\n                            }\r\n                        }\r\n                        var dopt = {url: '" + SPHttpUtility.EcmaScriptStringLiteralEncode(editFormUrl) + "', dialogReturnValueCallback: propCallback };\r\n                        SP.UI.ModalDialog.showModalDialog(dopt);\r\n\r\n                    }\r\n                    ExecuteOrDelayUntilScriptLoaded(openPropertyPanel, 'sp.ui.dialog.js');";
		}
		else
		{
			text4 = "\r\n                    window.returnValue = '" + text3 + "';\r\n                    window.close();";
		}
		text4 += "var loadDlg = window.self._dlgWndTop().WikiLoadingDialogRef;\r\n                                if (loadDlg)\r\n                                    loadDlg.close(null);";
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "ReturnValuesToCaller", text4);
	}
}
