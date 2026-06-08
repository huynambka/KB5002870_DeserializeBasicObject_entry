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

namespace Microsoft.SharePoint.Navigation
{
	// Token: 0x02001D2A RID: 7466
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SPContentMapProvider : SiteMapProvider
	{
		// Token: 0x0601276C RID: 75628 RVA: 0x0071613F File Offset: 0x0071433F
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Initialize(string name, NameValueCollection attributes)
		{
			base.Initialize(name, attributes);
		}

		// Token: 0x0601276D RID: 75629 RVA: 0x0071614C File Offset: 0x0071434C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override SiteMapNode FindSiteMapNode(string rawUrl)
		{
			SiteMapNode siteMapNode = null;
			if (rawUrl == null)
			{
				throw new ArgumentNullException();
			}
			return siteMapNode;
		}

		// Token: 0x0601276E RID: 75630 RVA: 0x00716168 File Offset: 0x00714368
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override SiteMapNode FindSiteMapNode(HttpContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException();
			}
			SPContext spcontext = SPContext.GetContext(context);
			if (spcontext != null && spcontext.HasRemoteContext)
			{
				spcontext = spcontext.GetRemoteContext();
			}
			return this.CreateContextNode(spcontext, true);
		}

		// Token: 0x0601276F RID: 75631 RVA: 0x007161A4 File Offset: 0x007143A4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override SiteMapNode FindSiteMapNodeFromKey(string key)
		{
			SiteMapNode siteMapNode = null;
			if (key == null)
			{
				throw new ArgumentNullException();
			}
			return siteMapNode;
		}

