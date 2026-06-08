using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Net;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Internal.UI;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class FormsAuthenticationControl : WebControl, IPostBackEventHandler, INamingContainer
{
	private const string FormsAuthenticationProxyPageName = "FormsAuthenticationProxyPage.aspx";

	private const string FormsAuthInfoHiddenFieldName = "__FORMSAUTHINFO";

	private const string FormsAuthInfoViewStateKey = "FormsAuthenticationInformation";

	private const string LastModifiedTimeViewStateKey = "LastModifiedTime";

	private SearchServiceApplication searchApp;

	private SearchServiceApplicationProxy searchAppProxy;

	private NameValueCollection formPrivateInputs;

	private NameValueCollection formPublicInputs;

	private FormsAuthCredentialsValidity formsAuthCredentialsValidity;

	private uint maxCookieLength = uint.MaxValue;

	private bool hasCookies;

	private CookieCollection cookies;

	private string loginPageLocation;

	private string authSubmissionMethod;

	private string authSubmissionPath;

	private bool padLeft;

	private string caption;

	private string buttonText;

	private AuthMode mode;

	protected Literal captionLabel;

	protected TextBox urlTextBox;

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

	public uint MaxCookieLength
	{
		get
		{
			return maxCookieLength;
		}
		set
		{
			maxCookieLength = value;
		}
	}

	public bool HasChanges
	{
		get
		{
			if (ViewState["HasChanges"] != null)
			{
				return (bool)ViewState["HasChanges"];
			}
			return false;
		}
		set
		{
			ViewState.Add("HasChanges", value);
		}
	}

	public NameValueCollection PublicInputs => new NameValueCollection(formPublicInputs);

	public NameValueCollection PrivateInputs => new NameValueCollection(formPrivateInputs);

	public bool HasCookies => hasCookies;

	public bool IsValid
	{
		get
		{
			if (HasCookies)
			{
				return ValidateCookieLength();
			}
			return false;
		}
	}

	public CookieCollection Cookies => cookies;

	public StringCollection CookiesAsStrings
	{
		get
		{
			StringCollection stringCollection = new StringCollection();
			foreach (Cookie cookie in Cookies)
			{
				string format = "{0}={1}";
				stringCollection.Add(string.Format(CultureInfo.InvariantCulture, format, new object[2] { cookie.Name, cookie.Value }));
			}
			return stringCollection;
		}
	}

	public string LoginPageLocation => loginPageLocation;

	public string AuthSubmissionMethod => authSubmissionMethod;

	public string AuthSubmissionPath => authSubmissionPath;

	public SearchServiceApplication SearchApplication
	{
		get
		{
			if ((SPPersistedObject)(object)searchApp == (SPPersistedObject)null)
			{
				searchApp = SearchApplicationAdminPageBase.GetCurrentSearchApplication(Page.Request, cached: false);
			}
			return searchApp;
		}
		set
		{
			searchApp = value;
		}
	}

	public SearchServiceApplicationProxy SearchApplicationProxy
	{
		get
		{
			if ((SPPersistedObject)(object)searchAppProxy == (SPPersistedObject)null)
			{
				searchAppProxy = (SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current);
			}
			return searchAppProxy;
		}
		set
		{
			searchAppProxy = value;
		}
	}

	public bool PadLeft
	{
		get
		{
			return padLeft;
		}
		set
		{
			padLeft = value;
		}
	}

	public string Caption
	{
		get
		{
			return caption;
		}
		set
		{
			caption = value;
		}
	}

	public string ButtonText
	{
		get
		{
			return buttonText;
		}
		set
		{
			buttonText = value;
		}
	}

	public AuthMode Mode
	{
		get
		{
			return mode;
		}
		set
		{
			if (Enum.IsDefined(typeof(AuthMode), value))
			{
				mode = value;
				return;
			}
			throw new InvalidEnumArgumentException("value", (int)value, typeof(AuthMode));
		}
	}

	public FormsAuthenticationControl()
	{
		captionLabel = new Literal();
		urlTextBox = new TextBox();
		mode = AuthMode.Form;
		caption = StringResourceManager.GetString(LocStringId.FormsAuthControl_Caption);
		buttonText = StringResourceManager.GetString(LocStringId.FormsAuthControl_ButtonText);
		ClearState();
	}

	public void Initialize(Uri loginPageUri, string authSubmissionMethod, string authSubmissionPath, NameValueCollection publicInputs, NameValueCollection privateInputs, StringCollection cookies, DateTime lastModified)
	{
		LastModified = lastModified;
		EnsureChildControls();
		formPublicInputs.Clear();
		formPrivateInputs.Clear();
		this.cookies = new CookieCollection();
		this.authSubmissionMethod = authSubmissionMethod;
		this.authSubmissionPath = authSubmissionPath;
		if (loginPageUri != null)
		{
			loginPageLocation = loginPageUri.AbsoluteUri;
		}
		else
		{
			loginPageLocation = string.Empty;
		}
		urlTextBox.Text = loginPageLocation;
		if (publicInputs != null)
		{
			formPublicInputs = new NameValueCollection(publicInputs);
		}
		if (privateInputs != null)
		{
			formPrivateInputs = new NameValueCollection(privateInputs);
		}
		if (cookies != null)
		{
			int num = 0;
			StringEnumerator enumerator = cookies.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					string current = enumerator.Current;
					this.cookies.Add(new Cookie("name" + num++, current));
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
		hasCookies = this.cookies.Count > 0;
		SerializeState();
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		Page.ClientScript.RegisterHiddenField("__FORMSAUTHINFO", string.Empty);
		EnsureChildControls();
		if (!((SPPersistedObjectCollection<SPServiceApplication>)(object)SearchService.Service.SearchApplications).IsEmpty)
		{
			RestoreState();
		}
		if (!IsLocationEquivalent(urlTextBox.Text, loginPageLocation))
		{
			ClearState();
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		formsAuthCredentialsValidity = FormsAuthCredentialsValidity.NoCookies;
		if (hasCookies)
		{
			if (!ValidateCookieLength())
			{
				formsAuthCredentialsValidity = FormsAuthCredentialsValidity.CookieTooLong;
			}
			else
			{
				formsAuthCredentialsValidity = FormsAuthCredentialsValidity.Ok;
			}
		}
		else if (Page.IsPostBack)
		{
			if (string.IsNullOrEmpty(urlTextBox.Text))
			{
				formsAuthCredentialsValidity = FormsAuthCredentialsValidity.UrlMissing;
			}
			else
			{
				formsAuthCredentialsValidity = FormsAuthCredentialsValidity.CouldNotAuthenticate;
			}
		}
		Page.ClientScript.RegisterHiddenField(ID + "_CookieFromUrl_Status", formsAuthCredentialsValidity.ToString(CultureInfo.InvariantCulture));
	}

	private static bool IsLocationEquivalent(string location1, string location2)
	{
		if (string.IsNullOrEmpty(location1) || string.IsNullOrEmpty(location2))
		{
			return false;
		}
		Uri uri = new Uri(location1);
		Uri uri2 = new Uri(location2);
		return uri.ToString().Equals(uri2.ToString(), StringComparison.OrdinalIgnoreCase);
	}

	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		captionLabel.ID = "CAPTIONLABEL";
		Controls.Add(captionLabel);
		urlTextBox.ID = "URLTEXTBOX";
		urlTextBox.Attributes.Add("class", "ms-fileinput");
		Controls.Add(urlTextBox);
		string key = ClientID + "__DIALOGLAUNCHSCRIPTS";
		if (!Page.ClientScript.IsClientScriptBlockRegistered(key))
		{
			string text = string.Empty;
			if ((SPPersistedObject)(object)SearchApplication != (SPPersistedObject)null)
			{
				text = SearchApplicationAdminPageBase.FormatPageUrl(SearchAdminPageBase.CentralAdministrationUrl + "_admin/search/FormsAuthenticationProxyPage.aspx", (IBackupRestore)(object)SearchApplication);
			}
			else if ((SPPersistedObject)(object)SearchApplicationProxy != (SPPersistedObject)null)
			{
				SPUtility.DetermineRedirectUrl("FormsAuthenticationProxyPage.aspx", (SPRedirectFlags)5, HttpContext.Current, "", ref text);
			}
			string script = "\r\n\r\nfunction " + GetPrefixedName("LeftTrim") + "(sString) \r\n{\r\n    while (sString.substring(0,1) == ' ')\r\n    {\r\n        sString = sString.substring(1, sString.length);\r\n    }\r\n    return sString;\r\n}\r\n\r\nfunction " + GetPrefixedName("NormalizeUrl") + "(url)\r\n{\r\n    if (url == null)\r\n    {\r\n        return null;\r\n    }\r\n    else\r\n    {\r\n        var trimmedUrl = " + GetPrefixedName("LeftTrim") + "(url);\r\n        var isUrlOk = trimmedUrl.indexOf('http://');\r\n        if (isUrlOk != 0)\r\n        {\r\n            isUrlOk = trimmedUrl.indexOf('https://');\r\n        }\r\n        \r\n        if (isUrlOk == 0)\r\n        {\r\n            return  trimmedUrl;  \r\n        }\r\n        else\r\n        {\r\n            return null;\r\n        }\r\n    }\r\n}\r\n\r\nfunction " + GetPrefixedName("pdialog") + "(pagename, location)\r\n{\r\n    var callback = function(dialogResult,returnValue)\r\n    {\r\n        if (undefined != returnValue)\r\n        {   \r\n            var returnValueElement = document.getElementById('__FORMSAUTHINFO');\r\n            returnValueElement.value=returnValue;\r\n            " + Page.ClientScript.GetPostBackEventReference(this, string.Empty) + ";\r\n        }\r\n    }\r\n\r\n    var digestValue = document.getElementById('__REQUESTDIGEST').value;\r\n    var args = new Array();\r\n    args[0] = digestValue;\r\n    args[1] = location;\r\n\r\n    var options = {width:720, height:550, scrollbars:'yes'};\r\n    SP.SOD.executeFunc('sp.ui.dialog.js', 'SP.UI.ModalDialog.showModalDialog', function() { SP.UI.ModalDialog.commonModalDialogOpen(pagename, options, callback, args); });\r\n}\r\n\r\nfunction " + GetPrefixedName("DoFormsAuth") + "()\r\n{\r\n    var url = document.getElementById('" + urlTextBox.ClientID + "').value;\r\n    var normalizedUrl = " + GetPrefixedName("NormalizeUrl") + "(url);\r\n    if (normalizedUrl == null)\r\n    {\r\n        alert('" + ScriptEncode(LocStringId.FormsAuthControl_EnterAValidUrl) + "');\r\n    }\r\n    else\r\n    {\r\n        var proxyPageUrl = '" + text + "';" + GetPrefixedName("pdialog") + "(proxyPageUrl, normalizedUrl );\r\n    }\r\n}\r\n\r\nfunction " + GetPrefixedName("EnableFormsAuthUI") + "()\r\n{\r\n    var el = document.getElementById('" + ClientID + "__AuthenticateButton');\r\n    if (el != null)\r\n    {\r\n        el.disabled=false;\r\n    }\r\n    el = document.getElementById('" + urlTextBox.ClientID + "');\r\n    if (el != null)\r\n    {\r\n        el.disabled=false;\r\n    }\r\n}\r\n\r\nfunction " + GetPrefixedName("DisableFormsAuthUI") + "()\r\n{\r\n    var el = document.getElementById('" + ClientID + "__AuthenticateButton');\r\n    if (el != null)\r\n    {\r\n        el.disabled=true;\r\n    }\r\n    el = document.getElementById('" + urlTextBox.ClientID + "');\r\n    if (el != null)\r\n    {\r\n        el.disabled=true;\r\n    }\r\n}\r\n\r\n";
			Page.ClientScript.RegisterClientScriptBlock(Page.GetType(), key, script, addScriptTags: true);
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		EnsureChildControls();
		writer.WriteBeginTag(HtmlTextWriterTag.Span.ToString());
		writer.WriteAttribute(HtmlTextWriterAttribute.Id.ToString(), ClientID);
		if (PadLeft)
		{
			writer.WriteAttribute(HtmlTextWriterAttribute.Style.ToString(), "padding-left:11px");
		}
		else
		{
			writer.WriteAttribute(HtmlTextWriterAttribute.Style.ToString(), "padding-left:0px");
		}
		writer.Write('>'.ToString());
		writer.WriteBeginTag(HtmlTextWriterTag.Table.ToString());
		writer.WriteAttribute(HtmlTextWriterAttribute.Cellpadding.ToString(), "0");
		writer.WriteAttribute(HtmlTextWriterAttribute.Cellspacing.ToString(), "0");
		writer.WriteAttribute(HtmlTextWriterAttribute.Id.ToString(), ClientID);
		writer.Write('>'.ToString());
		WriteControlsRow(writer);
		WriteStatusRow(writer);
		writer.WriteEndTag(HtmlTextWriterTag.Table.ToString());
		writer.WriteEndTag(HtmlTextWriterTag.Span.ToString());
	}

	private bool ValidateCookieLength()
	{
		if (Cookies != null)
		{
			int num = 0;
			foreach (Cookie cookie in Cookies)
			{
				num += cookie.Name.Length;
				num += cookie.Value.Length;
				num++;
				if (num > maxCookieLength)
				{
					return false;
				}
			}
		}
		return true;
	}

	private static string ScriptEncode(string input)
	{
		return SPHttpUtility.EcmaScriptStringLiteralEncode(input);
	}

	private static string ScriptEncode(LocStringId locId)
	{
		return ScriptEncode(StringResourceManager.GetString(locId));
	}

	private void WriteStatusRow(HtmlTextWriter writer)
	{
		if (!Enabled)
		{
			return;
		}
		Label label = new Label();
		switch (formsAuthCredentialsValidity)
		{
		case FormsAuthCredentialsValidity.UrlMissing:
			if (Mode == AuthMode.Cookie)
			{
				label.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.FormsAuthControl_CookiesAuthUrlFieldMissingErrorMessage));
			}
			else
			{
				label.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.FormsAuthControl_FormsAuthUrlFieldMissingErrorMessage));
			}
			label.ForeColor = Color.Red;
			break;
		case FormsAuthCredentialsValidity.CouldNotAuthenticate:
			label.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString(LocStringId.FormsAuthControl_CouldNotAuthenticateStatusMessage), new object[1] { buttonText }));
			label.ForeColor = Color.Red;
			break;
		case FormsAuthCredentialsValidity.CookieTooLong:
			label.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.CookiesAuth_CookieTooLong));
			label.ForeColor = Color.Red;
			break;
		case FormsAuthCredentialsValidity.Ok:
			if (Mode == AuthMode.Cookie)
			{
				label.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString(LocStringId.FormsAuthControl_CookiesAuthSuccessStatusMessage), new object[2]
				{
					FormatDate(LastModified),
					FormatTime(LastModified)
				}));
			}
			else
			{
				label.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString(LocStringId.FormsAuthControl_FormsAuthSuccessStatusMessage), new object[2]
				{
					FormatDate(LastModified),
					FormatTime(LastModified)
				}));
			}
			break;
		}
		writer.WriteBeginTag(HtmlTextWriterTag.Tr.ToString());
		writer.WriteAttribute(HtmlTextWriterAttribute.Style.ToString(), "padding-top:0px");
		writer.Write('>'.ToString());
		if (!string.IsNullOrEmpty(caption))
		{
			WriteControl(new Literal(), writer, null);
		}
		WriteControl(label, writer, "1");
		writer.WriteEndTag(HtmlTextWriterTag.Tr.ToString());
	}

	private void WriteControlsRow(HtmlTextWriter writer)
	{
		writer.WriteBeginTag(HtmlTextWriterTag.Tr.ToString());
		writer.Write('>'.ToString());
		if (!string.IsNullOrEmpty(caption))
		{
			captionLabel.Text = "<nobr>" + SPHttpUtility.HtmlEncode(Caption) + "</nobr>";
			WriteControl(captionLabel, writer, null);
		}
		RenderTextBoxAndButton(writer);
		writer.WriteEndTag(HtmlTextWriterTag.Tr.ToString());
	}

	private void RenderTextBoxAndButton(HtmlTextWriter writer)
	{
		urlTextBox.Columns = 40;
		urlTextBox.Enabled = Enabled;
		writer.WriteBeginTag(HtmlTextWriterTag.Td.ToString());
		writer.WriteAttribute(HtmlTextWriterAttribute.Align.ToString(), "left");
		writer.WriteAttribute(HtmlTextWriterAttribute.Nowrap.ToString(), "nowrap");
		writer.Write('>'.ToString());
		string text = (string.IsNullOrEmpty(ToolTip) ? caption : ToolTip);
		urlTextBox.ToolTip = text;
		urlTextBox.Attributes.Add(HtmlTextWriterAttribute.Alt.ToString(), text);
		urlTextBox.Attributes.Add(HtmlTextWriterAttribute.Title.ToString(), text);
		urlTextBox.RenderControl(writer);
		writer.Write("&nbsp;&nbsp;");
		writer.WriteBeginTag(HtmlTextWriterTag.Input.ToString());
		writer.WriteAttribute(HtmlTextWriterAttribute.Class.ToString(), "ms-fileinput");
		writer.WriteAttribute(HtmlTextWriterAttribute.Type.ToString(), "button");
		writer.WriteAttribute(HtmlTextWriterAttribute.Name.ToString(), ClientID + "__AuthenticateButton");
		writer.WriteAttribute(HtmlTextWriterAttribute.Id.ToString(), ClientID + "__AuthenticateButton");
		writer.WriteAttribute(HtmlTextWriterAttribute.Value.ToString(), ButtonText);
		writer.WriteAttribute(HtmlTextWriterAttribute.Title.ToString(), buttonText);
		writer.WriteAttribute(HtmlTextWriterAttribute.Alt.ToString(), buttonText);
		writer.WriteAttribute(HtmlTextWriterAttribute.Accesskey.ToString(), string.IsNullOrEmpty(AccessKey) ? "N" : AccessKey);
		writer.WriteAttribute(HtmlTextWriterAttribute.Onclick.ToString(), GetPrefixedName("DoFormsAuth();"));
		if (!Enabled)
		{
			writer.WriteAttribute(HtmlTextWriterAttribute.Disabled.ToString(), "true");
		}
		writer.Write('>'.ToString());
		writer.WriteEndTag(HtmlTextWriterTag.Input.ToString());
		writer.Write("<image id='" + ClientID + "_LROIMAGE' src='" + SPContext.Current.Web.Url + "/_layouts/images/loading.gif' style='display:none'></image>");
		writer.WriteEndTag(HtmlTextWriterTag.Td.ToString());
	}

	private static void WriteControl(Control control, HtmlTextWriter writer, string colSpan)
	{
		writer.WriteBeginTag(HtmlTextWriterTag.Td.ToString());
		writer.WriteAttribute(HtmlTextWriterAttribute.Class.ToString(), "ms-authoringcontrols");
		if (!string.IsNullOrEmpty(colSpan))
		{
			writer.WriteAttribute(HtmlTextWriterAttribute.Colspan.ToString(), colSpan);
		}
		writer.Write('>'.ToString());
		control.RenderControl(writer);
		writer.WriteEndTag(HtmlTextWriterTag.Td.ToString());
	}

	internal static string FormatDate(DateTime dateTime)
	{
		return dateTime.ToString("d", CultureInfo.CurrentUICulture);
	}

	internal static string FormatTime(DateTime dateTime)
	{
		return dateTime.ToString("T", CultureInfo.CurrentUICulture);
	}

	public void RaisePostBackEvent(string eventArgument)
	{
		SaveFormsAuthInfo();
		HasChanges = true;
	}

	private void SaveFormsAuthInfo()
	{
		LastModified = DateTime.Now;
		string text = Page.Request.Form["__FORMSAUTHINFO"];
		text = SPHttpUtility.HtmlDecode(text);
		ViewState.Add("FormsAuthenticationInformation", text);
		RestoreState();
	}

	internal void ClearUI()
	{
		urlTextBox.Text = string.Empty;
		HasChanges = true;
		ClearState();
	}

	private void ClearState()
	{
		authSubmissionMethod = null;
		loginPageLocation = null;
		authSubmissionPath = null;
		formPrivateInputs = new NameValueCollection();
		formPublicInputs = new NameValueCollection();
		cookies = new CookieCollection();
		hasCookies = false;
	}

	private void SerializeState()
	{
		string value = SerializeAuthenticationInfo(AuthSubmissionPath, AuthSubmissionMethod, formPublicInputs, formPrivateInputs, Cookies, loginPageLocation);
		ViewState.Add("FormsAuthenticationInformation", value);
	}

	private void RestoreState()
	{
		ClearState();
		string text = ViewState["FormsAuthenticationInformation"] as string;
		AESEncryptionUtility aESEncryptionUtility = null;
		if ((SPPersistedObject)(object)SearchApplication == (SPPersistedObject)null && (SPPersistedObject)(object)SearchApplicationProxy == (SPPersistedObject)null)
		{
			return;
		}
		if (!string.IsNullOrEmpty(text))
		{
			if ((SPPersistedObject)(object)SearchApplication != (SPPersistedObject)null)
			{
				aESEncryptionUtility = new AESEncryptionUtility(SearchApplication);
			}
			else if ((SPPersistedObject)(object)SearchApplicationProxy != (SPPersistedObject)null)
			{
				aESEncryptionUtility = new AESEncryptionUtility(SearchApplicationProxy);
			}
			text = aESEncryptionUtility.Decrypt(text);
			XmlDocument xmlDocument = new XmlDocument();
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.CloseInput = true;
			xmlReaderSettings.XmlResolver = null;
			XmlReaderSettings settings = xmlReaderSettings;
			using (XmlReader reader = XmlReader.Create(new StringReader(text), settings))
			{
				xmlDocument.Load(reader);
			}
			XmlElement documentElement = xmlDocument.DocumentElement;
			loginPageLocation = SPHttpUtility.UrlKeyValueDecode(documentElement.GetAttribute("LOGINPAGEURL"));
			authSubmissionMethod = SPHttpUtility.UrlKeyValueDecode(documentElement.GetAttribute("METHOD"));
			if (string.IsNullOrEmpty(authSubmissionMethod))
			{
				authSubmissionMethod = "GET";
			}
			authSubmissionPath = SPHttpUtility.UrlKeyValueDecode(documentElement.GetAttribute("ACTION"));
			XmlNodeList elementsByTagName = documentElement.GetElementsByTagName("PUBLICINPUT");
			if (elementsByTagName != null)
			{
				foreach (XmlElement item in elementsByTagName)
				{
					string name = SPHttpUtility.UrlKeyValueDecode(item.GetAttribute("NAME"));
					string value = SPHttpUtility.UrlKeyValueDecode(item.GetAttribute("VALUE"));
					formPublicInputs.Add(name, value);
				}
			}
			XmlNodeList elementsByTagName2 = documentElement.GetElementsByTagName("PRIVATEINPUT");
			if (elementsByTagName2 != null)
			{
				foreach (XmlElement item2 in elementsByTagName2)
				{
					string name2 = SPHttpUtility.UrlKeyValueDecode(item2.GetAttribute("NAME"));
					string value2 = SPHttpUtility.UrlKeyValueDecode(item2.GetAttribute("VALUE"));
					formPrivateInputs.Add(name2, value2);
				}
			}
			XmlNodeList elementsByTagName3 = documentElement.GetElementsByTagName("COOKIE");
			if (elementsByTagName3 != null)
			{
				foreach (XmlElement item3 in elementsByTagName3)
				{
					string name3 = SPHttpUtility.UrlKeyValueDecode(item3.GetAttribute("NAME"));
					string value3 = SPHttpUtility.UrlKeyValueDecode(item3.GetAttribute("VALUE"));
					string path = SPHttpUtility.UrlKeyValueDecode(item3.GetAttribute("PATH"));
					string domain = SPHttpUtility.UrlKeyValueDecode(item3.GetAttribute("DOMAIN"));
					cookies.Add(new Cookie(name3, value3, path, domain));
				}
			}
		}
		hasCookies = cookies.Count > 0;
	}

	internal static string GetFormInputName(string inputName, out bool isPrivate)
	{
		isPrivate = false;
		if (!string.IsNullOrEmpty(inputName))
		{
			string text = SPHttpUtility.UrlKeyValueDecode(inputName);
			if (text.StartsWith("SCRAPPED_PUBLIC_", StringComparison.Ordinal))
			{
				return text.Substring("SCRAPPED_PUBLIC_".Length);
			}
			if (text.StartsWith("SCRAPPED_PRIVATE_", StringComparison.Ordinal))
			{
				isPrivate = true;
				return text.Substring("SCRAPPED_PRIVATE_".Length);
			}
		}
		return null;
	}

	internal string SerializeAuthenticationInfo(string formAction, string formMethod, NameValueCollection publicInputs, NameValueCollection privateInputs, CookieCollection cookies, string loginPage)
	{
		AESEncryptionUtility aESEncryptionUtility = null;
		if ((SPPersistedObject)(object)SearchApplication != (SPPersistedObject)null)
		{
			aESEncryptionUtility = new AESEncryptionUtility(SearchApplication);
		}
		else
		{
			if (!((SPPersistedObject)(object)SearchApplicationProxy != (SPPersistedObject)null))
			{
				return string.Empty;
			}
			aESEncryptionUtility = new AESEncryptionUtility(SearchApplicationProxy);
		}
		return SerializeAuthenticationInfo(aESEncryptionUtility, formAction, formMethod, publicInputs, privateInputs, cookies, loginPage);
	}

	internal static string SerializeAuthenticationInfo(AESEncryptionUtility encryptionUtil, string formAction, string formMethod, NameValueCollection publicInputs, NameValueCollection privateInputs, CookieCollection cookies, string loginPage)
	{
		XmlDocument xmlDocument = new XmlDocument();
		XmlElement xmlElement = xmlDocument.CreateElement("FORM");
		xmlDocument.AppendChild(xmlElement);
		if (!string.IsNullOrEmpty(loginPage))
		{
			WriteAttributeString("LOGINPAGEURL", loginPage, xmlElement);
		}
		if (!string.IsNullOrEmpty(formMethod))
		{
			WriteAttributeString("METHOD", formMethod, xmlElement);
		}
		if (!string.IsNullOrEmpty(formAction))
		{
			WriteAttributeString("ACTION", formAction, xmlElement);
		}
		XmlElement xmlElement2 = xmlDocument.CreateElement("INPUTS");
		xmlElement.AppendChild(xmlElement2);
		if (publicInputs != null)
		{
			for (int i = 0; i < publicInputs.Count; i++)
			{
				string attrValue = publicInputs.AllKeys[i];
				XmlElement xmlElement3 = xmlDocument.CreateElement("PUBLICINPUT");
				xmlElement2.AppendChild(xmlElement3);
				WriteAttributeString("NAME", attrValue, xmlElement3);
				WriteAttributeString("VALUE", publicInputs[i], xmlElement3);
			}
		}
		if (privateInputs != null)
		{
			for (int j = 0; j < privateInputs.Count; j++)
			{
				string attrValue2 = privateInputs.AllKeys[j];
				XmlElement xmlElement4 = xmlDocument.CreateElement("PRIVATEINPUT");
				xmlElement2.AppendChild(xmlElement4);
				WriteAttributeString("NAME", attrValue2, xmlElement4);
				WriteAttributeString("VALUE", privateInputs[j], xmlElement4);
			}
		}
		if (cookies != null)
		{
			XmlElement xmlElement5 = xmlDocument.CreateElement("COOKIES");
			xmlElement.AppendChild(xmlElement5);
			foreach (Cookie cookie in cookies)
			{
				XmlElement xmlElement6 = xmlDocument.CreateElement("COOKIE");
				xmlElement5.AppendChild(xmlElement6);
				WriteAttributeString("NAME", cookie.Name, xmlElement6);
				WriteAttributeString("VALUE", cookie.Value, xmlElement6);
				WriteAttributeString("PATH", cookie.Path, xmlElement6);
				WriteAttributeString("DOMAIN", cookie.Domain, xmlElement6);
			}
		}
		return encryptionUtil.Encrypt(xmlDocument.OuterXml);
	}

	internal static string SerializeAuthenticationInfo(SearchServiceApplication ssa, string formAction, string formMethod, NameValueCollection formInputs, CookieCollection cookies, string loginPage)
	{
		AESEncryptionUtility encryptionUtil = new AESEncryptionUtility(ssa);
		return SerializeAuthenticationInfo(encryptionUtil, formAction, formMethod, formInputs, cookies, loginPage);
	}

	internal static string SerializeAuthenticationInfo(SearchServiceApplicationProxy ssaProxy, string formAction, string formMethod, NameValueCollection formInputs, CookieCollection cookies, string loginPage)
	{
		AESEncryptionUtility encryptionUtil = new AESEncryptionUtility(ssaProxy);
		return SerializeAuthenticationInfo(encryptionUtil, formAction, formMethod, formInputs, cookies, loginPage);
	}

	internal static string SerializeAuthenticationInfo(AESEncryptionUtility encryptionUtil, string formAction, string formMethod, NameValueCollection formInputs, CookieCollection cookies, string loginPage)
	{
		NameValueCollection nameValueCollection = new NameValueCollection();
		NameValueCollection nameValueCollection2 = new NameValueCollection();
		for (int i = 0; i < formInputs.Count; i++)
		{
			string inputName = formInputs.AllKeys[i];
			bool isPrivate;
			string formInputName = GetFormInputName(inputName, out isPrivate);
			if (!string.IsNullOrEmpty(formInputName))
			{
				if (isPrivate)
				{
					nameValueCollection2.Add(formInputName, formInputs[i]);
				}
				else
				{
					nameValueCollection.Add(formInputName, formInputs[i]);
				}
			}
		}
		return SerializeAuthenticationInfo(encryptionUtil, formAction, formMethod, nameValueCollection, nameValueCollection2, cookies, loginPage);
	}

	private static void WriteAttributeString(string attrName, string attrValue, XmlElement elem)
	{
		elem.SetAttribute(SPHttpUtility.UrlKeyValueEncode(attrName), SPHttpUtility.UrlKeyValueEncode(attrValue));
	}

	private string GetPrefixedName(string name)
	{
		return ClientID + "_" + name;
	}

	internal string GetEnableUIScriptReference()
	{
		return GetPrefixedName("EnableFormsAuthUI();");
	}

	internal string GetDisableUIScriptReference()
	{
		return GetPrefixedName("DisableFormsAuthUI();");
	}
}
