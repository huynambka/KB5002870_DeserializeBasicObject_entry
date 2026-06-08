using System;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Navigation;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPContentMapProvider : SiteMapProvider
{
	private static readonly Guid EncodePathKillSwitch = new Guid("C2CE6699-4A02-48B3-A1F3-2A5AFF570F87");

	private static readonly Guid FixRawUrlKillSwitch = new Guid("494B5489-CC0D-4217-9B7D-6E13D09C7659");

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Initialize(string name, NameValueCollection attributes)
	{
		base.Initialize(name, attributes);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override SiteMapNode FindSiteMapNode(string rawUrl)
	{
		SiteMapNode result = null;
		if (rawUrl == null)
		{
			throw new ArgumentNullException();
		}
		return result;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override SiteMapNode FindSiteMapNode(HttpContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException();
		}
		SPContext sPContext = SPContext.GetContext(context);
		if (sPContext != null && sPContext.HasRemoteContext)
		{
			sPContext = sPContext.GetRemoteContext();
		}
		return CreateContextNode(sPContext, bIncludeForm: true);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override SiteMapNode FindSiteMapNodeFromKey(string key)
	{
		SiteMapNode result = null;
		if (key == null)
		{
			throw new ArgumentNullException();
		}
		return result;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override SiteMapNode GetParentNode(SiteMapNode node)
	{
		if (node == null)
		{
			throw new ArgumentNullException();
		}
		SiteMapNode result = null;
		SPContext sPContext = ((SPContext.Current != null && SPContext.Current.HasRemoteContext) ? SPContext.Current.GetRemoteContext() : SPContext.Current);
		if (sPContext != null)
		{
			SPSiteMapNode sPSiteMapNode = (SPSiteMapNode)node;
			if (sPSiteMapNode != null)
			{
				if (sPSiteMapNode.Type == SPSiteMapNodeType.Web)
				{
					if (sPContext.Web.NavParentWebId != Guid.Empty)
					{
						SiteMapProvider siteMapProvider = SiteMap.Providers["SPSiteMapProvider"];
						if (siteMapProvider != null)
						{
							result = siteMapProvider.GetParentNode(node);
						}
					}
				}
				else
				{
					SPList list = sPContext.List;
					if (list != null)
					{
						switch (sPSiteMapNode.Type)
						{
						case SPSiteMapNodeType.ItemForm:
						{
							string text4 = null;
							int num2 = Math.Max(0, sPSiteMapNode.Url.IndexOf('?'));
							if (num2 > 0 && SPUtility.GetUrlKeyValue(sPSiteMapNode.Url, "ID") != null)
							{
								try
								{
									if (list.BaseTemplate == SPListTemplateType.WebPageLibrary)
									{
										text4 = sPContext.ListItem.GetValue("FileRef", bThrowException: false).ToString();
									}
									else
									{
										text4 = GetListFormUrl(sPContext.Web, list, PAGETYPE.PAGE_DISPLAYFORM, enfocePageForm: false);
										text4 = text4 + "&" + sPSiteMapNode.Url.Substring(num2 + 1);
									}
								}
								catch (ArgumentException)
								{
								}
							}
							if (text4 == null)
							{
								text4 = sPSiteMapNode.Url.Substring(0, num2);
							}
							if (IsDesignMode(sPContext))
							{
								string text5 = null;
								text5 = GetViewUrlFromSourceUrl(sPContext);
								if (text5 == null)
								{
									text5 = GetListFormUrl(sPContext.Web, list, PAGETYPE.PAGE_DEFAULTVIEW, enfocePageForm: false);
								}
								result = CreateListNode(sPContext, text5, list.RootFolderUrl);
							}
							else
							{
								result = CreateFormNode(sPContext, SPControlMode.Display, text4);
							}
							break;
						}
						case SPSiteMapNodeType.Item:
						{
							string text6 = list.RootFolderUrl;
							if (!string.IsNullOrEmpty(text6))
							{
								int num3 = text6.LastIndexOf('/');
								if (num3 >= 0)
								{
									text6 = text6.Substring(num3 + 1);
								}
							}
							if (string.Equals(text6, "SitePages"))
							{
								result = CreateWebNode(this, sPContext.Web, SPSiteMapNodeType.Web);
								break;
							}
							string text7 = null;
							string text8 = null;
							char c = '?';
							if (sPContext.ItemId != -1 && sPContext.ItemId != 0)
							{
								string text9 = ((sPContext.PageItemId <= 0) ? sPContext.ListItemServerRelativeUrl : SPUtility.OriginalServerRelativeRequestUrl);
								if (!string.IsNullOrEmpty(text9))
								{
									int num4 = text9.LastIndexOf('/');
									if (num4 >= 0)
									{
										text8 = text9.Substring(0, num4);
									}
								}
							}
							else
							{
								text8 = sPContext.QueryStringRootFolderUrl;
							}
							if (text8 == list.RootFolderUrl)
							{
								text8 = null;
							}
							text7 = GetViewUrlFromSourceUrl(sPContext);
							if (text7 == null)
							{
								bool enfocePageForm = !string.IsNullOrEmpty(text8);
								text7 = GetListFormUrl(sPContext.Web, list, PAGETYPE.PAGE_DEFAULTVIEW, enfocePageForm);
							}
							else
							{
								text7 = SPUtility.RemoveUrlKey(text7, "FolderCTID");
								text7 = SPUtility.RemoveUrlKey(text7, "RootFolder");
							}
							if (text7.IndexOf('?') > 0)
							{
								c = '&';
							}
							if (!string.IsNullOrEmpty(text8))
							{
								text7 = text7 + c + "RootFolder" + '=' + SPHttpUtility.UrlKeyValueEncode(text8);
							}
							result = CreateListNode(sPContext, text7, text8);
							break;
						}
						case SPSiteMapNodeType.List:
						{
							string rootFolder = sPSiteMapNode.RootFolder;
							if (rootFolder != null)
							{
								bool flag = rootFolder.StartsWith("/");
								string text = list.RootFolderUrl;
								if (!flag)
								{
									text = sPContext.Site.MakeFullUrl(text);
								}
								int length = text.Length;
								if (rootFolder.Length > length)
								{
									int num = rootFolder.LastIndexOf('/');
									string text2 = null;
									string text3 = null;
									string url = sPSiteMapNode.Url;
									int start;
									int ndx;
									if (num > length)
									{
										text2 = rootFolder.Substring(0, num);
										text3 = SPHttpUtility.UrlKeyValueEncode(text2);
										if (SPUtility.LocateUrlKeyValue(url, "RootFolder", out start, out ndx))
										{
											url = url.Remove(start, ndx - start);
											url = url.Insert(start, text3);
										}
										else
										{
											url = url + "&RootFolder=" + text3;
										}
									}
									else
									{
										url = SPUtility.RemoveUrlKey(url, "RootFolder");
									}
									url = SPUtility.RemoveUrlKey(url, "FolderCTID");
									if (SPUtility.LocateUrlKeyValue(url, "Paged", out start, out ndx) || SPUtility.LocateUrlKeyValue(url, "PagedPrev", out start, out ndx))
									{
										url = SPUtility.RemovePagingArgs(url);
									}
									result = CreateListNode(sPContext, url, text2);
									break;
								}
							}
							result = CreateWebNode(this, sPContext.Web, SPSiteMapNodeType.Web);
							break;
						}
						}
					}
				}
			}
		}
		return result;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override SiteMapNodeCollection GetChildNodes(SiteMapNode node)
	{
		if (node == null)
		{
			throw new ArgumentNullException();
		}
		return new SiteMapNodeCollection();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override SiteMapNode GetRootNodeCore()
	{
		SiteMapNode result = null;
		SPWeb currentContextWeb = GetCurrentContextWeb();
		if (currentContextWeb != null)
		{
			result = CreateWebNode(this, currentContextWeb, SPSiteMapNodeType.Web);
		}
		return result;
	}

	internal SiteMapNode CreateContextNode(SPContext spContext, bool bIncludeForm)
	{
		SiteMapNode result = null;
		SPWeb web = spContext.Web;
		SPList list = spContext.List;
		SPControlMode formMode = spContext.FormContext.FormMode;
		bool flag = list != null && list.BaseType == SPBaseType.Survey;
		if ((bIncludeForm && formMode == SPControlMode.Edit && !flag) || (IsDesignMode(spContext) && formMode == SPControlMode.Display))
		{
			return CreateFormNode(spContext, formMode, null);
		}
		int num = ((formMode != SPControlMode.New) ? spContext.ItemId : (-1));
		if (list != null && num != 0 && (bIncludeForm || num > 0))
		{
			return CreateContextNodeForItem(spContext, bIncludeForm, num);
		}
		if (list != null)
		{
			return CreateContextNodeForList(spContext, bIncludeForm);
		}
		if (web != null)
		{
			return CreateContextNodeForWeb(spContext, bIncludeForm);
		}
		return result;
	}

	internal SiteMapNode CreateContextNodeForItem(SPContext spContext, bool bIncludeForm, int idItem)
	{
		SiteMapNode siteMapNode = null;
		SPWeb web = spContext.Web;
		SPList list = spContext.List;
		string text = null;
		string strTitle = null;
		if (spContext.PageItemId > 0)
		{
			strTitle = spContext.ListItemDisplayName;
		}
		if (spContext.HttpRequestContext != null)
		{
			string value = SPRequestParameterUtility.GetValue<string>(spContext.HttpRequestContext.Request, "SiteMapTitle");
			if (!string.IsNullOrEmpty(value))
			{
				strTitle = value;
			}
			string value2 = SPRequestParameterUtility.GetValue<string>(spContext.HttpRequestContext.Request, "SiteMapUrl");
			try
			{
				value2 = web.GetServerRelativeUrlFromUrl(value2);
			}
			catch (ArgumentException)
			{
				value2 = string.Empty;
			}
			if (!string.IsNullOrEmpty(value2))
			{
				text = value2;
			}
		}
		if (!bIncludeForm)
		{
			string text2 = spContext.ListItem.GetValue("FileRef", bThrowException: false).ToString();
			if (list.BaseTemplate == SPListTemplateType.WebPageLibrary || text2.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase))
			{
				text = text2;
			}
			else
			{
				try
				{
					text = GetListFormUrl(web, list, PAGETYPE.PAGE_DISPLAYFORM, enfocePageForm: false);
					text = text + "&ID=" + idItem.ToString(NumberFormatInfo.InvariantInfo);
					if (spContext.HttpRequestContext != null)
					{
						string value3 = SPRequestParameterUtility.GetValue<string>(spContext.HttpRequestContext.Request, "Source");
						if (!string.IsNullOrEmpty(value3))
						{
							text = text + "&Source=" + SPHttpUtility.UrlKeyValueEncode(value3);
						}
					}
				}
				catch (ArgumentException)
				{
				}
			}
		}
		return CreateItemNode(spContext, web, list, idItem, text, strTitle);
	}

	internal SiteMapNode CreateContextNodeForList(SPContext spContext, bool bIncludeForm)
	{
		SiteMapNode siteMapNode = null;
		SPWeb web = spContext.Web;
		SPList list = spContext.List;
		string text = null;
		string text2 = spContext.QueryStringRootFolderUrl;
		if (text2 == list.RootFolderUrl)
		{
			text2 = null;
		}
		if (!bIncludeForm || spContext.HttpRequestContext == null)
		{
			text = ((web != null && list.ID == web.UserInfoListId) ? web.GetServerRelativeUrlFromUrl(SPUtility.ContextLayoutsFolder + "/people.aspx", includeQueryString: true, canonicalizeUrl: false) : (string.IsNullOrEmpty(text2) ? list.DefaultViewUrl : (list.DefaultViewUrl + "?RootFolder=" + SPHttpUtility.UrlKeyValueEncode(text2))));
		}
		else
		{
			HttpRequest request = spContext.HttpRequestContext.Request;
			string strAddress = ((!SPKillSwitch.IsActivated(FixRawUrlKillSwitch, "06/08/2017", "FixRawUrlKillSwitch")) ? (request.Path.TrimEnd('/') + "?" + request.QueryString) : spContext.HttpRequestContext.Request.RawUrl);
			text = DeltaPage.RemoveDeltaQueryParameters(strAddress);
		}
		if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(EncodePathKillSwitch, "03/10/2017", "Use SPResourcePath", SPResourcePathFlight.FlightId.SupportPoundHash2))
		{
			text = SPHttpUtility.UrlPathEncode(text, allowHashParameter: false);
		}
		return CreateListNode(spContext, text, text2);
	}

	internal SiteMapNode CreateContextNodeForWeb(SPContext spContext, bool bIncludeForm)
	{
		SiteMapNode result = null;
		SPWeb web = spContext.Web;
		SPList list = spContext.List;
		if (web.Navigation.UseShared || !bIncludeForm)
		{
			result = CreateWebNode(this, web, SPSiteMapNodeType.Web);
		}
		else if (web.UIVersion >= 4 && list == null && spContext.FormContext.FormMode == SPControlMode.Invalid)
		{
			string defaultUrl = web.DefaultUrl;
			string absoluteUri = SPAlternateUrl.ContextUri.AbsoluteUri;
			if (string.Equals(defaultUrl, absoluteUri))
			{
				string strTitle = SPResource.GetString("NavLinkHome");
				result = CreateDefaultNode(this, web, web.Url, strTitle);
			}
		}
		return result;
	}

	internal static SPSiteMapNode CreateSPNodeCore(SiteMapProvider provider, string strId, string urlNode, string strTitle, SPSiteMapNodeType type)
	{
		SPSiteMapNode sPSiteMapNode = new SPSiteMapNode(provider, strId, urlNode, strTitle, null, type);
		sPSiteMapNode.ReadOnly = true;
		return sPSiteMapNode;
	}

	private static SPSiteMapNode CreateContentNodeCore(SiteMapProvider provider, SPWeb web, SPList list, int idItem, SPControlMode mode, string urlNode, string strTitle, SPSiteMapNodeType type)
	{
		string contentNodeKey = GetContentNodeKey(web, list, idItem, mode, type);
		return CreateSPNodeCore(provider, contentNodeKey, urlNode, strTitle, type);
	}

	private SPSiteMapNode CreateFormNode(SPContext spContext, SPControlMode mode, string urlForm)
	{
		SPWeb web = spContext.Web;
		SPList list = spContext.List;
		int itemId = spContext.ItemId;
		if (string.IsNullOrEmpty(urlForm))
		{
			HttpContext httpRequestContext = spContext.HttpRequestContext;
			if (httpRequestContext != null)
			{
				urlForm = DeltaPage.RemoveDeltaQueryParameters(httpRequestContext.Request.RawUrl);
			}
		}
		string strTitle = null;
		SPSiteMapNodeType type;
		if (IsDesignMode(spContext))
		{
			switch (mode)
			{
			case SPControlMode.Edit:
				strTitle = SPResource.GetString("EditFormName");
				break;
			case SPControlMode.Display:
				strTitle = SPResource.GetString("DisplayFormName");
				break;
			}
			type = SPSiteMapNodeType.ItemForm;
		}
		else if (mode == SPControlMode.Edit)
		{
			strTitle = SPResource.GetString("ButtonTextEditItem");
			type = SPSiteMapNodeType.ItemForm;
		}
		else
		{
			strTitle = GetItemTitle(spContext, itemId);
			type = SPSiteMapNodeType.Item;
		}
		return CreateContentNodeCore(this, web, list, itemId, mode, urlForm, strTitle, type);
	}

	private SiteMapNode CreateItemNode(SPContext spContext, SPWeb web, SPList list, int idItem, string urlItem, string strTitle)
	{
		SiteMapNode result = null;
		try
		{
			if (string.IsNullOrEmpty(strTitle))
			{
				strTitle = GetItemTitle(spContext, idItem);
			}
			if (urlItem == null)
			{
				HttpContext httpRequestContext = spContext.HttpRequestContext;
				if (httpRequestContext != null)
				{
					urlItem = DeltaPage.RemoveDeltaQueryParameters(httpRequestContext.Request.RawUrl);
				}
			}
			result = CreateContentNodeCore(this, web, list, idItem, SPControlMode.Invalid, urlItem, strTitle, SPSiteMapNodeType.Item);
		}
		catch (ArgumentException)
		{
		}
		return result;
	}

	private SiteMapNode CreateListNode(SPContext spContext, string urlList, string strRootFolder)
	{
		_ = spContext.Web;
		SPList list = spContext.List;
		if (string.IsNullOrEmpty(urlList))
		{
			urlList = list.DefaultViewUrl;
			if (string.IsNullOrEmpty(urlList))
			{
				urlList = list.RootFolderUrl;
			}
		}
		string text = null;
		if (!string.IsNullOrEmpty(strRootFolder))
		{
			int num = strRootFolder.LastIndexOf('/') + 1;
			if (num >= 0)
			{
				text = strRootFolder.Substring(num);
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			text = list.Title;
		}
		string key = urlList;
		SiteMapNode siteMapNode = new SPSiteMapNode(this, key, urlList, text, strRootFolder, SPSiteMapNodeType.List);
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.MaintainUserChrome) && SPRequestParameterUtility.GetValue<bool>(HttpContext.Current.Request, "MaintainUserChrome") && string.IsNullOrEmpty(strRootFolder))
		{
			DelegateControl delegateControl = new DelegateControl();
			delegateControl.ControlId = "FoldersSharedWithMeNode";
			delegateControl.CreateChildControlsInternal();
			delegateControl.CallFormSaveForChildren(siteMapNode);
		}
		siteMapNode.ReadOnly = true;
		return siteMapNode;
	}

	internal static SiteMapNode CreateWebNode(SiteMapProvider provider, SPWeb web, SPSiteMapNodeType type)
	{
		return CreateContentNodeCore(provider, web, null, 0, SPControlMode.Invalid, web.ServerRelativeUrl, web.Title, type);
	}

	internal static SiteMapNode CreateDefaultNode(SiteMapProvider provider, SPWeb web, string urlNode, string strTitle)
	{
		return CreateContentNodeCore(provider, web, null, 0, SPControlMode.Invalid, urlNode, strTitle, SPSiteMapNodeType.Invalid);
	}

	private static string GetContentNodeKey(SPWeb web, SPList list, int idItem, SPControlMode mode, SPSiteMapNodeType type)
	{
		string text = null;
		if (list == null)
		{
			return web.ID.ToString();
		}
		if (idItem == 0)
		{
			return list.InternalName;
		}
		string text2 = idItem.ToString(NumberFormatInfo.InvariantInfo);
		if (mode == SPControlMode.Edit)
		{
			int num = (int)mode;
			return text2 + ";#" + num.ToString(NumberFormatInfo.InvariantInfo);
		}
		return text2;
	}

	private static SPWeb GetCurrentContextWeb()
	{
		return SPControl.GetContextWeb(HttpContext.Current);
	}

	private string GetViewUrlFromSourceUrl(SPContext context)
	{
		string result = null;
		HttpContext httpRequestContext = context.HttpRequestContext;
		if (httpRequestContext != null)
		{
			string value = SPRequestParameterUtility.GetValue<string>(httpRequestContext.Request, "Source");
			if (!string.IsNullOrEmpty(value))
			{
				try
				{
					value = SPEncode.UrlDecodeAsUrl(value);
					value = context.Web.GetServerRelativeUrlFromUrl(value, includeQueryString: false, canonicalizeUrl: true);
				}
				catch (ArgumentException)
				{
					value = null;
				}
				catch (FileNotFoundException)
				{
					value = null;
				}
				if (!string.IsNullOrEmpty(value) && value.StartsWith(context.List.RootFolderUrl, StringComparison.OrdinalIgnoreCase))
				{
					result = value;
				}
			}
		}
		return result;
	}

	private string GetListFormUrl(SPWeb web, SPList list, PAGETYPE pageForm, bool enfocePageForm)
	{
		int num = (int)pageForm;
		string text = num.ToString(CultureInfo.InvariantCulture);
		if (!enfocePageForm && list.BaseTemplate == SPListTemplateType.WebPageLibrary)
		{
			return web.Site.MakeFullUrl(list.RootFolderUrl);
		}
		return web.Url + "/" + SPUtility.ContextLayoutsFolder + "/listform.aspx?ListId=" + SPHttpUtility.UrlKeyValueEncode(list.InternalName) + "&PageType=" + text;
	}

	private string GetItemTitle(SPContext spContext, int idItem)
	{
		string text = null;
		if (spContext != null)
		{
			text = spContext.ListItemDisplayName;
		}
		if (text == null)
		{
			text = idItem.ToString(NumberFormatInfo.InvariantInfo);
		}
		return text;
	}

	private bool IsDesignMode(SPContext spc)
	{
		bool result = false;
		if (spc.HttpRequestContext.Handler is Page)
		{
			Page page = (Page)spc.HttpRequestContext.Handler;
			if (page != null)
			{
				result = WebPartManager.GetCurrentWebPartManager(page) is SPWebPartManager sPWebPartManager && sPWebPartManager.InDesignMode;
			}
		}
		return result;
	}
}
