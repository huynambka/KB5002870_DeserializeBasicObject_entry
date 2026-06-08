using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class NewMenu : ToolBarMenuButton
{
	internal static Regex s_LayoutsFolderRegex = new Regex("^/_layouts/(\\d{2}/)?", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	protected string m_DefaultAction = string.Empty;

	private bool bOverLargeIconThreshold;

	private int m_largeIconThreshold = 10;

	public override string Text => SPHttpUtility.NoEncode(SPResource.GetString("ToolBarNewMenu"));

	public int LargeIconThreshold
	{
		get
		{
			return m_largeIconThreshold;
		}
		set
		{
			m_largeIconThreshold = value;
		}
	}

	public override bool Visible
	{
		get
		{
			SPListTemplateType baseTemplate = base.RenderContext.List.BaseTemplate;
			if (baseTemplate == SPListTemplateType.Comments)
			{
				return false;
			}
			SPListDataSource dataSource = base.RenderContext.List.DataSource;
			if (dataSource != null && !dataSource.HasCreator)
			{
				return false;
			}
			return base.Visible;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			base.Visible = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (List.BaseType == SPBaseType.Survey)
		{
			string keyOrValueToEncode = List.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
			string text = 8.ToString(CultureInfo.InvariantCulture);
			string scriptLiteralToEncode = Web.ServerRelativeUrl + ((Web.ServerRelativeUrl[Web.ServerRelativeUrl.Length - 1] == '/') ? "" : "/") + SPUtility.ContextLayoutsFolder + "/listform.aspx?ListId=" + SPHttpUtility.UrlKeyValueEncode(keyOrValueToEncode) + "&PageType=" + text;
			string text2 = SPResource.GetString("ToolBarMenuRespondToSurvey");
			SPLinkButton sPLinkButton = new SPLinkButton();
			sPLinkButton.ID = "diidIONewItem";
			sPLinkButton.Text = text2;
			sPLinkButton.ToolTip = text2;
			sPLinkButton.OnClientClick = "javascript:NewItem2(event, '" + SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode) + "');return false;";
			sPLinkButton.ImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/NewItem.gif";
			sPLinkButton.HoverCellActiveCssClass = "ms-buttonactivehover";
			sPLinkButton.HoverCellInActiveCssClass = "ms-buttoninactivehover";
			sPLinkButton.Permissions = SPBasePermissions.AddListItems;
			sPLinkButton.PermissionContext = PermissionContext.CurrentFolder;
			sPLinkButton.RenderContext = base.RenderContext;
			sPLinkButton.AccessKey = (string)HttpContext.GetGlobalResourceObject("wss", "tb_NewMenu_AK", CultureInfo.CurrentUICulture);
			Controls.Add(sPLinkButton);
		}
		else
		{
			base.CreateChildControls();
			if (!string.IsNullOrEmpty(m_DefaultAction))
			{
				base.MenuControl.MenuFormat = MenuFormat.ArrowSplitButton;
				base.MenuControl.ClientOnClickScript = m_DefaultAction;
				base.MenuControl.HoverCellInActiveCssClass = "ms-splitbutton";
				base.MenuControl.HoverCellActiveCssClass = "ms-splitbuttonhover";
			}
		}
	}

	internal static string NewFormUrl(SPList list, SPContext renderContext)
	{
		SPHttpUtility.UrlKeyValueEncode(renderContext.RootFolderUrl);
		string keyOrValueToEncode = list.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
		string text = 8.ToString(CultureInfo.InvariantCulture);
		string contextLayoutsFolder = SPUtility.ContextLayoutsFolder;
		string strUrl = list.ParentWeb.ServerRelativeUrl + ((list.ParentWeb.ServerRelativeUrl.Length == 1) ? "" : "/") + contextLayoutsFolder + "/listform.aspx?ListId=" + SPHttpUtility.UrlKeyValueEncode(keyOrValueToEncode) + "&PageType=" + text;
		return SPUtilityInternal.AppendQueryStringParameterToUrl(strUrl, "RootFolder", renderContext.RootFolderUrl);
	}

	protected override void AddMenuItems()
	{
		MenuItemTemplate menuItemTemplate = null;
		string text = SPHttpUtility.UrlKeyValueEncode(base.RenderContext.RootFolderUrl);
		string contextLayoutsFolder = SPUtility.ContextLayoutsFolder;
		string text2 = NewFormUrl(List, base.RenderContext);
		_ = base.RenderContext.ViewContext.ViewType;
		bool flag = false;
		try
		{
			flag = base.RenderContext.ViewContext.View != null && (base.RenderContext.ViewContext.View.Scope == SPViewScope.FilesOnly || base.RenderContext.ViewContext.View.Scope == SPViewScope.Recursive);
		}
		catch (ArgumentException)
		{
		}
		bool flag2 = List.BaseTemplate == SPListTemplateType.DiscussionBoard;
		bool flag3 = List.ContentTypesEnabled && base.RenderContext.ViewContext.FolderContentTypeId.IsChildOf(SPBuiltInContentTypeId.DocumentSet);
		base.MenuTemplateControl.LargeIconMode = true;
		string text3 = "MenuNewItem.gif";
		string text4 = "newitem.gif";
		string onClickScript;
		if (!List.ContentTypesEnabled)
		{
			if (List.BaseType == SPBaseType.DocumentLibrary)
			{
				string text5 = null;
				if (List.BaseTemplate == SPListTemplateType.WebPageLibrary)
				{
					text5 = Web.GetServerRelativeUrlFromUrl(contextLayoutsFolder + "/CreateWebPage.aspx");
					string displayName = SPResource.GetString("ToolBarMenuItemNewPage");
					string description = SPUtility.FormatStringWithListType(SPResource.GetString("ToolBarMenuItemNewPageDescription"), List, bInLowerCase: true);
					string urlToEncode = Web.GetServerRelativeUrlFromUrl(contextLayoutsFolder + "/CreateWebPage.aspx?List=") + base.ListIdForUrlKeyValue + "&RootFolder=" + text;
					urlToEncode = SPHttpUtility.UrlPathEncodeEx(urlToEncode, allowHashParameter: true);
					onClickScript = "javascript:OpenCreateWebPageDialog('" + SPHttpUtility.EcmaScriptStringLiteralEncode(urlToEncode) + "')";
					menuItemTemplate = AddMenuItem("New0", displayName, "MenuNewItem.gif", description, null, onClickScript);
					if (menuItemTemplate != null)
					{
						menuItemTemplate.RibbonCommand = "NewDocument";
						menuItemTemplate.RibbonCommandValueId = menuItemTemplate.ClientOnClickScript;
						menuItemTemplate.RibbonImage32by32 = "/" + contextLayoutsFolder + "/images/" + text3;
						menuItemTemplate.RibbonImage16by16 = "/" + contextLayoutsFolder + "/images/" + text4;
					}
					if (string.IsNullOrEmpty(m_DefaultAction))
					{
						m_DefaultAction = "OpenCreateWebPageDialog('" + SPHttpUtility.EcmaScriptStringLiteralEncode(urlToEncode) + "');";
					}
				}
				else
				{
					text5 = ((SPDocumentLibrary)List).DocumentTemplateUrl;
					if (!string.IsNullOrEmpty(text5))
					{
						string displayName = SPResource.GetString("ToolBarMenuItemNewDocument");
						string description = SPUtility.FormatStringWithListType(SPResource.GetString("ToolBarMenuItemNewDocumentDescription"), List, bInLowerCase: true);
						SPContentType sPContentType = ((List.ContentTypes.Count > 0) ? List.ContentTypes[0] : null);
						menuItemTemplate = AddNewDocumentMenuItem("New0", string.Empty, displayName, description, text5, (sPContentType != null) ? sPContentType.NewDocumentControl : string.Empty, sPContentType?.RequireClientRenderingOnNew ?? true, isContentType: false);
					}
				}
			}
			else
			{
				string displayName = SPResource.GetString("ButtonTextNewItem");
				string description = SPUtility.FormatStringWithListType(SPResource.GetString("ToolBarMenuItemNewItemDescription"), List, bInLowerCase: true);
				onClickScript = "javascript:NewItem2(event, '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text2) + "')";
				string imageUrl = (bOverLargeIconThreshold ? text4 : text3);
				menuItemTemplate = AddMenuItem("New0", displayName, imageUrl, description, null, onClickScript);
				if (string.IsNullOrEmpty(m_DefaultAction))
				{
					m_DefaultAction = onClickScript;
				}
				if (menuItemTemplate != null)
				{
					menuItemTemplate.RibbonCommand = "NewListItem";
					menuItemTemplate.RibbonCommandValueId = menuItemTemplate.ClientOnClickScript;
					menuItemTemplate.RibbonImage32by32 = "/" + contextLayoutsFolder + "/images/" + text3;
					menuItemTemplate.RibbonImage16by16 = "/" + contextLayoutsFolder + "/images/" + text4;
				}
			}
		}
		else
		{
			IList<SPContentType> list = ((base.RenderContext.RootFolderUrl == null) ? new List<SPContentType>(List.RootFolder.ContentTypeOrder) : new List<SPContentType>(List.ParentWeb.GetFolder(base.RenderContext.RootFolderPath).ContentTypeOrder));
			int num = 0;
			bOverLargeIconThreshold = list.Count > LargeIconThreshold;
			if (bOverLargeIconThreshold)
			{
				base.MenuTemplateControl.LargeIconMode = false;
			}
			foreach (SPContentType item in list)
			{
				if ((item.Id.IsFolder && flag && !item.Id.IsChildOf(SPBuiltInContentTypeId.DocumentSet)) || (item.Id.IsFolder && flag3 && Web.Site.CompatibilityLevel == 14) || (flag2 && HideInDiscussion(base.RenderContext.ViewContext.View, item)) || item.Name == "_Hidden" || item.Hidden || (item.Id.IsChildOf(SitePagesFeatureReceiver.SitePageContentTypeId) && (SPContext.Current == null || !SPContext.Current.SiteSubscription.IsSitePagesEnabledOnSiteSubscription())))
				{
					continue;
				}
				string documentTemplateUrl = item.DocumentTemplateUrl;
				string displayName = item.Name;
				string description2 = ((!string.IsNullOrEmpty(item.Description)) ? item.Description : ((List == null || List.BaseTemplate != SPListTemplateType.DocumentLibrary || !string.IsNullOrEmpty(documentTemplateUrl) || item.Id.IsFolder) ? SPResource.GetString("ToolBarMenuBaseContentTypeDescription", item.Name) : SPResource.GetString("ToolBarNoTemplateMenuBaseContentTypeDescription", item.Name)));
				string text6 = "New" + num.ToString(CultureInfo.InvariantCulture);
				if (!item.Id.IsFolder && List.BaseType == SPBaseType.DocumentLibrary)
				{
					if (!string.IsNullOrEmpty(documentTemplateUrl))
					{
						menuItemTemplate = AddNewDocumentMenuItem(text6, item.Id.ToString(), displayName, description2, documentTemplateUrl, item.NewDocumentControl, item.RequireClientRenderingOnNew, isContentType: true);
					}
					else
					{
						string urlToEncode = base.WebLayoutsPath + "Upload.aspx?List=" + base.ListIdForUrlKeyValue + "&RootFolder=" + text + "&ContentTypeId=" + item.Id.ToString() + "&Source=" + SPHttpUtility.UrlKeyValueEncode(Web.Site.MakeFullUrl(SPRibbon.OriginalServerRelativeRequestUrl));
						onClickScript = "javascript:EditItem2(event, '" + SPHttpUtility.EcmaScriptStringLiteralEncode(urlToEncode) + "')";
						string imageUrl2 = "MenuNewDocument.gif";
						MenuItemTemplate menuItemTemplate2 = base.AddMenuItem(text6, displayName, imageUrl2, description2, null, onClickScript, SPBasePermissions.AddListItems, PermissionContext.CurrentFolder);
						menuItemTemplate2.MenuGroupId = 100;
						if (menuItemTemplate2 != null)
						{
							menuItemTemplate2.RibbonCommand = "NewDocument";
							menuItemTemplate2.RibbonCommandValueId = menuItemTemplate2.ClientOnClickScript;
							if (string.IsNullOrEmpty(menuItemTemplate2.RibbonImage32by32))
							{
								menuItemTemplate2.RibbonImage32by32 = "/" + contextLayoutsFolder + "/images/MenuNewItem.gif";
							}
							if (string.IsNullOrEmpty(menuItemTemplate2.RibbonImage16by16))
							{
								menuItemTemplate2.RibbonImage16by16 = "/" + contextLayoutsFolder + "/images/newitem.gif";
							}
						}
					}
				}
				else
				{
					string urlToEncode = text2 + "&ContentTypeId=" + item.Id.ToString();
					onClickScript = "javascript:NewItem2(event, '" + SPHttpUtility.EcmaScriptStringLiteralEncode(urlToEncode) + "')";
					if (item.Id.IsFolder)
					{
						SPContentTypeId id = new SPContentTypeId("0x0120D520A8");
						if (flag2)
						{
							text3 = "MenuNewDiscussion.gif";
							text4 = "nfolder.gif";
						}
						else if (item.Id.IsChildOf(id))
						{
							text3 = "NewVideoSet32.png";
							text4 = "NewVideoSet16.png";
						}
						else if (item.Id.IsChildOf(SPBuiltInContentTypeId.DocumentSet))
						{
							text3 = "NewDocumentSet32.png";
							text4 = "NewDocumentSet16.png";
						}
						else
						{
							text3 = "MenuNewFolder.gif";
							text4 = "nfolder.gif";
						}
					}
					else
					{
						text3 = "MenuNewItem.gif";
						text4 = "newitem.gif";
					}
					string imageUrl3 = (bOverLargeIconThreshold ? text4 : text3);
					menuItemTemplate = AddMenuItem(text6, displayName, imageUrl3, description2, null, onClickScript);
					if (menuItemTemplate != null)
					{
						if (List.BaseType == SPBaseType.DocumentLibrary)
						{
							menuItemTemplate.RibbonCommand = "NewDocument";
						}
						else
						{
							menuItemTemplate.RibbonCommand = "NewListItem";
						}
						menuItemTemplate.RibbonImage32by32 = "/" + contextLayoutsFolder + "/images/" + text3;
						menuItemTemplate.RibbonImage16by16 = "/" + contextLayoutsFolder + "/images/" + text4;
						menuItemTemplate.RibbonCommandValueId = menuItemTemplate.ClientOnClickScript;
					}
					if (string.IsNullOrEmpty(m_DefaultAction))
					{
						m_DefaultAction = onClickScript;
					}
				}
				num++;
			}
		}
		onClickScript = "javascript:";
		if (List.EnableFolderCreation && !flag2 && !flag && (!flag3 || Web.Site.CompatibilityLevel != 14))
		{
			string displayName = (List.ContentTypesEnabled ? SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextNewFolderInListWithContentTypes")) : SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextNewFolder")));
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CreateSharedFolderDialog) && Web.UIVersion >= 15 && base.RenderContext.List.BaseType == SPBaseType.DocumentLibrary)
			{
				Control parent = Parent;
				while (parent != null && !(parent is ListViewWebPart) && !(parent is XsltListViewWebPart))
				{
					parent = parent.Parent;
				}
				if (parent is XsltListViewWebPart)
				{
					string value = null;
					if (SPContext.Current != null && SPContext.Current.HasRemoteContext)
					{
						value = base.RenderContext.QueryStringRootFolderUrl;
						if (string.IsNullOrEmpty(value))
						{
							SPListItem listItem = SPContext.Current.GetRemoteContext().ListItem;
							if (listItem != null && listItem.Folder != null)
							{
								value = SPResourcePath.GetDecodedUrlOrDefault(listItem.Folder.ServerRelativePath);
							}
						}
					}
					if (string.IsNullOrEmpty(value))
					{
						value = base.RenderContext.RootFolderUrl;
					}
					string scriptLiteralToEncode = ((base.RenderContext.CurrentPageComponent == null) ? string.Empty : base.RenderContext.CurrentPageComponent.Id);
					onClickScript = "if(!IsInIframe()) { registerCssLink('" + SPUtility.MakeBrowserCacheSafeLayoutsUrl("styles/qcb.css", localizable: true) + "');EnsureScriptParams('createsharedfolderdialog.js', 'DisplayCreateSharedFolderDialog', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode) + "', '" + SPHttpUtility.EcmaScriptStringLiteralEncode("Ribbon") + "');} else ";
				}
			}
			onClickScript = onClickScript + "NewItem2(event, '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text2 + "&Type=1") + "')";
			string description = SPUtility.FormatStringWithListType(SPResource.GetString("ButtonTextNewFolderDescription"), List, bInLowerCase: true);
			MenuItemTemplate menuItemTemplate3 = base.AddMenuItem("NewFolder", displayName, bOverLargeIconThreshold ? "nfolder.gif" : "MenuNewFolder.gif", description, null, onClickScript, SPBasePermissions.AddListItems, PermissionContext.CurrentFolder);
			if (menuItemTemplate3 != null)
			{
				menuItemTemplate3.RibbonCommand = "NewFolder";
			}
			menuItemTemplate3.MenuGroupId = 200;
			menuItemTemplate3.UseShortId = true;
		}
		if (base.MenuTemplateControl is FeatureMenuTemplate)
		{
			FeatureMenuTemplate featureMenuTemplate = base.MenuTemplateControl as FeatureMenuTemplate;
			featureMenuTemplate.FeatureScope = "Site";
			featureMenuTemplate.Location = "Microsoft.SharePoint.StandardMenu";
			featureMenuTemplate.GroupId = "NewMenu";
		}
		base.MenuTemplateControl.EnableSorting = false;
		base.MenuControl.ID = "NewMenu";
		base.MenuControl.UseShortId = true;
	}

	private MenuItemTemplate AddNewDocumentMenuItem(string itemId, string contentTypeId, string displayName, string description, string documentTemplate, string progId, bool preferClientRenderingOnNew, bool isContentType)
	{
		MenuItemTemplate menuItemTemplate = null;
		if (progId == null)
		{
			progId = string.Empty;
		}
		string text = string.Empty;
		string text2 = string.Empty;
		string serverRelativeUrlFromUrl = base.RenderContext.Web.GetServerRelativeUrlFromUrl(base.RenderContext.RootFolderUrl);
		string serverRelativeUrlFromUrl2 = List.ParentWeb.GetServerRelativeUrlFromUrl(List.RootFolderUrl);
		if (serverRelativeUrlFromUrl != null && serverRelativeUrlFromUrl2 != null && serverRelativeUrlFromUrl.Length > serverRelativeUrlFromUrl2.Length)
		{
			text2 = serverRelativeUrlFromUrl.Substring(serverRelativeUrlFromUrl2.Length + 1);
		}
		string text3 = SPHttpUtility.UrlKeyValueEncode(base.RenderContext.RootFolderUrl);
		string text4 = (isContentType ? documentTemplate : ((!documentTemplate.StartsWith("/")) ? ("/" + documentTemplate) : documentTemplate));
		string strIconUrl = "newdoc.gif";
		string strIconUrl2 = "MenuNewDocument.gif";
		if (text4.EndsWith("/Forms/_basicpage.htm"))
		{
			text = base.WebLayoutsPath + "bpcf.aspx?List=" + base.ListIdForUrlKeyValue + "&Source=" + SPHttpUtility.UrlKeyValueEncode(SPHttpUtility.UrlPathEncodeEx(base.RenderContext.ViewContext.RedirectUrl, allowHashParameter: true));
			if (!string.IsNullOrEmpty(text2))
			{
				text = text + "&FolderName=" + SPHttpUtility.UrlKeyValueEncode(text2);
			}
			menuItemTemplate = AddMenuItem(itemId, displayName, bOverLargeIconThreshold ? strIconUrl : strIconUrl2, description, text, null);
		}
		else if (text4.EndsWith("/Forms/_webpartpage.htm"))
		{
			text = base.WebLayoutsPath + "spcf.aspx?List=" + base.ListIdForUrlKeyValue + "&Source=" + SPHttpUtility.UrlKeyValueEncode(SPHttpUtility.UrlPathEncodeEx(base.RenderContext.ViewContext.RedirectUrl, allowHashParameter: true));
			if (!string.IsNullOrEmpty(text2))
			{
				text = text + "&FolderName=" + SPHttpUtility.UrlKeyValueEncode(text2);
			}
			menuItemTemplate = AddMenuItem(itemId, displayName, bOverLargeIconThreshold ? strIconUrl : strIconUrl2, description, text, null);
		}
		else if (text4.Length > "/_layouts/".Length + ".aspx".Length && text4.StartsWith("/_layouts/", StringComparison.OrdinalIgnoreCase) && (text4.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase) || text4.IndexOf(".aspx?", StringComparison.OrdinalIgnoreCase) >= 0))
		{
			string text5 = "?";
			if (!text4.EndsWith(".aspx"))
			{
				text5 = "&";
			}
			int length = s_LayoutsFolderRegex.Match(text4).Length;
			string text6 = text4.Substring(length);
			string urlToEncode = (string.IsNullOrWhiteSpace(SPRibbon.OriginalServerRelativeRequestUrl) ? base.RenderContext.ViewContext.RedirectUrl : SPRibbon.OriginalServerRelativeRequestUrl);
			text = base.WebLayoutsPath + text6 + text5 + "List=" + base.ListIdForUrlKeyValue + "&RootFolder=" + text3 + "&ContentTypeId=" + contentTypeId + "&Source=" + SPHttpUtility.UrlKeyValueEncode(SPHttpUtility.UrlPathEncodeEx(urlToEncode, allowHashParameter: true));
			SPContentTypeId parent = new SPContentTypeId(contentTypeId).Parent;
			bool flag = false;
			if (text6.StartsWith("upload", StringComparison.OrdinalIgnoreCase))
			{
				int num = text6.IndexOf('/');
				if (num == -1)
				{
					flag = true;
				}
			}
			if (parent == SPBuiltInContentTypeId.LinkToDocument || parent == SPBuiltInContentTypeId.Picture || flag)
			{
				string onClickScript = "NewItem2(event, '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "')";
				menuItemTemplate = AddMenuItem(itemId, displayName, bOverLargeIconThreshold ? strIconUrl : strIconUrl2, description, null, onClickScript);
			}
			else
			{
				menuItemTemplate = AddMenuItem(itemId, displayName, bOverLargeIconThreshold ? strIconUrl : strIconUrl2, description, text, null);
			}
		}
		else
		{
			if (!List.DoesUserHavePermissionsForUI(SPBasePermissions.UseClientIntegration))
			{
				return null;
			}
			if (string.IsNullOrEmpty(text4))
			{
				text4 = "Word.Document.8";
			}
			else if (isContentType)
			{
				if (text4.StartsWith("/"))
				{
					text4 = List.ParentWeb.Site.MakeFullUrl(text4);
				}
			}
			else
			{
				text4 = List.ParentWeb.Url + text4;
			}
			string strProgID = "";
			if (text4.EndsWith(".xml") && List.BaseTemplate == SPListTemplateType.XMLForm)
			{
				strProgID = "InfoPath.Document";
			}
			SPUtility.GetIconAndControl(Web, text4, strProgID, IconSize.Size16, out strIconUrl, out var strOpenControl, out var strOpenApp);
			SPUtility.GetIconAndControl(Web, text4, strProgID, IconSize.Size32, out strIconUrl2, out strOpenControl);
			string imageUrl = (bOverLargeIconThreshold ? strIconUrl : strIconUrl2);
			string scriptLiteralToEncode = Web.Site.MakeFullUrl(base.RenderContext.RootFolderUrl);
			string value = SPUtility.MapToServerFileRedirect(Web, text4, "");
			string value2 = SPUtility.MapToServerFileRedirect(Web, text4, "", 1);
			bool flag2 = List.BaseTemplate == SPListTemplateType.XMLForm;
			bool flag3 = !string.IsNullOrEmpty(value2) && List.DefaultItemOpen != DefaultItemOpen.PreferClient;
			if (List.BaseTemplate == SPListTemplateType.XMLForm && text4.EndsWith(".xsn") && List.DefaultItemOpen == DefaultItemOpen.PreferClient)
			{
				preferClientRenderingOnNew = true;
			}
			bool flag4 = !preferClientRenderingOnNew && !string.IsNullOrEmpty(value);
			StringBuilder stringBuilder = new StringBuilder();
			if (flag3 || flag4)
			{
				if (!string.IsNullOrEmpty(progId))
				{
					strOpenControl = progId;
				}
				progId = string.Empty;
				stringBuilder.Append("CoreInvoke('createNewDocumentWithRedirect2',event,'");
			}
			else if (progId.Length > 0)
			{
				stringBuilder.Append("CoreInvoke('createNewDocumentWithProgID2Ex',event,'");
			}
			else
			{
				stringBuilder.Append("CoreInvoke('createNewDocumentWithProgIDEx',event,'");
			}
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(text4));
			stringBuilder.Append("', '");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode));
			stringBuilder.Append("', '");
			if (progId.Length > 0)
			{
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(progId));
				stringBuilder.Append("', '");
			}
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(strOpenControl));
			stringBuilder.Append("', ");
			if (flag2)
			{
				stringBuilder.Append("true");
			}
			else
			{
				stringBuilder.Append("false");
			}
			if (flag3 || flag4)
			{
				stringBuilder.Append(", '");
				if (flag3)
				{
					stringBuilder.Append(value2);
					stringBuilder.Append("', ");
					stringBuilder.Append("true");
				}
				else
				{
					stringBuilder.Append(value);
					stringBuilder.Append("', ");
					stringBuilder.Append("false");
				}
				stringBuilder.Append(", ");
				stringBuilder.Append(((int)List.DefaultItemOpen).ToString(CultureInfo.InvariantCulture));
			}
			stringBuilder.Append(", '");
			stringBuilder.Append(strOpenApp);
			stringBuilder.Append("')");
			if (string.IsNullOrEmpty(m_DefaultAction))
			{
				m_DefaultAction = stringBuilder.ToString();
			}
			menuItemTemplate = AddMenuItem(itemId, displayName, imageUrl, description, null, stringBuilder.ToString());
		}
		if (string.IsNullOrEmpty(m_DefaultAction) && !string.IsNullOrEmpty(text))
		{
			string scriptLiteralToEncode2 = SPHttpUtility.UrlPathEncodeEx(SPUtility.GetServerRelativeUrlFromPrefixedUrl(text), allowHashParameter: true);
			m_DefaultAction = "STSNavigate('" + SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode2) + "')";
		}
		if (menuItemTemplate != null)
		{
			menuItemTemplate.RibbonCommand = "NewDocument";
			menuItemTemplate.RibbonCommandValueId = menuItemTemplate.ClientOnClickScript;
			menuItemTemplate.RibbonImage16by16 = "/" + SPUtility.ContextLayoutsFolder + "/images/" + strIconUrl;
			menuItemTemplate.RibbonImage32by32 = "/" + SPUtility.ContextLayoutsFolder + "/images/" + strIconUrl2;
		}
		return menuItemTemplate;
	}

	public override MenuItemTemplate AddMenuItem(string id, string displayName, string imageUrl, string description, string navigateUrl, string onClickScript)
	{
		MenuItemTemplate menuItemTemplate = base.AddMenuItem(id, displayName, imageUrl, description, navigateUrl, onClickScript);
		menuItemTemplate.MenuGroupId = 100;
		menuItemTemplate.Permissions = SPBasePermissions.AddListItems;
		menuItemTemplate.PermissionContext = PermissionContext.CurrentFolder;
		menuItemTemplate.UseShortId = true;
		return menuItemTemplate;
	}

	internal static bool HideInDiscussion(SPView view, SPContentType ct)
	{
		if (ct.Id.Parent == SPBuiltInContentTypeId.Message)
		{
			return true;
		}
		if (ct.Id.Parent == SPBuiltInContentTypeId.Discussion && view != null && view.IncludeRootFolder)
		{
			return true;
		}
		return false;
	}

	protected override void SetMenuItemProperties()
	{
		if (base.DoclibExplorerView)
		{
			Visible = false;
		}
		base.SetMenuItemProperties();
	}
}
