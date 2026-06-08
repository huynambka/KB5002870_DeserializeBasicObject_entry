using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Xml.Xsl;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class BaseXsltDataWebPart : WebPart
{
	internal class FormUrlCollection
	{
		internal string DisplayFormUrl { get; private set; }

		internal string DisplayFormUrl_HtmlUrlAttributeEncoded { get; private set; }

		internal string EditFormUrl { get; private set; }

		internal string NewFormUrl { get; private set; }

		internal string NewFormUrl_Encoded { get; private set; }

		internal FormUrlCollection(string prefix, string suffix, string listName, string rootFolder)
		{
			DisplayFormUrl = SPHttpUtility.UrlPathEncodeEx(prefix + "4&ListId=" + SPEncode.UrlEncode(listName), allowHashParameter: true);
			DisplayFormUrl_HtmlUrlAttributeEncoded = SPHttpUtility.HtmlUrlAttributeEncode(DisplayFormUrl);
			EditFormUrl = SPHttpUtility.UrlPathEncodeEx(prefix + "6&ListId=" + SPEncode.UrlEncode(listName), allowHashParameter: true);
			NewFormUrl = SPHttpUtility.UrlPathEncodeEx(prefix + "8&ListId=" + SPEncode.UrlEncode(listName) + suffix, allowHashParameter: true);
			NewFormUrl_Encoded = prefix + "8&ListId=" + SPEncode.UrlEncode(listName) + "&RootFolder=" + SPEncode.UrlEncode(rootFolder);
		}
	}

	internal const string _previousNameValuesFromClickParameter = "PreviousNameValuesFromClick";

	internal const string _previousConnectionNameFromClickParameter = "PreviousConnectionNameFromClick";

	internal static readonly string mapToIconUrl = "\\docicon.xml";

	private string _strMapPath;

	protected internal string _pagePath;

	internal string _listName;

	internal SPViewFlags _viewflags;

	internal string _displayname;

	internal string _default;

	internal Hashtable _receivedConsumers = new Hashtable();

	internal NameValueCollection _userEmails;

	internal NameValueCollection _userLogins;

	internal NameValueCollection _userIDs;

	internal PageContentManager _pageContentManager;

	private NameValueCollection _formUrl;

	private FormUrlCollection m_formUrls;

	private static readonly Guid EncodePathKillSwitch = new Guid("E9218113-D255-417D-9E3E-0411D88B13CB");

	public abstract bool IsPrivilegedUser { get; }

	internal abstract SPList SPList { get; set; }

	protected virtual SPView ContextView => null;

	[Browsable(false)]
	[DefaultValue(null)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[WebPartStorage(Storage.None)]
	internal string StrMapPath
	{
		[RegistryPermission(SecurityAction.Assert, Read = "HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\15.0")]
		get
		{
			int desiredPathVersion = ((SPList != null) ? SPList.ParentWeb.Site.CompatibilityLevel : SPUtility.ContextCompatibilityLevel);
			if (_strMapPath == null)
			{
				_strMapPath = SPUtility.GetVersionedGenericSetupPath("template\\xml", desiredPathVersion) + mapToIconUrl;
			}
			return _strMapPath;
		}
	}

	internal string ListRootFolder
	{
		get
		{
			if (SPList != null)
			{
				return SPResourcePath.GetDecodedUrlOrDefault(SPList.RootFolder.Path);
			}
			return string.Empty;
		}
	}

	[Browsable(false)]
	[DefaultValue(null)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[WebPartStorage(Storage.None)]
	internal NameValueCollection FormUrl
	{
		get
		{
			if (_formUrl == null)
			{
				_formUrl = new NameValueCollection();
			}
			return _formUrl;
		}
		set
		{
			_formUrl = value;
		}
	}

	[Browsable(false)]
	[DefaultValue(null)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[WebPartStorage(Storage.None)]
	internal NameValueCollection UserIDs
	{
		get
		{
			if (_userIDs == null)
			{
				InitializeUserTable();
			}
			return _userIDs;
		}
	}

	[Browsable(false)]
	[DefaultValue(null)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[WebPartStorage(Storage.None)]
	internal NameValueCollection UserEmails
	{
		get
		{
			if (_userEmails == null)
			{
				InitializeUserTable();
			}
			return _userEmails;
		}
	}

	[Browsable(false)]
	[DefaultValue(null)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[WebPartStorage(Storage.None)]
	internal NameValueCollection UserLogins
	{
		get
		{
			if (_userLogins == null)
			{
				InitializeUserTable();
			}
			return _userLogins;
		}
	}

	public virtual bool IsGhosted => false;

	internal string ViewForContextInfo
	{
		get
		{
			if (ContextView != null)
			{
				return "{" + ContextView.ID.ToString().ToUpperInvariant() + "}";
			}
			if (base.StorageKey.Equals(Guid.Empty))
			{
				if (ID != null)
				{
					return "{" + ID.ToString().ToUpperInvariant() + "}";
				}
				return string.Empty;
			}
			return "{" + base.StorageKey.ToString().ToUpperInvariant() + "}";
		}
	}

	internal string ViewTitleForContextInfo
	{
		get
		{
			if (ContextView != null)
			{
				return ContextView.Title;
			}
			return string.Empty;
		}
	}

	internal string ListUrlDirForContextInfo
	{
		get
		{
			string text = base.Web.ServerRelativeUrl.TrimEnd('/');
			string listRootFolder = ListRootFolder;
			if (!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(EncodePathKillSwitch, "03/10/2017", "Use SPResourcePath", SPResourcePathFlight.FlightId.SupportPoundHash2) && this is XsltListViewWebPart)
			{
				return SPHttpUtility.UrlPathEncode(text + "/" + listRootFolder, allowHashParameter: false);
			}
			return SPEncode.UrlEncodeAsUrl(text + "/" + listRootFolder);
		}
	}

	private SPWeb CurrentWeb
	{
		get
		{
			if (SPList != null && SPList.ParentWeb != null)
			{
				return SPList.ParentWeb;
			}
			return base.Web;
		}
	}

	internal string HttpPathForContextInfo => SPHttpUtility.UrlPathEncodeEx(CurrentWeb.Url + "/_vti_bin/owssvr.dll?CS=65001", allowHashParameter: true);

	internal string HttpRootForContextInfo => SPHttpUtility.UrlPathEncodeEx(CurrentWeb.Url, allowHashParameter: true);

	internal string ImagesPathForContextInfo => SPUtility.GetWebLayoutsFolder(base.Web) + "images/";

	internal FormUrlCollection FormUrls
	{
		get
		{
			if (this is XsltListViewWebPart xsltListViewWebPart && m_formUrls == null)
			{
				string listItemDisplayFormPrefix = SPUtility.GetListItemDisplayFormPrefix(CurrentWeb);
				string suffix = "&RootFolder=" + xsltListViewWebPart.RootFolder;
				m_formUrls = new FormUrlCollection(listItemDisplayFormPrefix, suffix, _listName, xsltListViewWebPart.RootFolder);
			}
			return m_formUrls;
		}
	}

	internal abstract void RecordNameValuesFromClick(string nameValuesString);

	internal bool IsGuid(string szGuid)
	{
		bool result = false;
		if (szGuid.Length != 38)
		{
			return result;
		}
		string[] array = szGuid.Split(new char[1] { '-' }, 5);
		if (array.Length != 5)
		{
			return result;
		}
		if (array[0] == null || array[1] == null || array[2] == null || array[3] == null || array[4] == null)
		{
			return result;
		}
		if (!array[0].StartsWith("{"))
		{
			return result;
		}
		if (!array[4].EndsWith("}"))
		{
			return result;
		}
		if (array[0].Length != 9 || array[1].Length != 4 || array[2].Length != 4 || array[3].Length != 4 || array[4].Length != 13)
		{
			return result;
		}
		return true;
	}

	public bool ShouldSerializeViewFlag()
	{
		return _viewflags != SPViewFlags.Unknown;
	}

	public bool ShouldSerializeDisplayName()
	{
		if (_displayname != null)
		{
			return _displayname.Length != 0;
		}
		return false;
	}

	public bool ShouldSerializeDefault()
	{
		if (_default != null)
		{
			return _default.Length != 0;
		}
		return false;
	}

	public bool ShouldSerializeListName()
	{
		if (_listName != null)
		{
			return base.SerializeAll;
		}
		return false;
	}

	internal virtual bool IsMondoCAMLWebPart()
	{
		if (_viewflags != SPViewFlags.Unknown)
		{
			return SPViewFlags.None != _viewflags;
		}
		return false;
	}

	internal void InitializeUserTable()
	{
		if (base.Web == null)
		{
			return;
		}
		_userIDs = new NameValueCollection();
		_userEmails = new NameValueCollection();
		_userLogins = new NameValueCollection();
		if (SPUtilityInternal.IsUserAuthenticated)
		{
			SPUserCollection allUsers = base.Web.AllUsers;
			int count = allUsers.Count;
			for (int i = 0; i < count; i++)
			{
				SPUser sPUser = allUsers[i];
				_userIDs[sPUser.Name] = sPUser.ID.ToString(CultureInfo.InvariantCulture);
				_userEmails[sPUser.Name] = sPUser.Email;
				_userLogins[sPUser.Name] = sPUser.LoginName;
			}
		}
	}

	private bool AreConsumerNameValuesRead(string consumersIds)
	{
		if (consumersIds.Length == 0)
		{
			return false;
		}
		string[] array = consumersIds.Split('#');
		if (array.Length == 0)
		{
			return false;
		}
		for (int i = 0; i < array.Length; i++)
		{
			if (_receivedConsumers.Contains(array[i]))
			{
				return true;
			}
			_receivedConsumers[array[i]] = array[i];
		}
		return false;
	}

	internal string RecordConnectCommand(string commandExpr, bool save)
	{
		string[] array = commandExpr.Split('*');
		if (array.Length != 2)
		{
			return string.Empty;
		}
		if (!AreConsumerNameValuesRead(array[0]))
		{
			if (save)
			{
				InvalidateConnecteeViewState(null);
				ViewState["PreviousConnectionNameFromClick"] = array[0];
				ViewState["PreviousNameValuesFromClick"] = array[1];
			}
			RecordNameValuesFromClick(array[1]);
		}
		return array[0];
	}

	protected virtual void InvalidateConnecteeViewState(Hashtable mapAlreadySeen)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected internal override bool RequiresWebPartClientScript()
	{
		return false;
	}

	public virtual void AddDataBinding(string op, string controlId, string propertyName, string eventName, string keyField, string keyValue, string dataField)
	{
	}

	internal void ResolveMondoCAMLParamValues(XsltArgumentList argList, BaseDdwRuntime runtime)
	{
		XsltListViewWebPart xsltListViewWebPart = this as XsltListViewWebPart;
		string listRootFolder = ListRootFolder;
		if (xsltListViewWebPart == null)
		{
			runtime.SetVar(runtime.Filter, string.Empty);
			runtime.SetVar(runtime.RootFolder, listRootFolder);
			runtime.SetVar(runtime.WPQ, "WPQ1");
			runtime.SetVar(runtime.FreeForm, "FALSE");
		}
		if (base.Web == null)
		{
			return;
		}
		if (base.Web.Site != null)
		{
			string text = SPResourcePath.GetDecodedUrlOrDefault(base.Web.Site.ServerRelativePath);
			if (text == "/")
			{
				text = string.Empty;
			}
			string url = base.Web.Site.Url;
			int length = url.Length - text.Length;
			string urlToEncode = url.Substring(0, length);
			argList.AddParam("HttpHost", string.Empty, SPHttpUtility.UrlPathEncodeEx(urlToEncode, allowHashParameter: true));
			argList.AddParam("RootSiteUrl", string.Empty, SPHttpUtility.UrlPathEncodeEx(url, allowHashParameter: true));
		}
		else
		{
			Uri uri = new Uri(base.Web.Url);
			string urlToEncode2 = uri.Scheme + "://" + uri.Host;
			argList.AddParam("HttpHost", string.Empty, SPHttpUtility.UrlPathEncodeEx(urlToEncode2, allowHashParameter: true));
			argList.AddParam("RootSiteUrl", string.Empty, SPHttpUtility.UrlPathEncodeEx("http://norootaccess", allowHashParameter: true));
		}
		if (IsMondoCAMLWebPart() && SPUtilityInternal.IsUserAuthenticated && base.Web.CurrentUser != null)
		{
			argList.AddParam("Userid", string.Empty, base.Web.CurrentUser.ID);
		}
		argList.AddParam("WebTitle", string.Empty, SPHttpUtility.EcmaScriptStringLiteralEncode(base.Web.Title));
		if (SPList != null)
		{
			argList.AddParam("ListTitle", string.Empty, SPHttpUtility.EcmaScriptStringLiteralEncode(SPList.Title));
		}
		argList.AddParam("Language", string.Empty, base.Web.Language);
		argList.AddParam("ImagesPath", string.Empty, ImagesPathForContextInfo);
		argList.AddParam("HttpPath", string.Empty, HttpPathForContextInfo);
		argList.AddParam("HttpVDir", string.Empty, HttpRootForContextInfo);
		argList.AddParam("HttpVDirUniEncoded", string.Empty, SPHttpUtility.UrlPathEncodeEx(CurrentWeb.Url, allowHashParameter: true, encodeUnicodeCharacters: true));
		string text2 = SPHttpUtility.EcmaScriptStringLiteralEncode(HttpRootForContextInfo);
		argList.AddParam("HttpVDirScriptEncoded", string.Empty, text2);
		string parameter = text2;
		argList.AddParam("HttpVDirScriptEncoded2", string.Empty, parameter);
		argList.AddParam("PageUrl", string.Empty, SPEncode.UrlEncodeAsUrl(base.Web.DefaultUrl));
		if (base.Qualifier != null)
		{
			argList.AddParam(runtime.WPQ, string.Empty, base.Qualifier);
		}
		if (!base.IsDesignTime)
		{
			bool flag = xsltListViewWebPart != null && SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(EncodePathKillSwitch, "03/10/2017", "Use SPResourcePath", SPResourcePathFlight.FlightId.SupportPoundHash2);
			if (_pagePath != null)
			{
				if (flag)
				{
					argList.AddParam("PagePath", string.Empty, SPHttpUtility.UrlPathEncode(_pagePath, allowHashParameter: false));
				}
				else
				{
					argList.AddParam("PagePath", string.Empty, SPEncode.UrlEncodeAsUrl(_pagePath));
				}
			}
			else if (Page != null)
			{
				string text3;
				if (SPContext.Current != null && SPContext.Current.HasRemoteContext)
				{
					text3 = SPAlternateUrl.ContextUri.GetLeftPart(UriPartial.Path);
				}
				else
				{
					text3 = Page.Request.Path;
					if (text3.StartsWith("/_layouts/", StringComparison.OrdinalIgnoreCase))
					{
						text3 = SPUtility.ConcatUrls(base.Web.ServerRelativeUrl, text3);
					}
				}
				if (flag)
				{
					argList.AddParam("PagePath", string.Empty, SPHttpUtility.UrlPathEncode(text3, allowHashParameter: false));
				}
				else
				{
					argList.AddParam("PagePath", string.Empty, SPEncode.UrlEncodeAsUrl(text3));
				}
			}
			argList.AddParam("PresenceEnabled", string.Empty, base.Web.EffectivePresenceEnabled ? "1" : "0");
		}
		argList.AddParam("Project", string.Empty, listRootFolder);
		if (!string.IsNullOrEmpty(ViewTitleForContextInfo))
		{
			argList.AddParam("ViewTitle", string.Empty, SPHttpUtility.EcmaScriptStringLiteralEncode(ViewTitleForContextInfo));
		}
		if (!string.IsNullOrEmpty(ViewForContextInfo))
		{
			argList.AddParam("View", string.Empty, ViewForContextInfo);
		}
		if (SPList is SPDocumentLibrary && xsltListViewWebPart == null)
		{
			SPDocumentLibrary sPDocumentLibrary = (SPDocumentLibrary)SPList;
			argList.AddParam("ListProperty_TemplateUrl", string.Empty, base.Web.Url + "/" + sPDocumentLibrary.DocumentTemplateUrl);
		}
		if (SPList != null)
		{
			string text4 = base.Web.ServerRelativeUrl.TrimEnd('/');
			argList.AddParam("ListUrlDir", string.Empty, ListUrlDirForContextInfo);
			if (xsltListViewWebPart == null)
			{
				argList.AddParam("ListUrlDir_FALSE", string.Empty, text4 + "/" + listRootFolder);
				argList.AddParam("ListUrlDir_TRUE", string.Empty, listRootFolder);
			}
			else
			{
				argList.AddParam("ServerRelativeUrl", string.Empty, text4);
			}
			argList.AddParam("List", string.Empty, SPList.InternalName);
			if (xsltListViewWebPart != null)
			{
				argList.AddParam("FORM_DISPLAY", string.Empty, FormUrls.DisplayFormUrl);
				argList.AddParam("FORM_DISPLAY_HTMLURLATTRIBUTEENCODED", string.Empty, FormUrls.DisplayFormUrl_HtmlUrlAttributeEncoded);
				argList.AddParam("FORM_EDIT", string.Empty, FormUrls.EditFormUrl);
				argList.AddParam("FORM_EDIT_SCRIPT_ENCODE", string.Empty, SPHttpUtility.EcmaScriptStringLiteralEncode(FormUrls.EditFormUrl));
				argList.AddParam("FORM_NEW", string.Empty, FormUrls.NewFormUrl);
				argList.AddParam("ENCODED_FORM_NEW", string.Empty, FormUrls.NewFormUrl_Encoded);
			}
			else if (FormUrl != null)
			{
				argList.AddParam("URL_New", string.Empty, SPHttpUtility.UrlPathEncodeEx(base.Web.Url + "/" + FormUrl["newform"], allowHashParameter: true));
				argList.AddParam("URL_NEW", string.Empty, SPHttpUtility.UrlPathEncodeEx(base.Web.Url + "/" + FormUrl["newform"], allowHashParameter: true));
				argList.AddParam("URL_Edit", string.Empty, SPHttpUtility.UrlPathEncodeEx(base.Web.Url + "/" + FormUrl["editform"], allowHashParameter: true));
				argList.AddParam("URL_EDIT", string.Empty, SPHttpUtility.UrlPathEncodeEx(base.Web.Url + "/" + FormUrl["editform"], allowHashParameter: true));
				argList.AddParam("URL_Display", string.Empty, SPHttpUtility.UrlPathEncodeEx(base.Web.Url + "/" + FormUrl["displayform"], allowHashParameter: true));
				argList.AddParam("URL_DISPLAY", string.Empty, SPHttpUtility.UrlPathEncodeEx(base.Web.Url + "/" + FormUrl["displayform"], allowHashParameter: true));
			}
		}
		RegisterPageManager(argList);
	}

	internal void RegisterPageManager(XsltArgumentList argList)
	{
		if (_pageContentManager == null)
		{
			_pageContentManager = new PageContentManager(this);
		}
		if (argList != null)
		{
			argList.RemoveExtensionObject("urn:PageContentManager");
			argList.AddExtensionObject("urn:PageContentManager", _pageContentManager);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		base.Render(output);
		if (_pageContentManager != null)
		{
			_pageContentManager.Flush(ID);
		}
	}
}
