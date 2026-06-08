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

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002365 RID: 9061
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class NewMenu : ToolBarMenuButton
	{
		// Token: 0x170069DB RID: 27099
		// (get) Token: 0x060162E3 RID: 90851 RVA: 0x0087D30C File Offset: 0x0087B50C
		public override string Text
		{
			get
			{
				return SPHttpUtility.NoEncode(SPResource.GetString("ToolBarNewMenu", new object[0]));
			}
		}

		// Token: 0x060162E4 RID: 90852 RVA: 0x0087D324 File Offset: 0x0087B524
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (this.List.BaseType == SPBaseType.Survey)
			{
				string text = this.List.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
				string text2 = 8.ToString(CultureInfo.InvariantCulture);
				string text3 = string.Concat(new string[]
				{
					this.Web.ServerRelativeUrl,
					(this.Web.ServerRelativeUrl[this.Web.ServerRelativeUrl.Length - 1] == '/') ? "" : "/",
					SPUtility.ContextLayoutsFolder,
					"/listform.aspx?ListId=",
					SPHttpUtility.UrlKeyValueEncode(text),
					"&PageType=",
					text2
				});
				string @string = SPResource.GetString("ToolBarMenuRespondToSurvey", new object[0]);
				SPLinkButton splinkButton = new SPLinkButton();
				splinkButton.ID = "diidIONewItem";
				splinkButton.Text = @string;
				splinkButton.ToolTip = @string;
				splinkButton.OnClientClick = "javascript:NewItem2(event, '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text3) + "');return false;";
				splinkButton.ImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/NewItem.gif";
				splinkButton.HoverCellActiveCssClass = "ms-buttonactivehover";
				splinkButton.HoverCellInActiveCssClass = "ms-buttoninactivehover";
				splinkButton.Permissions = SPBasePermissions.AddListItems;
				splinkButton.PermissionContext = PermissionContext.CurrentFolder;
				splinkButton.RenderContext = base.RenderContext;
				splinkButton.AccessKey = (string)HttpContext.GetGlobalResourceObject("wss", "tb_NewMenu_AK", CultureInfo.CurrentUICulture);
				this.Controls.Add(splinkButton);
				return;
			}
			base.CreateChildControls();
			if (!string.IsNullOrEmpty(this.m_DefaultAction))
			{
				base.MenuControl.MenuFormat = MenuFormat.ArrowSplitButton;
				base.MenuControl.ClientOnClickScript = this.m_DefaultAction;
				base.MenuControl.HoverCellInActiveCssClass = "ms-splitbutton";
				base.MenuControl.HoverCellActiveCssClass = "ms-splitbuttonhover";
			}
		}

		// Token: 0x060162E5 RID: 90853 RVA: 0x0087D514 File Offset: 0x0087B714
		internal static string NewFormUrl(SPList list, SPContext renderContext)
		{
			SPHttpUtility.UrlKeyValueEncode(renderContext.RootFolderUrl);
			string text = list.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
			string text2 = 8.ToString(CultureInfo.InvariantCulture);
			string contextLayoutsFolder = SPUtility.ContextLayoutsFolder;
			string text3 = string.Concat(new string[]
			{
				list.ParentWeb.ServerRelativeUrl,
				(list.ParentWeb.ServerRelativeUrl.Length == 1) ? "" : "/",
				contextLayoutsFolder,
				"/listform.aspx?ListId=",
				SPHttpUtility.UrlKeyValueEncode(text),
				"&PageType=",
				text2
			});
			return SPUtilityInternal.AppendQueryStringParameterToUrl(text3, "RootFolder", renderContext.RootFolderUrl);
		}

		// Token: 0x060162E6 RID: 90854 RVA: 0x0087D5DC File Offset: 0x0087B7DC
		protected override void AddMenuItems()
		{
			string text = SPHttpUtility.UrlKeyValueEncode(base.RenderContext.RootFolderUrl);
			string contextLayoutsFolder = SPUtility.ContextLayoutsFolder;
			string text2 = NewMenu.NewFormUrl(this.List, base.RenderContext);
			ViewType viewType = base.RenderContext.ViewContext.ViewType;
			bool flag = false;
			try
			{
				flag = base.RenderContext.ViewContext.View != null && (base.RenderContext.ViewContext.View.Scope == SPViewScope.FilesOnly || base.RenderContext.ViewContext.View.Scope == SPViewScope.Recursive);
			}
			catch (ArgumentException)
			{
			}
			bool flag2 = this.List.BaseTemplate == SPListTemplateType.DiscussionBoard;
			bool flag3 = this.List.ContentTypesEnabled && base.RenderContext.ViewContext.FolderContentTypeId.IsChildOf(SPBuiltInContentTypeId.DocumentSet);
			base.MenuTemplateControl.LargeIconMode = true;
			string text3 = "MenuNewItem.gif";
			string text4 = "newitem.gif";
			string text9;
			if (!this.List.ContentTypesEnabled)
			{
				if (this.List.BaseType == SPBaseType.DocumentLibrary)
				{
					if (this.List.BaseTemplate == SPListTemplateType.WebPageLibrary)
					{
						string text5 = this.Web.GetServerRelativeUrlFromUrl(contextLayoutsFolder + "/CreateWebPage.aspx");
						string text6 = SPResource.GetString("ToolBarMenuItemNewPage", new object[0]);
						string text7 = SPUtility.FormatStringWithListType(SPResource.GetString("ToolBarMenuItemNewPageDescription", new object[0]), this.List, true);
						string text8 = this.Web.GetServerRelativeUrlFromUrl(contextLayoutsFolder + "/CreateWebPage.aspx?List=") + base.ListIdForUrlKeyValue + "&RootFolder=" + text;
						text8 = SPHttpUtility.UrlPathEncodeEx(text8, true);
						text9 = "javascript:OpenCreateWebPageDialog('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text8) + "')";
						MenuItemTemplate menuItemTemplate = this.AddMenuItem("New0", text6, "MenuNewItem.gif", text7, null, text9);
						if (menuItemTemplate != null)
						{
							menuItemTemplate.RibbonCommand = "NewDocument";
							menuItemTemplate.RibbonCommandValueId = menuItemTemplate.ClientOnClickScript;
							menuItemTemplate.RibbonImage32by32 = "/" + contextLayoutsFolder + "/images/" + text3;
							menuItemTemplate.RibbonImage16by16 = "/" + contextLayoutsFolder + "/images/" + text4;
						}
						if (string.IsNullOrEmpty(this.m_DefaultAction))
						{
							this.m_DefaultAction = "OpenCreateWebPageDialog('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text8) + "');";
						}
					}
					else
					{
						string text5 = ((SPDocumentLibrary)this.List).DocumentTemplateUrl;
						if (!string.IsNullOrEmpty(text5))
						{
							string text6 = SPResource.GetString("ToolBarMenuItemNewDocument", new object[0]);
							string text7 = SPUtility.FormatStringWithListType(SPResource.GetString("ToolBarMenuItemNewDocumentDescription", new object[0]), this.List, true);
							SPContentType spcontentType = ((this.List.ContentTypes.Count > 0) ? this.List.ContentTypes[0] : null);
							MenuItemTemplate menuItemTemplate = this.AddNewDocumentMenuItem("New0", string.Empty, text6, text7, text5, (spcontentType != null) ? spcontentType.NewDocumentControl : string.Empty, spcontentType == null || spcontentType.RequireClientRenderingOnNew, false);
						}
					}
				}
				else
				{
					string text6 = SPResource.GetString("ButtonTextNewItem", new object[0]);
					string text7 = SPUtility.FormatStringWithListType(SPResource.GetString("ToolBarMenuItemNewItemDescription", new object[0]), this.List, true);
					text9 = "javascript:NewItem2(event, '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text2) + "')";
					string text10 = (this.bOverLargeIconThreshold ? text4 : text3);
					MenuItemTemplate menuItemTemplate = this.AddMenuItem("New0", text6, text10, text7, null, text9);
					if (string.IsNullOrEmpty(this.m_DefaultAction))
					{
						this.m_DefaultAction = text9;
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
				IList<SPContentType> list;
				if (base.RenderContext.RootFolderUrl != null)
				{
					list = new List<SPContentType>(this.List.ParentWeb.GetFolder(base.RenderContext.RootFolderPath).ContentTypeOrder);
				}
				else
				{
					list = new List<SPContentType>(this.List.RootFolder.ContentTypeOrder);
				}
				int num = 0;
				this.bOverLargeIconThreshold = list.Count > this.LargeIconThreshold;
				if (this.bOverLargeIconThreshold)
				{
					base.MenuTemplateControl.LargeIconMode = false;
				}
				foreach (SPContentType spcontentType2 in list)
				{
					if ((!spcontentType2.Id.IsFolder || !flag || spcontentType2.Id.IsChildOf(SPBuiltInContentTypeId.DocumentSet)) && (!spcontentType2.Id.IsFolder || !flag3 || this.Web.Site.CompatibilityLevel != 14) && (!flag2 || !NewMenu.HideInDiscussion(base.RenderContext.ViewContext.View, spcontentType2)) && !(spcontentType2.Name == "_Hidden") && !spcontentType2.Hidden && (!spcontentType2.Id.IsChildOf(SitePagesFeatureReceiver.SitePageContentTypeId) || (SPContext.Current != null && SPContext.Current.SiteSubscription.IsSitePagesEnabledOnSiteSubscription())))
					{
						string documentTemplateUrl = spcontentType2.DocumentTemplateUrl;
						string text6 = spcontentType2.Name;
						string text11;
						if (string.IsNullOrEmpty(spcontentType2.Description))
						{
							if (this.List != null && this.List.BaseTemplate == SPListTemplateType.DocumentLibrary && string.IsNullOrEmpty(documentTemplateUrl) && !spcontentType2.Id.IsFolder)
							{
								text11 = SPResource.GetString("ToolBarNoTemplateMenuBaseContentTypeDescription", new object[] { spcontentType2.Name });
							}
							else
							{
								text11 = SPResource.GetString("ToolBarMenuBaseContentTypeDescription", new object[] { spcontentType2.Name });
							}
						}
						else
						{
							text11 = spcontentType2.Description;
						}
						string text12 = "New" + num.ToString(CultureInfo.InvariantCulture);
						if (!spcontentType2.Id.IsFolder && this.List.BaseType == SPBaseType.DocumentLibrary)
						{
							if (!string.IsNullOrEmpty(documentTemplateUrl))
							{
								MenuItemTemplate menuItemTemplate = this.AddNewDocumentMenuItem(text12, spcontentType2.Id.ToString(), text6, text11, documentTemplateUrl, spcontentType2.NewDocumentControl, spcontentType2.RequireClientRenderingOnNew, true);
							}
							else
							{
								string text8 = string.Concat(new string[]
								{
									base.WebLayoutsPath,
									"Upload.aspx?List=",
									base.ListIdForUrlKeyValue,
									"&RootFolder=",
									text,
									"&ContentTypeId=",
									spcontentType2.Id.ToString(),
									"&Source=",
									SPHttpUtility.UrlKeyValueEncode(this.Web.Site.MakeFullUrl(SPRibbon.OriginalServerRelativeRequestUrl))
								});
								text9 = "javascript:EditItem2(event, '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text8) + "')";
								string text13 = "MenuNewDocument.gif";
								MenuItemTemplate menuItemTemplate2 = base.AddMenuItem(text12, text6, text13, text11, null, text9, SPBasePermissions.AddListItems, PermissionContext.CurrentFolder);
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
							string text8 = text2 + "&ContentTypeId=" + spcontentType2.Id.ToString();
							text9 = "javascript:NewItem2(event, '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text8) + "')";
							if (spcontentType2.Id.IsFolder)
							{
								SPContentTypeId spcontentTypeId = new SPContentTypeId("0x0120D520A8");
								if (flag2)
								{
									text3 = "MenuNewDiscussion.gif";
									text4 = "nfolder.gif";
								}
								else if (spcontentType2.Id.IsChildOf(spcontentTypeId))
								{
									text3 = "NewVideoSet32.png";
									text4 = "NewVideoSet16.png";
								}
								else if (spcontentType2.Id.IsChildOf(SPBuiltInContentTypeId.DocumentSet))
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
							string text14 = (this.bOverLargeIconThreshold ? text4 : text3);
							MenuItemTemplate menuItemTemplate = this.AddMenuItem(text12, text6, text14, text11, null, text9);
							if (menuItemTemplate != null)
							{
								if (this.List.BaseType == SPBaseType.DocumentLibrary)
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
							if (string.IsNullOrEmpty(this.m_DefaultAction))
							{
								this.m_DefaultAction = text9;
							}
						}
						num++;
					}
				}
			}
			text9 = "javascript:";
			if (this.List.EnableFolderCreation && !flag2 && !flag && (!flag3 || this.Web.Site.CompatibilityLevel != 14))
			{
				string text6;
				if (!this.List.ContentTypesEnabled)
				{
					text6 = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextNewFolder", new object[0]));
				}
				else
				{
					text6 = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextNewFolderInListWithContentTypes", new object[0]));
				}
				if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CreateSharedFolderDialog) && this.Web.UIVersion >= 15 && base.RenderContext.List.BaseType == SPBaseType.DocumentLibrary)
				{
					Control control = this.Parent;
					while (control != null && !(control is ListViewWebPart) && !(control is XsltListViewWebPart))
					{
						control = control.Parent;
					}
					if (control is XsltListViewWebPart)
					{
						string text15 = null;
						if (SPContext.Current != null && SPContext.Current.HasRemoteContext)
						{
							text15 = base.RenderContext.QueryStringRootFolderUrl;
							if (string.IsNullOrEmpty(text15))
							{
								SPListItem listItem = SPContext.Current.GetRemoteContext().ListItem;
								if (listItem != null && listItem.Folder != null)
								{
									text15 = SPResourcePath.GetDecodedUrlOrDefault(listItem.Folder.ServerRelativePath);
								}
							}
						}
						if (string.IsNullOrEmpty(text15))
						{
							text15 = base.RenderContext.RootFolderUrl;
						}
						string text16 = ((base.RenderContext.CurrentPageComponent == null) ? string.Empty : base.RenderContext.CurrentPageComponent.Id);
						text9 = string.Concat(new string[]
						{
							"if(!IsInIframe()) { registerCssLink('",
							SPUtility.MakeBrowserCacheSafeLayoutsUrl("styles/qcb.css", true),
							"');EnsureScriptParams('createsharedfolderdialog.js', 'DisplayCreateSharedFolderDialog', '",
							SPHttpUtility.EcmaScriptStringLiteralEncode(text16),
							"', '",
							SPHttpUtility.EcmaScriptStringLiteralEncode("Ribbon"),
							"');} else "
						});
					}
				}
				text9 = text9 + "NewItem2(event, '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text2 + "&Type=1") + "')";
				string text7 = SPUtility.FormatStringWithListType(SPResource.GetString("ButtonTextNewFolderDescription", new object[0]), this.List, true);
				MenuItemTemplate menuItemTemplate3 = base.AddMenuItem("NewFolder", text6, this.bOverLargeIconThreshold ? "nfolder.gif" : "MenuNewFolder.gif", text7, null, text9, SPBasePermissions.AddListItems, PermissionContext.CurrentFolder);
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

		// Token: 0x060162E7 RID: 90855 RVA: 0x0087E210 File Offset: 0x0087C410
		private MenuItemTemplate AddNewDocumentMenuItem(string itemId, string contentTypeId, string displayName, string description, string documentTemplate, string progId, bool preferClientRenderingOnNew, bool isContentType)
		{
			if (progId == null)
			{
				progId = string.Empty;
			}
			string text = string.Empty;
			string text2 = string.Empty;
			string serverRelativeUrlFromUrl = base.RenderContext.Web.GetServerRelativeUrlFromUrl(base.RenderContext.RootFolderUrl);
			string serverRelativeUrlFromUrl2 = this.List.ParentWeb.GetServerRelativeUrlFromUrl(this.List.RootFolderUrl);
			if (serverRelativeUrlFromUrl != null && serverRelativeUrlFromUrl2 != null && serverRelativeUrlFromUrl.Length > serverRelativeUrlFromUrl2.Length)
			{
				text2 = serverRelativeUrlFromUrl.Substring(serverRelativeUrlFromUrl2.Length + 1);
			}
			string text3 = SPHttpUtility.UrlKeyValueEncode(base.RenderContext.RootFolderUrl);
			string text4;
			if (!isContentType)
			{
				if (documentTemplate.StartsWith("/"))
				{
					text4 = documentTemplate;
				}
				else
				{
					text4 = "/" + documentTemplate;
				}
			}
			else
			{
				text4 = documentTemplate;
			}
			string text5 = "newdoc.gif";
			string text6 = "MenuNewDocument.gif";
			MenuItemTemplate menuItemTemplate;
			if (text4.EndsWith("/Forms/_basicpage.htm"))
			{
				text = string.Concat(new string[]
				{
					base.WebLayoutsPath,
					"bpcf.aspx?List=",
					base.ListIdForUrlKeyValue,
					"&Source=",
					SPHttpUtility.UrlKeyValueEncode(SPHttpUtility.UrlPathEncodeEx(base.RenderContext.ViewContext.RedirectUrl, true))
				});
				if (!string.IsNullOrEmpty(text2))
				{
					text = text + "&FolderName=" + SPHttpUtility.UrlKeyValueEncode(text2);
				}
				menuItemTemplate = this.AddMenuItem(itemId, displayName, this.bOverLargeIconThreshold ? text5 : text6, description, text, null);
			}
			else if (text4.EndsWith("/Forms/_webpartpage.htm"))
			{
				text = string.Concat(new string[]
				{
					base.WebLayoutsPath,
					"spcf.aspx?List=",
					base.ListIdForUrlKeyValue,
					"&Source=",
					SPHttpUtility.UrlKeyValueEncode(SPHttpUtility.UrlPathEncodeEx(base.RenderContext.ViewContext.RedirectUrl, true))
				});
				if (!string.IsNullOrEmpty(text2))
				{
					text = text + "&FolderName=" + SPHttpUtility.UrlKeyValueEncode(text2);
				}
				menuItemTemplate = this.AddMenuItem(itemId, displayName, this.bOverLargeIconThreshold ? text5 : text6, description, text, null);
			}
			else if (text4.Length > "/_layouts/".Length + ".aspx".Length && text4.StartsWith("/_layouts/", StringComparison.OrdinalIgnoreCase) && (text4.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase) || text4.IndexOf(".aspx?", StringComparison.OrdinalIgnoreCase) >= 0))
			{
				string text7 = "?";
				if (!text4.EndsWith(".aspx"))
				{
					text7 = "&";
				}
				int length = NewMenu.s_LayoutsFolderRegex.Match(text4).Length;
				string text8 = text4.Substring(length);
				string text9 = (string.IsNullOrWhiteSpace(SPRibbon.OriginalServerRelativeRequestUrl) ? base.RenderContext.ViewContext.RedirectUrl : SPRibbon.OriginalServerRelativeRequestUrl);
				text = string.Concat(new string[]
				{
					base.WebLayoutsPath,
					text8,
					text7,
					"List=",
					base.ListIdForUrlKeyValue,
					"&RootFolder=",
					text3,
					"&ContentTypeId=",
					contentTypeId,
					"&Source=",
					SPHttpUtility.UrlKeyValueEncode(SPHttpUtility.UrlPathEncodeEx(text9, true))
				});
				SPContentTypeId parent = new SPContentTypeId(contentTypeId).Parent;
				bool flag = false;
				if (text8.StartsWith("upload", StringComparison.OrdinalIgnoreCase))
				{
					int num = text8.IndexOf('/');
					if (num == -1)
					{
						flag = true;
					}
				}
				if (parent == SPBuiltInContentTypeId.LinkToDocument || parent == SPBuiltInContentTypeId.Picture || flag)
				{
					string text10 = "NewItem2(event, '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "')";
					menuItemTemplate = this.AddMenuItem(itemId, displayName, this.bOverLargeIconThreshold ? text5 : text6, description, null, text10);
				}
				else
				{
					menuItemTemplate = this.AddMenuItem(itemId, displayName, this.bOverLargeIconThreshold ? text5 : text6, description, text, null);
				}
			}
			else
			{
				if (!this.List.DoesUserHavePermissionsForUI(SPBasePermissions.UseClientIntegration))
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
						text4 = this.List.ParentWeb.Site.MakeFullUrl(text4);
					}
				}
				else
				{
					text4 = this.List.ParentWeb.Url + text4;
				}
				string text11 = "";
				if (text4.EndsWith(".xml") && this.List.BaseTemplate == SPListTemplateType.XMLForm)
				{
					text11 = "InfoPath.Document";
				}
				string text12;
				string text13;
				SPUtility.GetIconAndControl(this.Web, text4, text11, IconSize.Size16, out text5, out text12, out text13);
				SPUtility.GetIconAndControl(this.Web, text4, text11, IconSize.Size32, out text6, out text12);
				string text14 = (this.bOverLargeIconThreshold ? text5 : text6);
				string text15 = this.Web.Site.MakeFullUrl(base.RenderContext.RootFolderUrl);
				string text16 = SPUtility.MapToServerFileRedirect(this.Web, text4, "");
				string text17 = SPUtility.MapToServerFileRedirect(this.Web, text4, "", 1);
				bool flag2 = this.List.BaseTemplate == SPListTemplateType.XMLForm;
				bool flag3 = !string.IsNullOrEmpty(text17) && this.List.DefaultItemOpen != DefaultItemOpen.PreferClient;
				if (this.List.BaseTemplate == SPListTemplateType.XMLForm && text4.EndsWith(".xsn") && this.List.DefaultItemOpen == DefaultItemOpen.PreferClient)
				{
					preferClientRenderingOnNew = true;
				}
				bool flag4 = !preferClientRenderingOnNew && !string.IsNullOrEmpty(text16);
				StringBuilder stringBuilder = new StringBuilder();
				if (flag3 || flag4)
				{
					if (!string.IsNullOrEmpty(progId))
					{
						text12 = progId;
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
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(text15));
				stringBuilder.Append("', '");
				if (progId.Length > 0)
				{
					stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(progId));
					stringBuilder.Append("', '");
				}
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(text12));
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
						stringBuilder.Append(text17);
						stringBuilder.Append("', ");
						stringBuilder.Append("true");
					}
					else
					{
						stringBuilder.Append(text16);
						stringBuilder.Append("', ");
						stringBuilder.Append("false");
					}
					stringBuilder.Append(", ");
					stringBuilder.Append(((int)this.List.DefaultItemOpen).ToString(CultureInfo.InvariantCulture));
				}
				stringBuilder.Append(", '");
				stringBuilder.Append(text13);
				stringBuilder.Append("')");
				if (string.IsNullOrEmpty(this.m_DefaultAction))
				{
					this.m_DefaultAction = stringBuilder.ToString();
				}
				menuItemTemplate = this.AddMenuItem(itemId, displayName, text14, description, null, stringBuilder.ToString());
			}
			if (string.IsNullOrEmpty(this.m_DefaultAction) && !string.IsNullOrEmpty(text))
			{
				string text18 = SPHttpUtility.UrlPathEncodeEx(SPUtility.GetServerRelativeUrlFromPrefixedUrl(text), true);
				this.m_DefaultAction = "STSNavigate('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text18) + "')";
			}
			if (menuItemTemplate != null)
			{
				menuItemTemplate.RibbonCommand = "NewDocument";
				menuItemTemplate.RibbonCommandValueId = menuItemTemplate.ClientOnClickScript;
				menuItemTemplate.RibbonImage16by16 = "/" + SPUtility.ContextLayoutsFolder + "/images/" + text5;
				menuItemTemplate.RibbonImage32by32 = "/" + SPUtility.ContextLayoutsFolder + "/images/" + text6;
			}
			return menuItemTemplate;
		}

		// Token: 0x060162E8 RID: 90856 RVA: 0x0087E9EC File Offset: 0x0087CBEC
		public override MenuItemTemplate AddMenuItem(string id, string displayName, string imageUrl, string description, string navigateUrl, string onClickScript)
		{
			MenuItemTemplate menuItemTemplate = base.AddMenuItem(id, displayName, imageUrl, description, navigateUrl, onClickScript);
			menuItemTemplate.MenuGroupId = 100;
			menuItemTemplate.Permissions = SPBasePermissions.AddListItems;
			menuItemTemplate.PermissionContext = PermissionContext.CurrentFolder;
			menuItemTemplate.UseShortId = true;
			return menuItemTemplate;
		}

		// Token: 0x060162E9 RID: 90857 RVA: 0x0087EA28 File Offset: 0x0087CC28
		internal static bool HideInDiscussion(SPView view, SPContentType ct)
		{
			return ct.Id.Parent == SPBuiltInContentTypeId.Message || (ct.Id.Parent == SPBuiltInContentTypeId.Discussion && view != null && view.IncludeRootFolder);
		}

		// Token: 0x170069DC RID: 27100
		// (get) Token: 0x060162EA RID: 90858 RVA: 0x0087EA79 File Offset: 0x0087CC79
		// (set) Token: 0x060162EB RID: 90859 RVA: 0x0087EA81 File Offset: 0x0087CC81
		public int LargeIconThreshold
		{
			get
			{
				return this.m_largeIconThreshold;
			}
			set
			{
				this.m_largeIconThreshold = value;
			}
		}

		// Token: 0x170069DD RID: 27101
		// (get) Token: 0x060162EC RID: 90860 RVA: 0x0087EA8C File Offset: 0x0087CC8C
		// (set) Token: 0x060162ED RID: 90861 RVA: 0x0087EAD8 File Offset: 0x0087CCD8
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
				return (dataSource == null || dataSource.HasCreator) && base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x060162EE RID: 90862 RVA: 0x0087EAE1 File Offset: 0x0087CCE1
		protected override void SetMenuItemProperties()
		{
			if (base.DoclibExplorerView)
			{
				this.Visible = false;
			}
			base.SetMenuItemProperties();
		}

		// Token: 0x0400E36F RID: 58223
		internal static Regex s_LayoutsFolderRegex = new Regex("^/_layouts/(\\d{2}/)?", RegexOptions.IgnoreCase | RegexOptions.Compiled);

		// Token: 0x0400E370 RID: 58224
		protected string m_DefaultAction = string.Empty;

		// Token: 0x0400E371 RID: 58225
		private bool bOverLargeIconThreshold;

		// Token: 0x0400E372 RID: 58226
		private int m_largeIconThreshold = 10;
	}
}
