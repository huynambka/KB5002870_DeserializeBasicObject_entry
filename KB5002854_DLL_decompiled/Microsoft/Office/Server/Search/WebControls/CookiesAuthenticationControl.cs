using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Net;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class CookiesAuthenticationControl : WebControl, INamingContainer
{
	internal enum CookieFromFileValidity
	{
		Ok,
		FileAbsentOrEmpty,
		FileTooLong
	}

	public const string CookieFromFileErrorPageUrl = "file://local";

	private const string LastModifiedTimeViewStateKey = "LastModifiedTime";

	private RadioButton cookieFromUrlRadioButton;

	private RadioButton cookieFromFileRadioButton;

	private FormsAuthenticationControl formsAuthControl;

	private HtmlInputFile fileBrowser;

	private TextBox errorPageTextBox;

	private string cookieFromFile;

	private CookieFromFileValidity fileValidity;

	private DateTime LastModified
	{
		get
		{
			if (ViewState["LastModifiedTime"] == null)
			{
				ViewState["LastModifiedTime"] = DateTime.MinValue;
			}
			return (DateTime)ViewState["LastModifiedTime"];
		}
		set
		{
			ViewState["LastModifiedTime"] = value;
		}
	}

	private bool HasFileChanges
	{
		get
		{
			if (ViewState["HasFileChanges"] != null)
			{
				return (bool)ViewState["HasFileChanges"];
			}
			return false;
		}
		set
		{
			ViewState.Add("HasFileChanges", value);
		}
	}

	public bool HasChanges
	{
		get
		{
			EnsureChildControls();
			if (cookieFromFileRadioButton.Checked)
			{
				return HasFileChanges;
			}
			return formsAuthControl.HasChanges;
		}
	}

	private string CookieFromFile
	{
		get
		{
			if (cookieFromFile == null)
			{
				cookieFromFile = ViewState["COOKIEFROMFILE"] as string;
			}
			return cookieFromFile;
		}
		set
		{
			if (value == null)
			{
				ViewState.Remove("COOKIEFROMFILE");
			}
			else
			{
				ViewState.Add("COOKIEFROMFILE", value);
			}
		}
	}

	public CookieCollection Cookies
	{
		get
		{
			EnsureChildControls();
			if (cookieFromUrlRadioButton.Checked)
			{
				return formsAuthControl.Cookies;
			}
			return new CookieCollection();
		}
	}

	public StringCollection CookiesAsStrings
	{
		get
		{
			StringCollection stringCollection = new StringCollection();
			if (ObtainsCookieFromUrl)
			{
				foreach (Cookie cookie in Cookies)
				{
					string format = "{0}={1}";
					stringCollection.Add(string.Format(CultureInfo.InvariantCulture, format, new object[2] { cookie.Name, cookie.Value }));
				}
			}
			else
			{
				stringCollection.Add(CookieFromFile);
			}
			return stringCollection;
		}
	}

	public bool HasCookies => CookiesAsStrings.Count > 0;

	public bool ObtainsCookieFromUrl
	{
		get
		{
			EnsureChildControls();
			return cookieFromUrlRadioButton.Checked;
		}
	}

	public string LoginPageLocation
	{
		get
		{
			if (ObtainsCookieFromUrl)
			{
				return formsAuthControl.LoginPageLocation;
			}
			return errorPageTextBox.Text;
		}
	}

	public bool IsValid
	{
		get
		{
			if (ObtainsCookieFromUrl)
			{
				return formsAuthControl.IsValid;
			}
			if (HasCookies && GetErrorPageLocations().Length > 0)
			{
				return ValidateCookieLength();
			}
			return false;
		}
	}

	public void Initialize(Uri loginPageUri, string authSubmissionMethod, string authSubmissionPath, StringCollection cookies, StringCollection errorPages, DateTime lastModified)
	{
		EnsureChildControls();
		CookieFromFile = null;
		LastModified = lastModified;
		if (loginPageUri == null)
		{
			EnableFileBasedInputs();
			if (cookies != null && cookies.Count > 0)
			{
				CookieFromFile = cookies[0];
				HasFileChanges = true;
			}
			StringBuilder stringBuilder = new StringBuilder();
			if (errorPages != null)
			{
				int num = 0;
				StringEnumerator enumerator = errorPages.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						string current = enumerator.Current;
						if (num++ > 0)
						{
							stringBuilder.Append(";");
						}
						stringBuilder.Append(current);
					}
				}
				finally
				{
					if (enumerator is IDisposable disposable)
					{
						disposable.Dispose();
					}
				}
			}
			errorPageTextBox.Text = stringBuilder.ToString();
		}
		else
		{
			DisableFileBasedInputs();
			formsAuthControl.Initialize(loginPageUri, authSubmissionMethod, authSubmissionPath, null, null, cookies, LastModified);
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		EnsureChildControls();
		if (Page.IsPostBack)
		{
			if (cookieFromFileRadioButton.Checked)
			{
				EnableFileBasedInputs();
				SaveCookieFromFile();
				formsAuthControl.ClearUI();
			}
			else
			{
				CookieFromFile = null;
				DisableFileBasedInputs();
			}
		}
		else
		{
			DisableFileBasedInputs();
		}
		string value = GetFileInputDisableScriptReference() + formsAuthControl.GetEnableUIScriptReference();
		cookieFromUrlRadioButton.Attributes.Add("onclick", value);
		cookieFromUrlRadioButton.Attributes.Add("title", SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.CookiesAuthControl_ObtainCookieFromUrlLabelText)));
		value = GetFileInputEnableScriptReference() + formsAuthControl.GetDisableUIScriptReference();
		cookieFromFileRadioButton.Attributes.Add("onclick", value);
		cookieFromFileRadioButton.Attributes.Add("title", SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.CookiesAuthControl_SpecifyCookieForCrawlingLabel)));
	}

	private string GetFileInputEnableScriptReference()
	{
		return "document.getElementById('" + fileBrowser.ClientID + "').disabled=false;document.getElementById('" + errorPageTextBox.ClientID + "').disabled=false;";
	}

	private string GetFileInputDisableScriptReference()
	{
		return "document.getElementById('" + fileBrowser.ClientID + "').disabled=true;document.getElementById('" + errorPageTextBox.ClientID + "').disabled=true;";
	}

	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		cookieFromUrlRadioButton = new RadioButton();
		cookieFromUrlRadioButton.ID = "cookieFromUrlRadioButton";
		cookieFromUrlRadioButton.GroupName = "COOKIERADIOBUTTONS";
		Controls.Add(cookieFromUrlRadioButton);
		cookieFromFileRadioButton = new RadioButton();
		cookieFromFileRadioButton.ID = "cookieFromFileRadioButton";
		cookieFromFileRadioButton.GroupName = cookieFromUrlRadioButton.GroupName;
		Controls.Add(cookieFromFileRadioButton);
		formsAuthControl = new FormsAuthenticationControl();
		formsAuthControl.ID = "formsAuthControl";
		formsAuthControl.Mode = AuthMode.Cookie;
		formsAuthControl.Caption = string.Empty;
		formsAuthControl.ButtonText = StringResourceManager.GetString(LocStringId.CookiesAuthControl_ButtonText);
		formsAuthControl.AccessKey = "G";
		formsAuthControl.MaxCookieLength = 1024u;
		Controls.Add(formsAuthControl);
		errorPageTextBox = new TextBox();
		errorPageTextBox.ID = "errorPageTextBox";
		errorPageTextBox.Columns = 40;
		errorPageTextBox.Attributes.Add("class", "ms-fileinput");
		Controls.Add(errorPageTextBox);
		fileBrowser = new HtmlInputFile();
		fileBrowser.Attributes.Add(HtmlTextWriterAttribute.Accesskey.ToString(), "B");
		fileBrowser.ID = "fileBrowser";
		fileBrowser.Size = 40;
		fileBrowser.Accept = "text/*";
		fileBrowser.Attributes.Add("class", "ms-fileinput");
		fileBrowser.Attributes.Add("onchange", "document.getElementById('" + errorPageTextBox.ClientID + "').disabled=false");
		Controls.Add(fileBrowser);
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		fileValidity = CookieFromFileValidity.Ok;
		if (cookieFromFileRadioButton.Checked)
		{
			if (string.IsNullOrEmpty(CookieFromFile))
			{
				fileValidity = CookieFromFileValidity.FileAbsentOrEmpty;
			}
			else if (!ValidateCookieLength())
			{
				fileValidity = CookieFromFileValidity.FileTooLong;
			}
			if (string.IsNullOrEmpty(errorPageTextBox.Text))
			{
				Page.ClientScript.RegisterHiddenField(ID + "_CookieFromFile_ErrorPagesStatus", "ErrorPagesMissing");
			}
			Page.ClientScript.RegisterHiddenField(ID + "_CookieFromFile_FileStatus", fileValidity.ToString(CultureInfo.InvariantCulture));
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		string format = "<label for='{0}' style='display:none'>{1}</label>";
		EnsureChildControls();
		if (!ObtainsCookieFromUrl && HasFileChanges)
		{
			errorPageTextBox.Enabled = true;
		}
		writer.WriteBeginTag(HtmlTextWriterTag.Span.ToString());
		writer.WriteAttribute(HtmlTextWriterAttribute.Id.ToString(), ClientID);
		writer.WriteAttribute(HtmlTextWriterAttribute.Style.ToString(), "padding-left:8px");
		writer.Write('>'.ToString());
		writer.WriteBeginTag(HtmlTextWriterTag.Table.ToString());
		writer.WriteAttribute(HtmlTextWriterAttribute.Id.ToString(), ClientID);
		writer.WriteAttribute("class", "ms-authoringcontrols");
		writer.Write('>'.ToString());
		Label label = new Label();
		label.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.CookiesAuthControl_ObtainCookieFromUrlLabelText));
		WriteRows(cookieFromUrlRadioButton, label, formsAuthControl, writer);
		Label label2 = new Label();
		label2.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.CookiesAuthControl_SpecifyCookieForCrawlingLabel));
		fileBrowser.Attributes.Add(HtmlTextWriterAttribute.Title.ToString(), label2.Text);
		fileBrowser.Attributes.Add(HtmlTextWriterAttribute.Alt.ToString(), label2.Text);
		WriteRows(cookieFromFileRadioButton, label2, fileBrowser, writer);
		WriteStatusRow(writer);
		Label label3 = new Label();
		label3.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.CookiesAuthControl_ErrorPageLabel));
		WriteRows(new Literal(), label3, errorPageTextBox, writer);
		WriteErrorPageTextBoxErrors(writer);
		writer.WriteEndTag(HtmlTextWriterTag.Table.ToString());
		writer.Write(string.Format(CultureInfo.InvariantCulture, format, new object[2]
		{
			cookieFromUrlRadioButton.ClientID.ToString(),
			label.Text
		}));
		writer.Write(string.Format(CultureInfo.InvariantCulture, format, new object[2]
		{
			cookieFromFileRadioButton.ClientID.ToString(),
			label2.Text
		}));
		writer.WriteEndTag(HtmlTextWriterTag.Span.ToString());
	}

	public string[] GetErrorPageLocations()
	{
		List<string> list = new List<string>();
		if (!string.IsNullOrEmpty(errorPageTextBox.Text))
		{
			list.AddRange(errorPageTextBox.Text.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries));
		}
		return list.ToArray();
	}

	private bool ValidateCookieLength()
	{
		if (!string.IsNullOrEmpty(CookieFromFile))
		{
			return CookieFromFile.Length <= 1024;
		}
		return true;
	}

	private void EnableFileBasedInputs()
	{
		cookieFromFileRadioButton.Checked = true;
		formsAuthControl.Enabled = false;
		fileBrowser.Disabled = false;
		errorPageTextBox.Enabled = true;
	}

	private void DisableFileBasedInputs()
	{
		cookieFromUrlRadioButton.Checked = true;
		formsAuthControl.Enabled = true;
		fileBrowser.Disabled = true;
		errorPageTextBox.Enabled = false;
	}

	private void WriteErrorPageTextBoxErrors(HtmlTextWriter writer)
	{
		Label label = new Label();
		if (cookieFromFileRadioButton.Checked && string.IsNullOrEmpty(errorPageTextBox.Text))
		{
			label.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.CookiesAuthControl_ErrorPageEmptyError));
			label.ForeColor = Color.Red;
		}
		writer.WriteBeginTag(HtmlTextWriterTag.Tr.ToString());
		writer.WriteAttribute(HtmlTextWriterAttribute.Style.ToString(), "padding-top:0px");
		writer.Write('>'.ToString());
		WriteRows(new Literal(), label, null, writer);
		writer.WriteEndTag(HtmlTextWriterTag.Tr.ToString());
	}

	private void SaveCookieFromFile()
	{
		LastModified = DateTime.Now;
		HttpPostedFile postedFile = fileBrowser.PostedFile;
		if (postedFile != null && !string.IsNullOrEmpty(postedFile.FileName))
		{
			Encoding encoding = Encoding.GetEncoding("utf-8");
			StreamReader streamReader = new StreamReader(postedFile.InputStream, encoding);
			StringBuilder stringBuilder = new StringBuilder(10000);
			char[] array = new char[256];
			for (int num = streamReader.Read(array, 0, 256); num > 0; num = streamReader.Read(array, 0, 256))
			{
				string value = new string(array, 0, num);
				stringBuilder.Append(value);
			}
			streamReader.Close();
			CookieFromFile = stringBuilder.ToString();
			HasFileChanges = true;
			errorPageTextBox.Enabled = true;
		}
	}

	private void WriteStatusRow(HtmlTextWriter writer)
	{
		Label label = new Label();
		if (cookieFromFileRadioButton.Checked)
		{
			switch (fileValidity)
			{
			case CookieFromFileValidity.FileAbsentOrEmpty:
				label.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.CookiesAuthControl_FileMissingErrorMessage));
				label.ForeColor = Color.Red;
				break;
			case CookieFromFileValidity.FileTooLong:
				label.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.CookiesAuth_CookieTooLong));
				label.ForeColor = Color.Red;
				break;
			default:
				label.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString(LocStringId.FormsAuthControl_CookiesAuthSuccessStatusMessage), new object[2]
				{
					FormsAuthenticationControl.FormatDate(LastModified),
					FormsAuthenticationControl.FormatTime(LastModified)
				}));
				break;
			}
		}
		WriteRows(new Literal(), label, null, writer);
	}

	private static void WriteRows(Control parent, Control parentLabel, Control child, HtmlTextWriter writer)
	{
		WriteRows(parent, parentLabel, child, writer, "10px");
	}

	private static void WriteRows(Control parent, Control parentLabel, Control child, HtmlTextWriter writer, string parentColumnWidth)
	{
		writer.WriteBeginTag(HtmlTextWriterTag.Tr.ToString());
		writer.Write('>'.ToString());
		writer.WriteBeginTag(HtmlTextWriterTag.Td.ToString());
		writer.WriteAttribute(HtmlTextWriterAttribute.Width.ToString(), parentColumnWidth);
		writer.Write('>'.ToString());
		parent.RenderControl(writer);
		writer.WriteEndTag(HtmlTextWriterTag.Td.ToString());
		writer.WriteBeginTag(HtmlTextWriterTag.Td.ToString());
		writer.Write('>'.ToString());
		parentLabel.RenderControl(writer);
		writer.WriteEndTag(HtmlTextWriterTag.Td.ToString());
		writer.WriteEndTag(HtmlTextWriterTag.Tr.ToString());
		if (child != null)
		{
			writer.WriteBeginTag(HtmlTextWriterTag.Tr.ToString());
			writer.Write('>'.ToString());
			writer.WriteBeginTag(HtmlTextWriterTag.Td.ToString());
			writer.Write('>'.ToString());
			writer.WriteEndTag(HtmlTextWriterTag.Td.ToString());
			writer.WriteBeginTag(HtmlTextWriterTag.Td.ToString());
			writer.Write('>'.ToString());
			if (child is WebControl webControl && parentLabel is Label label)
			{
				webControl.ToolTip = label.Text;
				webControl.Attributes.Add(HtmlTextWriterAttribute.Title.ToString(), label.Text);
				webControl.Attributes.Add(HtmlTextWriterAttribute.Alt.ToString(), label.Text);
			}
			child.RenderControl(writer);
			writer.WriteEndTag(HtmlTextWriterTag.Td.ToString());
			writer.WriteEndTag(HtmlTextWriterTag.Tr.ToString());
		}
	}
}