		// Token: 0x06012770 RID: 75632 RVA: 0x007161C0 File Offset: 0x007143C0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override SiteMapNode GetParentNode(SiteMapNode node)
		{
			if (node == null)
			{
				throw new ArgumentNullException();
			}
			SiteMapNode siteMapNode = null;
			SPContext spcontext = ((SPContext.Current != null && SPContext.Current.HasRemoteContext) ? SPContext.Current.GetRemoteContext() : SPContext.Current);
			if (spcontext != null)
			{
				SPSiteMapNode spsiteMapNode = (SPSiteMapNode)node;
				if (spsiteMapNode != null)
				{
					if (spsiteMapNode.Type == SPSiteMapNodeType.Web)
					{
						if (spcontext.Web.NavParentWebId != Guid.Empty)
						{
							SiteMapProvider siteMapProvider = SiteMap.Providers["SPSiteMapProvider"];
							if (siteMapProvider != null)
							{
								siteMapNode = siteMapProvider.GetParentNode(node);
							}
						}
					}
					else
					{
						SPList list = spcontext.List;
						if (list != null)
						{
							switch (spsiteMapNode.Type)
							{
							case SPSiteMapNodeType.List:
							{
								string rootFolder = spsiteMapNode.RootFolder;
								if (rootFolder != null)
								{
									bool flag = rootFolder.StartsWith("/");
									string text = list.RootFolderUrl;
									if (!flag)
									{
										text = spcontext.Site.MakeFullUrl(text);
									}
									int length = text.Length;
									if (rootFolder.Length > length)
									{
										int num = rootFolder.LastIndexOf('/');
										string text2 = null;
										string text3 = spsiteMapNode.Url;
										int num2;
										int num3;
										if (num > length)
										{
											text2 = rootFolder.Substring(0, num);
											string text4 = SPHttpUtility.UrlKeyValueEncode(text2);
											if (SPUtility.LocateUrlKeyValue(text3, "RootFolder", out num2, out num3))
											{
												text3 = text3.Remove(num2, num3 - num2);
												text3 = text3.Insert(num2, text4);
											}
											else
											{
												text3 = text3 + "&RootFolder=" + text4;
											}
										}
										else
										{
											text3 = SPUtility.RemoveUrlKey(text3, "RootFolder");
										}
										text3 = SPUtility.RemoveUrlKey(text3, "FolderCTID");
										if (SPUtility.LocateUrlKeyValue(text3, "Paged", out num2, out num3) || SPUtility.LocateUrlKeyValue(text3, "PagedPrev", out num2, out num3))
										{
											text3 = SPUtility.RemovePagingArgs(text3);
										}
										siteMapNode = this.CreateListNode(spcontext, text3, text2);
										break;
									}
								}
								siteMapNode = SPContentMapProvider.CreateWebNode(this, spcontext.Web, SPSiteMapNodeType.Web);
								break;
							}
							case SPSiteMapNodeType.Item:
							{
								string text5 = list.RootFolderUrl;
								if (!string.IsNullOrEmpty(text5))
								{
									int num4 = text5.LastIndexOf('/');
									if (num4 >= 0)
									{
										text5 = text5.Substring(num4 + 1);
									}
								}
								if (string.Equals(text5, "SitePages"))
								{
									siteMapNode = SPContentMapProvider.CreateWebNode(this, spcontext.Web, SPSiteMapNodeType.Web);
								}
								else
								{
									string text6 = null;
									char c = '?';
									if (spcontext.ItemId != -1 && spcontext.ItemId != 0)
									{
										string text7;
										if (spcontext.PageItemId > 0)
										{
											text7 = SPUtility.OriginalServerRelativeRequestUrl;
										}
										else
										{
											text7 = spcontext.ListItemServerRelativeUrl;
										}
										if (!string.IsNullOrEmpty(text7))
										{
											int num5 = text7.LastIndexOf('/');
											if (num5 >= 0)
											{
												text6 = text7.Substring(0, num5);
											}
										}
									}
									else
									{
										text6 = spcontext.QueryStringRootFolderUrl;
									}
									if (text6 == list.RootFolderUrl)
									{
										text6 = null;
									}
									string text8 = this.GetViewUrlFromSourceUrl(spcontext);
									if (text8 == null)
									{
										bool flag2 = !string.IsNullOrEmpty(text6);
										text8 = this.GetListFormUrl(spcontext.Web, list, PAGETYPE.PAGE_DEFAULTVIEW, flag2);
									}
									else
									{
										text8 = SPUtility.RemoveUrlKey(text8, "FolderCTID");
										text8 = SPUtility.RemoveUrlKey(text8, "RootFolder");
									}
									if (text8.IndexOf('?') > 0)
									{
										c = '&';
									}
									if (!string.IsNullOrEmpty(text6))
									{
										text8 = string.Concat(new object[]
										{
											text8,
											c,
											"RootFolder",
											'=',
											SPHttpUtility.UrlKeyValueEncode(text6)
										});
									}
									siteMapNode = this.CreateListNode(spcontext, text8, text6);
								}
								break;
							}
							case SPSiteMapNodeType.ItemForm:
							{
								string text9 = null;
								int num6 = Math.Max(0, spsiteMapNode.Url.IndexOf('?'));
								if (num6 > 0 && SPUtility.GetUrlKeyValue(spsiteMapNode.Url, "ID") != null)
								{
									try
									{
										if (list.BaseTemplate == SPListTemplateType.WebPageLibrary)
										{
											text9 = spcontext.ListItem.GetValue("FileRef", false).ToString();
										}
										else
										{
											text9 = this.GetListFormUrl(spcontext.Web, list, PAGETYPE.PAGE_DISPLAYFORM, false);
											text9 = text9 + "&" + spsiteMapNode.Url.Substring(num6 + 1);
										}
									}
									catch (ArgumentException)
									{
									}
								}
								if (text9 == null)
								{
									text9 = spsiteMapNode.Url.Substring(0, num6);
								}
								if (this.IsDesignMode(spcontext))
								{
									string text10 = this.GetViewUrlFromSourceUrl(spcontext);
									if (text10 == null)
									{
										text10 = this.GetListFormUrl(spcontext.Web, list, PAGETYPE.PAGE_DEFAULTVIEW, false);
									}
									siteMapNode = this.CreateListNode(spcontext, text10, list.RootFolderUrl);
								}
								else
								{
									siteMapNode = this.CreateFormNode(spcontext, SPControlMode.Display, text9);
								}
								break;
							}
							}
						}
					}
				}
			}
			return siteMapNode;
		}

