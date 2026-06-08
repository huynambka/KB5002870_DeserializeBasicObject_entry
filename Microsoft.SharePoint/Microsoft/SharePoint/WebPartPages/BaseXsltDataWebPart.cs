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

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D1D RID: 11549
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class BaseXsltDataWebPart : WebPart
	{
		// Token: 0x170091A5 RID: 37285
		// (get) Token: 0x0601BF19 RID: 114457
		public abstract bool IsPrivilegedUser { get; }

		// Token: 0x170091A6 RID: 37286
		// (get) Token: 0x0601BF1A RID: 114458
		// (set) Token: 0x0601BF1B RID: 114459
		internal abstract SPList SPList { get; set; }

		// Token: 0x170091A7 RID: 37287
		// (get) Token: 0x0601BF1C RID: 114460 RVA: 0x0097E52D File Offset: 0x0097C72D
		protected virtual SPView ContextView
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0601BF1D RID: 114461
		internal abstract void RecordNameValuesFromClick(string nameValuesString);

		// Token: 0x0601BF1E RID: 114462 RVA: 0x0097E530 File Offset: 0x0097C730
		internal bool IsGuid(string szGuid)
		{
			bool flag = false;
			if (szGuid.Length != 38)
			{
				return flag;
			}
			string[] array = szGuid.Split(new char[] { '-' }, 5);
			if (array.Length != 5)
			{
				return flag;
			}
			if (array[0] == null || array[1] == null || array[2] == null || array[3] == null || array[4] == null)
			{
				return flag;
			}
			if (!array[0].StartsWith("{"))
			{
				return flag;
			}
			if (!array[4].EndsWith("}"))
			{
				return flag;
			}
			return (array[0].Length == 9 && array[1].Length == 4 && array[2].Length == 4 && array[3].Length == 4 && array[4].Length == 13) || flag;
		}

		// Token: 0x170091A8 RID: 37288
		// (get) Token: 0x0601BF1F RID: 114463 RVA: 0x0097E5E4 File Offset: 0x0097C7E4
		[WebPartStorage(Storage.None)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[DefaultValue(null)]
		internal string StrMapPath
		{
			[RegistryPermission(SecurityAction.Assert, Read = "HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\15.0")]
			get
			{
				int num = ((this.SPList != null) ? this.SPList.ParentWeb.Site.CompatibilityLevel : SPUtility.ContextCompatibilityLevel);
				if (this._strMapPath == null)
				{
					this._strMapPath = SPUtility.GetVersionedGenericSetupPath("template\\xml", num) + BaseXsltDataWebPart.mapToIconUrl;
				}
				return this._strMapPath;
			}
		}

		// Token: 0x170091A9 RID: 37289
		// (get) Token: 0x0601BF20 RID: 114464 RVA: 0x0097E63F File Offset: 0x0097C83F
		internal string ListRootFolder
		{
			get
			{
				if (this.SPList != null)
				{
					return SPResourcePath.GetDecodedUrlOrDefault(this.SPList.RootFolder.Path);
				}
				return string.Empty;
			}
		}

		// Token: 0x170091AA RID: 37290
		// (get) Token: 0x0601BF21 RID: 114465 RVA: 0x0097E664 File Offset: 0x0097C864
		// (set) Token: 0x0601BF22 RID: 114466 RVA: 0x0097E67F File Offset: 0x0097C87F
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		[WebPartStorage(Storage.None)]
		[DefaultValue(null)]
		internal NameValueCollection FormUrl
		{
			get
			{
				if (this._formUrl == null)
				{
					this._formUrl = new NameValueCollection();
				}
				return this._formUrl;
			}
			set
			{
				this._formUrl = value;
			}
		}

		// Token: 0x170091AB RID: 37291
		// (get) Token: 0x0601BF23 RID: 114467 RVA: 0x0097E688 File Offset: 0x0097C888
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		[WebPartStorage(Storage.None)]
		internal NameValueCollection UserIDs
		{
			get
			{
				if (this._userIDs == null)
				{
					this.InitializeUserTable();
				}
				return this._userIDs;
			}
		}

		// Token: 0x170091AC RID: 37292
		// (get) Token: 0x0601BF24 RID: 114468 RVA: 0x0097E69E File Offset: 0x0097C89E
		[DefaultValue(null)]
		[WebPartStorage(Storage.None)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		internal NameValueCollection UserEmails
		{
			get
			{
				if (this._userEmails == null)
				{
					this.InitializeUserTable();
				}
				return this._userEmails;
			}
		}

		// Token: 0x170091AD RID: 37293
		// (get) Token: 0x0601BF25 RID: 114469 RVA: 0x0097E6B4 File Offset: 0x0097C8B4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		[DefaultValue(null)]
		[WebPartStorage(Storage.None)]
		internal NameValueCollection UserLogins
		{
			get
			{
				if (this._userLogins == null)
				{
					this.InitializeUserTable();
				}
				return this._userLogins;
			}
		}

		// Token: 0x0601BF26 RID: 114470 RVA: 0x0097E6CA File Offset: 0x0097C8CA
		public bool ShouldSerializeViewFlag()
		{
			return this._viewflags != (SPViewFlags)((ulong)int.MinValue);
		}

		// Token: 0x0601BF27 RID: 114471 RVA: 0x0097E6DD File Offset: 0x0097C8DD
		public bool ShouldSerializeDisplayName()
		{
			return this._displayname != null && this._displayname.Length != 0;
		}

		// Token: 0x0601BF28 RID: 114472 RVA: 0x0097E6FA File Offset: 0x0097C8FA
		public bool ShouldSerializeDefault()
		{
			return this._default != null && this._default.Length != 0;
		}

		// Token: 0x0601BF29 RID: 114473 RVA: 0x0097E717 File Offset: 0x0097C917
		public bool ShouldSerializeListName()
		{
			return this._listName != null && base.SerializeAll;
		}

		// Token: 0x0601BF2A RID: 114474 RVA: 0x0097E729 File Offset: 0x0097C929
		internal virtual bool IsMondoCAMLWebPart()
		{
			return this._viewflags != (SPViewFlags)((ulong)int.MinValue) && SPViewFlags.None != this._viewflags;
		}

		// Token: 0x0601BF2B RID: 114475 RVA: 0x0097E748 File Offset: 0x0097C948
		internal void InitializeUserTable()
		{
			if (base.Web == null)
			{
				return;
			}
			this._userIDs = new NameValueCollection();
			this._userEmails = new NameValueCollection();
			this._userLogins = new NameValueCollection();
			if (!SPUtilityInternal.IsUserAuthenticated)
			{
				return;
			}
			SPUserCollection allUsers = base.Web.AllUsers;
			int count = allUsers.Count;
			for (int i = 0; i < count; i++)
			{
				SPUser spuser = allUsers[i];
				this._userIDs[spuser.Name] = spuser.ID.ToString(CultureInfo.InvariantCulture);
				this._userEmails[spuser.Name] = spuser.Email;
				this._userLogins[spuser.Name] = spuser.LoginName;
			}
		}

		// Token: 0x0601BF2C RID: 114476 RVA: 0x0097E804 File Offset: 0x0097CA04
		private bool AreConsumerNameValuesRead(string consumersIds)
		{
			if (consumersIds.Length == 0)
			{
				return false;
			}
			string[] array = consumersIds.Split(new char[] { '#' });
			if (array.Length == 0)
			{
				return false;
			}
			for (int i = 0; i < array.Length; i++)
			{
				if (this._receivedConsumers.Contains(array[i]))
				{
					return true;
				}
				this._receivedConsumers[array[i]] = array[i];
			}
			return false;
		}

		// Token: 0x0601BF2D RID: 114477 RVA: 0x0097E868 File Offset: 0x0097CA68
		internal string RecordConnectCommand(string commandExpr, bool save)
		{
			string[] array = commandExpr.Split(new char[] { '*' });
			if (array.Length != 2)
			{
				return string.Empty;
			}
			if (!this.AreConsumerNameValuesRead(array[0]))
			{
				if (save)
				{
					this.InvalidateConnecteeViewState(null);
					this.ViewState["PreviousConnectionNameFromClick"] = array[0];
					this.ViewState["PreviousNameValuesFromClick"] = array[1];
				}
				this.RecordNameValuesFromClick(array[1]);
			}
			return array[0];
		}

		// Token: 0x0601BF2E RID: 114478 RVA: 0x0097E8DC File Offset: 0x0097CADC
		protected virtual void InvalidateConnecteeViewState(Hashtable mapAlreadySeen)
		{
		}

		// Token: 0x170091AE RID: 37294
		// (get) Token: 0x0601BF2F RID: 114479 RVA: 0x0097E8DE File Offset: 0x0097CADE
		public virtual bool IsGhosted
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0601BF30 RID: 114480 RVA: 0x0097E8E1 File Offset: 0x0097CAE1
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected internal override bool RequiresWebPartClientScript()
		{
			return false;
		}

		// Token: 0x0601BF31 RID: 114481 RVA: 0x0097E8E4 File Offset: 0x0097CAE4
		public virtual void AddDataBinding(string op, string controlId, string propertyName, string eventName, string keyField, string keyValue, string dataField)
		{
		}

		// Token: 0x170091AF RID: 37295
		// (get) Token: 0x0601BF32 RID: 114482 RVA: 0x0097E8E8 File Offset: 0x0097CAE8
		internal string ViewForContextInfo
		{
			get
			{
				if (this.ContextView != null)
				{
					return "{" + this.ContextView.ID.ToString().ToUpperInvariant() + "}";
				}
				if (!base.StorageKey.Equals(Guid.Empty))
				{
					return "{" + base.StorageKey.ToString().ToUpperInvariant() + "}";
				}
				if (this.ID != null)
				{
					return "{" + this.ID.ToString().ToUpperInvariant() + "}";
				}
				return string.Empty;
			}
		}

		// Token: 0x170091B0 RID: 37296
		// (get) Token: 0x0601BF33 RID: 114483 RVA: 0x0097E996 File Offset: 0x0097CB96
		internal string ViewTitleForContextInfo
		{
			get
			{
				if (this.ContextView != null)
				{
					return this.ContextView.Title;
				}
				return string.Empty;
			}
		}

		// Token: 0x170091B1 RID: 37297
		// (get) Token: 0x0601BF34 RID: 114484 RVA: 0x0097E9B4 File Offset: 0x0097CBB4
		internal string ListUrlDirForContextInfo
		{
			get
			{
				string text = base.Web.ServerRelativeUrl.TrimEnd(new char[] { '/' });
				string listRootFolder = this.ListRootFolder;
				if (!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(BaseXsltDataWebPart.EncodePathKillSwitch, "03/10/2017", "Use SPResourcePath", SPResourcePathFlight.FlightId.SupportPoundHash2) && this is XsltListViewWebPart)
				{
					return SPHttpUtility.UrlPathEncode(text + "/" + listRootFolder, false);
				}
				return SPEncode.UrlEncodeAsUrl(text + "/" + listRootFolder);
			}
		}

		// Token: 0x170091B2 RID: 37298
		// (get) Token: 0x0601BF35 RID: 114485 RVA: 0x0097EA29 File Offset: 0x0097CC29
		private SPWeb CurrentWeb
		{
			get
			{
				if (this.SPList != null && this.SPList.ParentWeb != null)
				{
					return this.SPList.ParentWeb;
				}
				return base.Web;
			}
		}

		// Token: 0x170091B3 RID: 37299
		// (get) Token: 0x0601BF36 RID: 114486 RVA: 0x0097EA52 File Offset: 0x0097CC52
		internal string HttpPathForContextInfo
		{
			get
			{
				return SPHttpUtility.UrlPathEncodeEx(this.CurrentWeb.Url + "/_vti_bin/owssvr.dll?CS=65001", true);
			}
		}

		// Token: 0x170091B4 RID: 37300
		// (get) Token: 0x0601BF37 RID: 114487 RVA: 0x0097EA6F File Offset: 0x0097CC6F
		internal string HttpRootForContextInfo
		{
			get
			{
				return SPHttpUtility.UrlPathEncodeEx(this.CurrentWeb.Url, true);
			}
		}

		// Token: 0x170091B5 RID: 37301
		// (get) Token: 0x0601BF38 RID: 114488 RVA: 0x0097EA82 File Offset: 0x0097CC82
		internal string ImagesPathForContextInfo
		{
			get
			{
				return SPUtility.GetWebLayoutsFolder(base.Web) + "images/";
			}
		}

		// Token: 0x170091B6 RID: 37302
		// (get) Token: 0x0601BF39 RID: 114489 RVA: 0x0097EA9C File Offset: 0x0097CC9C
		internal BaseXsltDataWebPart.FormUrlCollection FormUrls
		{
			get
			{
				XsltListViewWebPart xsltListViewWebPart = this as XsltListViewWebPart;
				if (xsltListViewWebPart != null && this.m_formUrls == null)
				{
					string listItemDisplayFormPrefix = SPUtility.GetListItemDisplayFormPrefix(this.CurrentWeb);
					string text = "&RootFolder=" + xsltListViewWebPart.RootFolder;
					this.m_formUrls = new BaseXsltDataWebPart.FormUrlCollection(listItemDisplayFormPrefix, text, this._listName, xsltListViewWebPart.RootFolder);
				}
				return this.m_formUrls;
			}
		}

		// Token: 0x0601BF3A RID: 114490 RVA: 0x0097EAF8 File Offset: 0x0097CCF8
		internal void ResolveMondoCAMLParamValues(XsltArgumentList argList, BaseDdwRuntime runtime)
		{
			XsltListViewWebPart xsltListViewWebPart = this as XsltListViewWebPart;
			string listRootFolder = this.ListRootFolder;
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
				int num = url.Length - text.Length;
				string text2 = url.Substring(0, num);
				argList.AddParam("HttpHost", string.Empty, SPHttpUtility.UrlPathEncodeEx(text2, true));
				argList.AddParam("RootSiteUrl", string.Empty, SPHttpUtility.UrlPathEncodeEx(url, true));
			}
			else
			{
				Uri uri = new Uri(base.Web.Url);
				string text3 = uri.Scheme + "://" + uri.Host;
				argList.AddParam("HttpHost", string.Empty, SPHttpUtility.UrlPathEncodeEx(text3, true));
				argList.AddParam("RootSiteUrl", string.Empty, SPHttpUtility.UrlPathEncodeEx("http://norootaccess", true));
			}
			if (this.IsMondoCAMLWebPart() && SPUtilityInternal.IsUserAuthenticated && base.Web.CurrentUser != null)
			{
				argList.AddParam("Userid", string.Empty, base.Web.CurrentUser.ID);
			}
			argList.AddParam("WebTitle", string.Empty, SPHttpUtility.EcmaScriptStringLiteralEncode(base.Web.Title));
			if (this.SPList != null)
			{
				argList.AddParam("ListTitle", string.Empty, SPHttpUtility.EcmaScriptStringLiteralEncode(this.SPList.Title));
			}
			argList.AddParam("Language", string.Empty, base.Web.Language);
			argList.AddParam("ImagesPath", string.Empty, this.ImagesPathForContextInfo);
			argList.AddParam("HttpPath", string.Empty, this.HttpPathForContextInfo);
			argList.AddParam("HttpVDir", string.Empty, this.HttpRootForContextInfo);
			argList.AddParam("HttpVDirUniEncoded", string.Empty, SPHttpUtility.UrlPathEncodeEx(this.CurrentWeb.Url, true, true));
			string text4 = SPHttpUtility.EcmaScriptStringLiteralEncode(this.HttpRootForContextInfo);
			argList.AddParam("HttpVDirScriptEncoded", string.Empty, text4);
			string text5 = text4;
			argList.AddParam("HttpVDirScriptEncoded2", string.Empty, text5);
			argList.AddParam("PageUrl", string.Empty, SPEncode.UrlEncodeAsUrl(base.Web.DefaultUrl));
			if (base.Qualifier != null)
			{
				argList.AddParam(runtime.WPQ, string.Empty, base.Qualifier);
			}
			if (!base.IsDesignTime)
			{
				bool flag = xsltListViewWebPart != null && SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(BaseXsltDataWebPart.EncodePathKillSwitch, "03/10/2017", "Use SPResourcePath", SPResourcePathFlight.FlightId.SupportPoundHash2);
				if (this._pagePath != null)
				{
					if (flag)
					{
						argList.AddParam("PagePath", string.Empty, SPHttpUtility.UrlPathEncode(this._pagePath, false));
					}
					else
					{
						argList.AddParam("PagePath", string.Empty, SPEncode.UrlEncodeAsUrl(this._pagePath));
					}
				}
				else if (this.Page != null)
				{
					string text6;
					if (SPContext.Current != null && SPContext.Current.HasRemoteContext)
					{
						text6 = SPAlternateUrl.ContextUri.GetLeftPart(UriPartial.Path);
					}
					else
					{
						text6 = this.Page.Request.Path;
						if (text6.StartsWith("/_layouts/", StringComparison.OrdinalIgnoreCase))
						{
							text6 = SPUtility.ConcatUrls(base.Web.ServerRelativeUrl, text6);
						}
					}
					if (flag)
					{
						argList.AddParam("PagePath", string.Empty, SPHttpUtility.UrlPathEncode(text6, false));
					}
					else
					{
						argList.AddParam("PagePath", string.Empty, SPEncode.UrlEncodeAsUrl(text6));
					}
				}
				argList.AddParam("PresenceEnabled", string.Empty, base.Web.EffectivePresenceEnabled ? "1" : "0");
			}
			argList.AddParam("Project", string.Empty, listRootFolder);
			if (!string.IsNullOrEmpty(this.ViewTitleForContextInfo))
			{
				argList.AddParam("ViewTitle", string.Empty, SPHttpUtility.EcmaScriptStringLiteralEncode(this.ViewTitleForContextInfo));
			}
			if (!string.IsNullOrEmpty(this.ViewForContextInfo))
			{
				argList.AddParam("View", string.Empty, this.ViewForContextInfo);
			}
			if (this.SPList is SPDocumentLibrary && xsltListViewWebPart == null)
			{
				SPDocumentLibrary spdocumentLibrary = (SPDocumentLibrary)this.SPList;
				argList.AddParam("ListProperty_TemplateUrl", string.Empty, base.Web.Url + "/" + spdocumentLibrary.DocumentTemplateUrl);
			}
			if (this.SPList != null)
			{
				string text7 = base.Web.ServerRelativeUrl.TrimEnd(new char[] { '/' });
				argList.AddParam("ListUrlDir", string.Empty, this.ListUrlDirForContextInfo);
				if (xsltListViewWebPart == null)
				{
					argList.AddParam("ListUrlDir_FALSE", string.Empty, text7 + "/" + listRootFolder);
					argList.AddParam("ListUrlDir_TRUE", string.Empty, listRootFolder);
				}
				else
				{
					argList.AddParam("ServerRelativeUrl", string.Empty, text7);
				}
				argList.AddParam("List", string.Empty, this.SPList.InternalName);
				if (xsltListViewWebPart != null)
				{
					argList.AddParam("FORM_DISPLAY", string.Empty, this.FormUrls.DisplayFormUrl);
					argList.AddParam("FORM_DISPLAY_HTMLURLATTRIBUTEENCODED", string.Empty, this.FormUrls.DisplayFormUrl_HtmlUrlAttributeEncoded);
					argList.AddParam("FORM_EDIT", string.Empty, this.FormUrls.EditFormUrl);
					argList.AddParam("FORM_EDIT_SCRIPT_ENCODE", string.Empty, SPHttpUtility.EcmaScriptStringLiteralEncode(this.FormUrls.EditFormUrl));
					argList.AddParam("FORM_NEW", string.Empty, this.FormUrls.NewFormUrl);
					argList.AddParam("ENCODED_FORM_NEW", string.Empty, this.FormUrls.NewFormUrl_Encoded);
				}
				else if (this.FormUrl != null)
				{
					argList.AddParam("URL_New", string.Empty, SPHttpUtility.UrlPathEncodeEx(base.Web.Url + "/" + this.FormUrl["newform"], true));
					argList.AddParam("URL_NEW", string.Empty, SPHttpUtility.UrlPathEncodeEx(base.Web.Url + "/" + this.FormUrl["newform"], true));
					argList.AddParam("URL_Edit", string.Empty, SPHttpUtility.UrlPathEncodeEx(base.Web.Url + "/" + this.FormUrl["editform"], true));
					argList.AddParam("URL_EDIT", string.Empty, SPHttpUtility.UrlPathEncodeEx(base.Web.Url + "/" + this.FormUrl["editform"], true));
					argList.AddParam("URL_Display", string.Empty, SPHttpUtility.UrlPathEncodeEx(base.Web.Url + "/" + this.FormUrl["displayform"], true));
					argList.AddParam("URL_DISPLAY", string.Empty, SPHttpUtility.UrlPathEncodeEx(base.Web.Url + "/" + this.FormUrl["displayform"], true));
				}
			}
			this.RegisterPageManager(argList);
		}

		// Token: 0x0601BF3B RID: 114491 RVA: 0x0097F27B File Offset: 0x0097D47B
		internal void RegisterPageManager(XsltArgumentList argList)
		{
			if (this._pageContentManager == null)
			{
				this._pageContentManager = new PageContentManager(this);
			}
			if (argList != null)
			{
				argList.RemoveExtensionObject("urn:PageContentManager");
				argList.AddExtensionObject("urn:PageContentManager", this._pageContentManager);
			}
		}

		// Token: 0x0601BF3C RID: 114492 RVA: 0x0097F2B1 File Offset: 0x0097D4B1
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			base.Render(output);
			if (this._pageContentManager != null)
			{
				this._pageContentManager.Flush(this.ID);
			}
		}

		// Token: 0x040175D2 RID: 95698
		internal const string _previousNameValuesFromClickParameter = "PreviousNameValuesFromClick";

		// Token: 0x040175D3 RID: 95699
		internal const string _previousConnectionNameFromClickParameter = "PreviousConnectionNameFromClick";

		// Token: 0x040175D4 RID: 95700
		internal static readonly string mapToIconUrl = "\\docicon.xml";

		// Token: 0x040175D5 RID: 95701
		private string _strMapPath;

		// Token: 0x040175D6 RID: 95702
		protected internal string _pagePath;

		// Token: 0x040175D7 RID: 95703
		internal string _listName;

		// Token: 0x040175D8 RID: 95704
		internal SPViewFlags _viewflags;

		// Token: 0x040175D9 RID: 95705
		internal string _displayname;

		// Token: 0x040175DA RID: 95706
		internal string _default;

		// Token: 0x040175DB RID: 95707
		internal Hashtable _receivedConsumers = new Hashtable();

		// Token: 0x040175DC RID: 95708
		internal NameValueCollection _userEmails;

		// Token: 0x040175DD RID: 95709
		internal NameValueCollection _userLogins;

		// Token: 0x040175DE RID: 95710
		internal NameValueCollection _userIDs;

		// Token: 0x040175DF RID: 95711
		internal PageContentManager _pageContentManager;

		// Token: 0x040175E0 RID: 95712
		private NameValueCollection _formUrl;

		// Token: 0x040175E1 RID: 95713
		private BaseXsltDataWebPart.FormUrlCollection m_formUrls;

		// Token: 0x040175E2 RID: 95714
		private static readonly Guid EncodePathKillSwitch = new Guid("E9218113-D255-417D-9E3E-0411D88B13CB");

		// Token: 0x02002D1E RID: 11550
		internal class FormUrlCollection
		{
			// Token: 0x0601BF3F RID: 114495 RVA: 0x0097F304 File Offset: 0x0097D504
			internal FormUrlCollection(string prefix, string suffix, string listName, string rootFolder)
			{
				this.DisplayFormUrl = SPHttpUtility.UrlPathEncodeEx(prefix + "4&ListId=" + SPEncode.UrlEncode(listName), true);
				this.DisplayFormUrl_HtmlUrlAttributeEncoded = SPHttpUtility.HtmlUrlAttributeEncode(this.DisplayFormUrl);
				this.EditFormUrl = SPHttpUtility.UrlPathEncodeEx(prefix + "6&ListId=" + SPEncode.UrlEncode(listName), true);
				this.NewFormUrl = SPHttpUtility.UrlPathEncodeEx(prefix + "8&ListId=" + SPEncode.UrlEncode(listName) + suffix, true);
				this.NewFormUrl_Encoded = string.Concat(new string[]
				{
					prefix,
					"8&ListId=",
					SPEncode.UrlEncode(listName),
					"&RootFolder=",
					SPEncode.UrlEncode(rootFolder)
				});
			}

			// Token: 0x170091B7 RID: 37303
			// (get) Token: 0x0601BF40 RID: 114496 RVA: 0x0097F3BA File Offset: 0x0097D5BA
			// (set) Token: 0x0601BF41 RID: 114497 RVA: 0x0097F3C2 File Offset: 0x0097D5C2
			internal string DisplayFormUrl { get; private set; }

			// Token: 0x170091B8 RID: 37304
			// (get) Token: 0x0601BF42 RID: 114498 RVA: 0x0097F3CB File Offset: 0x0097D5CB
			// (set) Token: 0x0601BF43 RID: 114499 RVA: 0x0097F3D3 File Offset: 0x0097D5D3
			internal string DisplayFormUrl_HtmlUrlAttributeEncoded { get; private set; }

			// Token: 0x170091B9 RID: 37305
			// (get) Token: 0x0601BF44 RID: 114500 RVA: 0x0097F3DC File Offset: 0x0097D5DC
			// (set) Token: 0x0601BF45 RID: 114501 RVA: 0x0097F3E4 File Offset: 0x0097D5E4
			internal string EditFormUrl { get; private set; }

			// Token: 0x170091BA RID: 37306
			// (get) Token: 0x0601BF46 RID: 114502 RVA: 0x0097F3ED File Offset: 0x0097D5ED
			// (set) Token: 0x0601BF47 RID: 114503 RVA: 0x0097F3F5 File Offset: 0x0097D5F5
			internal string NewFormUrl { get; private set; }

			// Token: 0x170091BB RID: 37307
			// (get) Token: 0x0601BF48 RID: 114504 RVA: 0x0097F3FE File Offset: 0x0097D5FE
			// (set) Token: 0x0601BF49 RID: 114505 RVA: 0x0097F406 File Offset: 0x0097D606
			internal string NewFormUrl_Encoded { get; private set; }
		}
	}
}