		// Token: 0x06012771 RID: 75633 RVA: 0x00716640 File Offset: 0x00714840
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override SiteMapNodeCollection GetChildNodes(SiteMapNode node)
		{
			if (node == null)
			{
				throw new ArgumentNullException();
			}
			return new SiteMapNodeCollection();
		}

		// Token: 0x06012772 RID: 75634 RVA: 0x00716660 File Offset: 0x00714860
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override SiteMapNode GetRootNodeCore()
		{
			SiteMapNode siteMapNode = null;
			SPWeb currentContextWeb = SPContentMapProvider.GetCurrentContextWeb();
			if (currentContextWeb != null)
			{
				siteMapNode = SPContentMapProvider.CreateWebNode(this, currentContextWeb, SPSiteMapNodeType.Web);
			}
			return siteMapNode;
		}

		// Token: 0x06012773 RID: 75635 RVA: 0x00716684 File Offset: 0x00714884
		internal SiteMapNode CreateContextNode(SPContext spContext, bool bIncludeForm)
		{
			SiteMapNode siteMapNode = null;
			SPWeb web = spContext.Web;
			SPList list = spContext.List;
			SPControlMode formMode = spContext.FormContext.FormMode;
			bool flag = list != null && list.BaseType == SPBaseType.Survey;
			if ((bIncludeForm && formMode == SPControlMode.Edit && !flag) || (this.IsDesignMode(spContext) && formMode == SPControlMode.Display))
			{
				return this.CreateFormNode(spContext, formMode, null);
			}
			int num;
			if (formMode == SPControlMode.New)
			{
				num = -1;
			}
			else
			{
				num = spContext.ItemId;
			}
			if (list != null && num != 0 && (bIncludeForm || num > 0))
			{
				return this.CreateContextNodeForItem(spContext, bIncludeForm, num);
			}
			if (list != null)
			{
				return this.CreateContextNodeForList(spContext, bIncludeForm);
			}
			if (web != null)
			{
				return this.CreateContextNodeForWeb(spContext, bIncludeForm);
			}
			return siteMapNode;
		}

		// Token: 0x06012774 RID: 75636 RVA: 0x00716724 File Offset: 0x00714924
		internal SiteMapNode CreateContextNodeForItem(SPContext spContext, bool bIncludeForm, int idItem)
		{
			SPWeb web = spContext.Web;
			SPList list = spContext.List;
			string text = null;
			string text2 = null;
			if (spContext.PageItemId > 0)
			{
				text2 = spContext.ListItemDisplayName;
			}
			if (spContext.HttpRequestContext != null)
			{
				string value = SPRequestParameterUtility.GetValue<string>(spContext.HttpRequestContext.Request, "SiteMapTitle");
				if (!string.IsNullOrEmpty(value))
				{
					text2 = value;
				}
				string text3 = SPRequestParameterUtility.GetValue<string>(spContext.HttpRequestContext.Request, "SiteMapUrl");
				try
				{
					text3 = web.GetServerRelativeUrlFromUrl(text3);
				}
				catch (ArgumentException)
				{
					text3 = string.Empty;
				}
				if (!string.IsNullOrEmpty(text3))
				{
					text = text3;
				}
			}
			if (!bIncludeForm)
			{
				string text4 = spContext.ListItem.GetValue("FileRef", false).ToString();
				if (list.BaseTemplate == SPListTemplateType.WebPageLibrary || text4.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase))
				{
					text = text4;
				}
				else
				{
					try
					{
						text = this.GetListFormUrl(web, list, PAGETYPE.PAGE_DISPLAYFORM, false);
						text = text + "&ID=" + idItem.ToString(NumberFormatInfo.InvariantInfo);
						if (spContext.HttpRequestContext != null)
						{
							string value2 = SPRequestParameterUtility.GetValue<string>(spContext.HttpRequestContext.Request, "Source");
							if (!string.IsNullOrEmpty(value2))
							{
								text = text + "&Source=" + SPHttpUtility.UrlKeyValueEncode(value2);
							}
						}
					}
					catch (ArgumentException)
					{
					}
				}
			}
			return this.CreateItemNode(spContext, web, list, idItem, text, text2);
		}

		// Token: 0x06012775 RID: 75637 RVA: 0x00716888 File Offset: 0x00714A88
		internal SiteMapNode CreateContextNodeForList(SPContext spContext, bool bIncludeForm)
		{
			SPWeb web = spContext.Web;
			SPList list = spContext.List;
			string text = spContext.QueryStringRootFolderUrl;
			if (text == list.RootFolderUrl)
			{
				text = null;
			}
			string text3;
			if (bIncludeForm && spContext.HttpRequestContext != null)
			{
				HttpRequest request = spContext.HttpRequestContext.Request;
				string text2 = ((!SPKillSwitch.IsActivated(SPContentMapProvider.FixRawUrlKillSwitch, "06/08/2017", "FixRawUrlKillSwitch")) ? (request.Path.TrimEnd(new char[] { '/' }) + "?" + request.QueryString) : spContext.HttpRequestContext.Request.RawUrl);
				text3 = DeltaPage.RemoveDeltaQueryParameters(text2);
			}
			else if (web != null && list.ID == web.UserInfoListId)
			{
				text3 = web.GetServerRelativeUrlFromUrl(SPUtility.ContextLayoutsFolder + "/people.aspx", true, false);
			}
			else if (!string.IsNullOrEmpty(text))
			{
				text3 = list.DefaultViewUrl + "?RootFolder=" + SPHttpUtility.UrlKeyValueEncode(text);
			}
			else
			{
				text3 = list.DefaultViewUrl;
			}
			if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(SPContentMapProvider.EncodePathKillSwitch, "03/10/2017", "Use SPResourcePath", SPResourcePathFlight.FlightId.SupportPoundHash2))
			{
				text3 = SPHttpUtility.UrlPathEncode(text3, false);
			}
			return this.CreateListNode(spContext, text3, text);
		}

		// Token: 0x06012776 RID: 75638 RVA: 0x007169C0 File Offset: 0x00714BC0
		internal SiteMapNode CreateContextNodeForWeb(SPContext spContext, bool bIncludeForm)
		{
			SiteMapNode siteMapNode = null;
			SPWeb web = spContext.Web;
			SPList list = spContext.List;
			if (web.Navigation.UseShared || !bIncludeForm)
			{
				siteMapNode = SPContentMapProvider.CreateWebNode(this, web, SPSiteMapNodeType.Web);
			}
			else if (web.UIVersion >= 4 && list == null && spContext.FormContext.FormMode == SPControlMode.Invalid)
			{
				string defaultUrl = web.DefaultUrl;
				string absoluteUri = SPAlternateUrl.ContextUri.AbsoluteUri;
				if (string.Equals(defaultUrl, absoluteUri))
				{
					string @string = SPResource.GetString("NavLinkHome", new object[0]);
					siteMapNode = SPContentMapProvider.CreateDefaultNode(this, web, web.Url, @string);
				}
			}
			return siteMapNode;
		}

		// Token: 0x06012777 RID: 75639 RVA: 0x00716A54 File Offset: 0x00714C54
		internal static SPSiteMapNode CreateSPNodeCore(SiteMapProvider provider, string strId, string urlNode, string strTitle, SPSiteMapNodeType type)
		{
			return new SPSiteMapNode(provider, strId, urlNode, strTitle, null, type)
			{
				ReadOnly = true
			};
		}

		// Token: 0x06012778 RID: 75640 RVA: 0x00716A78 File Offset: 0x00714C78
		private static SPSiteMapNode CreateContentNodeCore(SiteMapProvider provider, SPWeb web, SPList list, int idItem, SPControlMode mode, string urlNode, string strTitle, SPSiteMapNodeType type)
		{
			string contentNodeKey = SPContentMapProvider.GetContentNodeKey(web, list, idItem, mode, type);
			return SPContentMapProvider.CreateSPNodeCore(provider, contentNodeKey, urlNode, strTitle, type);
		}

		// Token: 0x06012779 RID: 75641 RVA: 0x00716AA0 File Offset: 0x00714CA0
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
			string text = null;
			SPSiteMapNodeType spsiteMapNodeType;
			if (this.IsDesignMode(spContext))
			{
				if (mode == SPControlMode.Edit)
				{
					text = SPResource.GetString("EditFormName", new object[0]);
				}
				else if (mode == SPControlMode.Display)
				{
					text = SPResource.GetString("DisplayFormName", new object[0]);
				}
				spsiteMapNodeType = SPSiteMapNodeType.ItemForm;
			}
			else if (mode == SPControlMode.Edit)
			{
				text = SPResource.GetString("ButtonTextEditItem", new object[0]);
				spsiteMapNodeType = SPSiteMapNodeType.ItemForm;
			}
			else
			{
				text = this.GetItemTitle(spContext, itemId);
				spsiteMapNodeType = SPSiteMapNodeType.Item;
			}
			return SPContentMapProvider.CreateContentNodeCore(this, web, list, itemId, mode, urlForm, text, spsiteMapNodeType);
		}

		// Token: 0x0601277A RID: 75642 RVA: 0x00716B60 File Offset: 0x00714D60
		private SiteMapNode CreateItemNode(SPContext spContext, SPWeb web, SPList list, int idItem, string urlItem, string strTitle)
		{
			SiteMapNode siteMapNode = null;
			try
			{
				if (string.IsNullOrEmpty(strTitle))
				{
					strTitle = this.GetItemTitle(spContext, idItem);
				}
				if (urlItem == null)
				{
					HttpContext httpRequestContext = spContext.HttpRequestContext;
					if (httpRequestContext != null)
					{
						urlItem = DeltaPage.RemoveDeltaQueryParameters(httpRequestContext.Request.RawUrl);
					}
				}
				siteMapNode = SPContentMapProvider.CreateContentNodeCore(this, web, list, idItem, SPControlMode.Invalid, urlItem, strTitle, SPSiteMapNodeType.Item);
			}
			catch (ArgumentException)
			{
			}
			return siteMapNode;
		}

		// Token: 0x0601277B RID: 75643 RVA: 0x00716BCC File Offset: 0x00714DCC
		private SiteMapNode CreateListNode(SPContext spContext, string urlList, string strRootFolder)
		{
			SPWeb web = spContext.Web;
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
			string text2 = urlList;
			SiteMapNode siteMapNode = new SPSiteMapNode(this, text2, urlList, text, strRootFolder, SPSiteMapNodeType.List);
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

		// Token: 0x0601277C RID: 75644 RVA: 0x00716CA0 File Offset: 0x00714EA0
		internal static SiteMapNode CreateWebNode(SiteMapProvider provider, SPWeb web, SPSiteMapNodeType type)
		{
			return SPContentMapProvider.CreateContentNodeCore(provider, web, null, 0, SPControlMode.Invalid, web.ServerRelativeUrl, web.Title, type);
		}

		// Token: 0x0601277D RID: 75645 RVA: 0x00716CC8 File Offset: 0x00714EC8
		internal static SiteMapNode CreateDefaultNode(SiteMapProvider provider, SPWeb web, string urlNode, string strTitle)
		{
			return SPContentMapProvider.CreateContentNodeCore(provider, web, null, 0, SPControlMode.Invalid, urlNode, strTitle, SPSiteMapNodeType.Invalid);
		}

		// Token: 0x0601277E RID: 75646 RVA: 0x00716CE4 File Offset: 0x00714EE4
		private static string GetContentNodeKey(SPWeb web, SPList list, int idItem, SPControlMode mode, SPSiteMapNodeType type)
		{
			string text;
			if (list == null)
			{
				text = web.ID.ToString();
			}
			else if (idItem == 0)
			{
				text = list.InternalName;
			}
			else
			{
				string text2 = idItem.ToString(NumberFormatInfo.InvariantInfo);
				if (mode == SPControlMode.Edit)
				{
					string text3 = text2;
					string text4 = ";#";
					int num = (int)mode;
					text = text3 + text4 + num.ToString(NumberFormatInfo.InvariantInfo);
				}
				else
				{
					text = text2;
				}
			}
			return text;
		}

		// Token: 0x0601277F RID: 75647 RVA: 0x00716D49 File Offset: 0x00714F49
		private static SPWeb GetCurrentContextWeb()
		{
			return SPControl.GetContextWeb(HttpContext.Current);
		}

		// Token: 0x06012780 RID: 75648 RVA: 0x00716D58 File Offset: 0x00714F58
		private string GetViewUrlFromSourceUrl(SPContext context)
		{
			string text = null;
			HttpContext httpRequestContext = context.HttpRequestContext;
			if (httpRequestContext != null)
			{
				string text2 = SPRequestParameterUtility.GetValue<string>(httpRequestContext.Request, "Source");
				if (!string.IsNullOrEmpty(text2))
				{
					try
					{
						text2 = SPEncode.UrlDecodeAsUrl(text2);
						text2 = context.Web.GetServerRelativeUrlFromUrl(text2, false, true);
					}
					catch (ArgumentException)
					{
						text2 = null;
					}
					catch (FileNotFoundException)
					{
						text2 = null;
					}
					if (!string.IsNullOrEmpty(text2) && text2.StartsWith(context.List.RootFolderUrl, StringComparison.OrdinalIgnoreCase))
					{
						text = text2;
					}
				}
			}
			return text;
		}

		// Token: 0x06012781 RID: 75649 RVA: 0x00716DE8 File Offset: 0x00714FE8
		private string GetListFormUrl(SPWeb web, SPList list, PAGETYPE pageForm, bool enfocePageForm)
		{
			int num = (int)pageForm;
			string text = num.ToString(CultureInfo.InvariantCulture);
			string text2;
			if (!enfocePageForm && list.BaseTemplate == SPListTemplateType.WebPageLibrary)
			{
				text2 = web.Site.MakeFullUrl(list.RootFolderUrl);
			}
			else
			{
				text2 = string.Concat(new string[]
				{
					web.Url,
					"/",
					SPUtility.ContextLayoutsFolder,
					"/listform.aspx?ListId=",
					SPHttpUtility.UrlKeyValueEncode(list.InternalName),
					"&PageType=",
					text
				});
			}
			return text2;
		}

		// Token: 0x06012782 RID: 75650 RVA: 0x00716E70 File Offset: 0x00715070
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

		// Token: 0x06012783 RID: 75651 RVA: 0x00716E9C File Offset: 0x0071509C
		private bool IsDesignMode(SPContext spc)
		{
			bool flag = false;
			if (spc.HttpRequestContext.Handler is Page)
			{
				Page page = (Page)spc.HttpRequestContext.Handler;
				if (page != null)
				{
					SPWebPartManager spwebPartManager = WebPartManager.GetCurrentWebPartManager(page) as SPWebPartManager;
					flag = spwebPartManager != null && spwebPartManager.InDesignMode;
				}
			}
			return flag;
		}

		// Token: 0x0400C2DB RID: 49883
		private static readonly Guid EncodePathKillSwitch = new Guid("C2CE6699-4A02-48B3-A1F3-2A5AFF570F87");

		// Token: 0x0400C2DC RID: 49884
		private static readonly Guid FixRawUrlKillSwitch = new Guid("494B5489-CC0D-4217-9B7D-6E13D09C7659");
	}
}
