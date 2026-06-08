using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D60 RID: 11616
	[XmlRoot(Namespace = "http://schemas.microsoft.com/WebPart/v2/ContentEditor")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class BlogAdminWebPart : WebPart, IListWebPart
	{
		// Token: 0x0601C262 RID: 115298 RVA: 0x009971E3 File Offset: 0x009953E3
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		public BlogAdminWebPart()
		{
		}

		// Token: 0x1700929A RID: 37530
		// (get) Token: 0x0601C263 RID: 115299 RVA: 0x00997208 File Offset: 0x00995408
		// (set) Token: 0x0601C264 RID: 115300 RVA: 0x00997284 File Offset: 0x00995484
		[Personalizable(PersonalizationScope.Shared)]
		[WebBrowsable(false)]
		public string PostUrl
		{
			get
			{
				if (string.IsNullOrEmpty(this.postUrl))
				{
					this.postUrl = ((base.Web == null) ? string.Empty : (CoreResource.GetString(base.Web.UICulture, ResourceGroup.WebPartPage, "lists_Folder", new object[0]) + "/" + CoreResource.GetString(base.Web.UICulture, ResourceGroup.WebPartPage, "blogpost_Folder", new object[0]) + "/Post.aspx?ID={ID}"));
				}
				return this.postUrl;
			}
			set
			{
				this.postUrl = value;
			}
		}

		// Token: 0x1700929B RID: 37531
		// (get) Token: 0x0601C265 RID: 115301 RVA: 0x00997290 File Offset: 0x00995490
		// (set) Token: 0x0601C266 RID: 115302 RVA: 0x0099730C File Offset: 0x0099550C
		[WebBrowsable(false)]
		[Personalizable(PersonalizationScope.Shared)]
		public string CategoryUrl
		{
			get
			{
				if (string.IsNullOrEmpty(this.categoryUrl))
				{
					this.categoryUrl = ((base.Web == null) ? string.Empty : (CoreResource.GetString(base.Web.UICulture, ResourceGroup.WebPartPage, "lists_Folder", new object[0]) + "/" + CoreResource.GetString(base.Web.UICulture, ResourceGroup.WebPartPage, "blogcatagories_Folder", new object[0]) + "/Category.aspx?CategoryId={CategoryId}"));
				}
				return this.categoryUrl;
			}
			set
			{
				this.categoryUrl = value;
			}
		}

		// Token: 0x1700929C RID: 37532
		// (get) Token: 0x0601C268 RID: 115304 RVA: 0x0099731E File Offset: 0x0099551E
		// (set) Token: 0x0601C267 RID: 115303 RVA: 0x00997315 File Offset: 0x00995515
		[Browsable(false)]
		[DefaultValue(0)]
		[WebBrowsable(false)]
		[WebPartStorage(Storage.None)]
		int IListWebPart.ViewId
		{
			get
			{
				return this.viewId;
			}
			set
			{
				this.viewId = value;
			}
		}

		// Token: 0x1700929D RID: 37533
		// (get) Token: 0x0601C26A RID: 115306 RVA: 0x0099732F File Offset: 0x0099552F
		// (set) Token: 0x0601C269 RID: 115305 RVA: 0x00997326 File Offset: 0x00995526
		[Browsable(false)]
		[WebBrowsable(false)]
		[WebPartStorage(Storage.None)]
		[DefaultValue(0)]
		SPViewFlags IListWebPart.ViewFlags
		{
			get
			{
				return this.viewFlags;
			}
			set
			{
				this.viewFlags = value;
			}
		}

		// Token: 0x1700929E RID: 37534
		// (get) Token: 0x0601C26C RID: 115308 RVA: 0x00997340 File Offset: 0x00995540
		// (set) Token: 0x0601C26B RID: 115307 RVA: 0x00997337 File Offset: 0x00995537
		[WebBrowsable(false)]
		[Browsable(false)]
		[DefaultValue(PAGETYPE.PAGE_INVALID)]
		[WebPartStorage(Storage.None)]
		PAGETYPE IListWebPart.PageType
		{
			get
			{
				return this.pageType;
			}
			set
			{
				this.pageType = value;
			}
		}

		// Token: 0x1700929F RID: 37535
		// (get) Token: 0x0601C26E RID: 115310 RVA: 0x0099739C File Offset: 0x0099559C
		// (set) Token: 0x0601C26D RID: 115309 RVA: 0x00997348 File Offset: 0x00995548
		[Browsable(false)]
		[WebPartStorage(Storage.None)]
		Guid IListWebPart.ListId
		{
			get
			{
				return this.listId;
			}
			set
			{
				if (value == Guid.Empty)
				{
					this.listId = Guid.Empty;
					this.listName = string.Empty;
					return;
				}
				this.listId = value;
				this.listName = value.ToString("B").ToUpper(CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x170092A0 RID: 37536
		// (get) Token: 0x0601C270 RID: 115312 RVA: 0x0099744E File Offset: 0x0099564E
		// (set) Token: 0x0601C26F RID: 115311 RVA: 0x009973A4 File Offset: 0x009955A4
		[Browsable(false)]
		[WebPartStorage(Storage.Shared)]
		[DefaultValue("")]
		public string ListName
		{
			get
			{
				return Utility.GetMemberString(this.listName);
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					this.listName = string.Empty;
					this.listId = Guid.Empty;
					return;
				}
				Guid empty = Guid.Empty;
				if (!SPUtility.TryParseGuid(value, out empty))
				{
					ULS.SendTraceTag(3441090U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "BlogAdminWebPart.ListName: Could not parse guid: {0}; {1}", new object[]
					{
						value,
						SPResource.GetString("ListIdMustBeValidGuidFormat", new object[0])
					});
					throw new SPException(SPResource.GetString("ListIdMustBeValidGuidFormat", new object[0]));
				}
				this.listId = empty;
				this.listName = empty.ToString("B").ToUpper(CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x170092A1 RID: 37537
		// (get) Token: 0x0601C271 RID: 115313 RVA: 0x0099745B File Offset: 0x0099565B
		internal new BlogAdminWebPart WebPartDefault
		{
			get
			{
				return (BlogAdminWebPart)base.WebPartDefault;
			}
		}

		// Token: 0x0601C272 RID: 115314 RVA: 0x00997468 File Offset: 0x00995668
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected internal override bool RequiresWebPartClientScript()
		{
			return false;
		}

		// Token: 0x0601C273 RID: 115315 RVA: 0x0099746C File Offset: 0x0099566C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (SPUtility.ContextCompatibilityLevel >= 15)
			{
				string[,] array = new string[5, 2];
				array[0, 0] = WebPartPageResource.GetString("MakeANewPost");
				array[0, 1] = "";
				array[1, 0] = WebPartPageResource.GetString("ManagePosts");
				array[1, 1] = "";
				array[2, 0] = WebPartPageResource.GetString("ManageComments");
				array[2, 1] = "";
				array[3, 0] = WebPartPageResource.GetString("ManageCategories");
				array[3, 1] = "";
				array[4, 0] = WebPartPageResource.GetString("NewPostOnClient");
				array[4, 1] = "javascript:newBlogPostOnClient();";
				this.links = array;
				this.links[3, 1] = string.Concat(new string[]
				{
					"~site/",
					CoreResource.GetString(base.Web.UICulture, ResourceGroup.WebPartPage, "lists_Folder", new object[0]),
					"/",
					CoreResource.GetString(base.Web.UICulture, ResourceGroup.WebPartPage, "blogcatagories_Folder", new object[0]),
					"/AllCategories.aspx"
				});
				this.links[4, 0] = WebPartPageResource.GetString("NewPostOnClientV15");
			}
			else
			{
				string[,] array2 = new string[4, 2];
				array2[0, 0] = WebPartPageResource.GetString("MakeANewPost");
				array2[0, 1] = "";
				array2[1, 0] = WebPartPageResource.GetString("ManagePosts");
				array2[1, 1] = "";
				array2[2, 0] = WebPartPageResource.GetString("ManageComments");
				array2[2, 1] = "";
				array2[3, 0] = WebPartPageResource.GetString("NewPostOnClient");
				array2[3, 1] = "javascript:newBlogPostOnClient();";
				this.links = array2;
			}
			this.links[0, 1] = string.Concat(new string[]
			{
				"~site/",
				CoreResource.GetString(base.Web.UICulture, ResourceGroup.WebPartPage, "lists_Folder", new object[0]),
				"/",
				CoreResource.GetString(base.Web.UICulture, ResourceGroup.WebPartPage, "blogpost_Folder", new object[0]),
				"/NewPost.aspx"
			});
			if (this.Page != null && this.Page.Request != null)
			{
				string[,] array3;
				(array3 = this.links)[0, 1] = array3[0, 1] + "?Source=" + SPEncode.UrlEncode(this.Page.Request.RawUrl);
			}
			this.links[1, 1] = string.Concat(new string[]
			{
				"~site/",
				CoreResource.GetString(base.Web.UICulture, ResourceGroup.WebPartPage, "lists_Folder", new object[0]),
				"/",
				CoreResource.GetString(base.Web.UICulture, ResourceGroup.WebPartPage, "blogpost_Folder", new object[0]),
				"/AllPosts.aspx"
			});
			this.links[2, 1] = string.Concat(new string[]
			{
				"~site/",
				CoreResource.GetString(base.Web.UICulture, ResourceGroup.WebPartPage, "lists_Folder", new object[0]),
				"/",
				CoreResource.GetString(base.Web.UICulture, ResourceGroup.WebPartPage, "blogcomments_Folder", new object[0]),
				"/AllComments.aspx"
			});
			try
			{
				try
				{
					if (!string.IsNullOrEmpty(this.ListName))
					{
						this.m_postList = base.Web.Lists.ItemByInternalName(this.ListName, true);
					}
					else
					{
						this.m_postList = base.Web.Lists[WebPartPageResource.GetString("PostsListTitle")];
					}
				}
				catch
				{
					foreach (object obj in base.Web.Lists)
					{
						SPList splist = (SPList)obj;
						if (splist.BaseTemplate == SPListTemplateType.Posts)
						{
							this.m_postList = splist;
							break;
						}
					}
				}
				SPContext spcontext = SPContext.Current;
				if (spcontext != null && spcontext.IsPopUI)
				{
					this.m_hideWebPart = true;
				}
				else if (this.m_postList != null)
				{
					this.m_hideWebPart = !this.m_postList.DoesUserHavePermissionsForUI(SPBasePermissions.AddListItems);
				}
			}
			catch (ArgumentException ex)
			{
				this.m_hideWebPart = false;
				ULS.SendTraceTag(3441091U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "BlogAdminWebPart.OnInit: Could not find posts list: {0}", new object[] { ex });
			}
			this.m_canManageWeb = base.Web.DoesUserHavePermissions(SPBasePermissions.ManageWeb);
			if (this.m_postList == null || this.m_postList.Fields.GetFieldById(BlogAdminWebPart.numCommentsFieldId, false) == null)
			{
				this.links[2, 1] = "~hide";
			}
		}

		// Token: 0x0601C274 RID: 115316 RVA: 0x00997994 File Offset: 0x00995B94
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (this.m_canManageWeb)
			{
				this.m_blogSkins = new DropDownList();
				this.m_blogSkins.ID = "blog_skin_selector";
				this.m_blogSkins.CssClass = "ms-blog-skinSelector";
				string text = null;
				if (base.Web.Properties.ContainsKey("ms-blogs-SkinId"))
				{
					text = base.Web.Properties["ms-blogs-SkinId"];
				}
				string[] array = new string[]
				{
					WebPartPageResource.GetString("SkinBasic"),
					WebPartPageResource.GetString("SkinBoxed"),
					WebPartPageResource.GetString("SkinInline")
				};
				int num = -1;
				for (int i = 0; i < array.Length; i++)
				{
					string text2 = i.ToString(CultureInfo.InvariantCulture);
					if (text == text2)
					{
						num = i;
					}
					this.m_blogSkins.Items.Add(new ListItem(array[i], text2));
				}
				if (-1 != num)
				{
					this.m_blogSkins.SelectedIndex = num;
				}
				this.m_blogSkins.SelectedIndexChanged += this.BlogSkinChanged;
				this.m_blogSkins.AutoPostBack = true;
				this.m_blogSkins.Width = Unit.Percentage(100.0);
				this.Controls.Add(this.m_blogSkins);
			}
			base.CreateChildControls();
		}

		// Token: 0x0601C275 RID: 115317 RVA: 0x00997AE4 File Offset: 0x00995CE4
		private void BlogSkinChanged(object sender, EventArgs e)
		{
			if (this.m_blogSkins != null)
			{
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddAndCustomizePages))
				{
					base.Web.Properties["ms-blogs-SkinId"] = this.m_blogSkins.SelectedValue;
					base.Web.Properties.Update();
				}
			}
		}

		// Token: 0x0601C276 RID: 115318 RVA: 0x00997B54 File Offset: 0x00995D54
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnUnload(EventArgs e)
		{
			if (this.m_blogSkins != null)
			{
				this.m_blogSkins.SelectedIndexChanged -= this.BlogSkinChanged;
			}
			base.OnUnload(e);
		}

		// Token: 0x0601C277 RID: 115319 RVA: 0x00997B7C File Offset: 0x00995D7C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (!this.m_hideWebPart)
			{
				this.Visible = true;
				this.Hidden = false;
				return;
			}
			if (base.IsStandalone)
			{
				this.Visible = false;
				return;
			}
			this.Hidden = true;
		}

		// Token: 0x0601C278 RID: 115320 RVA: 0x00997BB4 File Offset: 0x00995DB4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (SPUtility.ContextCompatibilityLevel >= 15)
			{
				ScriptLink.RegisterOnDemand(this, this.Page, "SP.js", false);
				ScriptLink.RegisterOnDemand(this, this.Page, "core.js", false);
				ScriptLink.RegisterOnDemand(this, this.Page, "inplview.js", false);
				string text = string.Concat(new string[]
				{
					"\r\n                        <script type=\"text/javascript\">\r\n                        //<![CDATA[\r\n                            var GlobalState = new Object();",
					base.Web.Properties.ContainsKey("ms-blogs-SkinId") ? ("GlobalState.SPUIBlogs_blogsSkinId = '" + base.Web.Properties["ms-blogs-SkinId"] + "';") : "",
					(!string.IsNullOrEmpty(this.postUrl)) ? ("GlobalState.SPUIBlogs_blogsPostUrl = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(this.PreprocessUrl(this.postUrl)) + "';") : "",
					(!string.IsNullOrEmpty(this.categoryUrl)) ? ("GlobalState.SPUIBlogs_blogsCategoryUrl = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(this.PreprocessUrl(this.categoryUrl)) + "';") : "",
					"//]]>\r\n                        </script>"
				});
				ScriptManager.RegisterStartupScript(this.Page, base.GetType(), "ms-blogs-SkinId-" + this.ClientID, text, false);
			}
			else
			{
				ScriptLink.RegisterScriptAfterUI(this, this.Page, "SP.js", false, true);
				ScriptLink.RegisterOnDemand(this, this.Page, "core.js", true);
				ScriptLink.RegisterScriptAfterUI(this, this.Page, "inplview.js", false, true);
			}
			string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "NewPostOnLoad");
			if (!string.IsNullOrEmpty(value))
			{
				string serverRelativeUrl = base.Web.ServerRelativeUrl;
				string text2 = this.links[0, 1].Replace("~site", serverRelativeUrl);
				string text3 = SPUtility.RemoveUrlKey(SPAlternateUrl.ContextUri.AbsolutePath, "NewPostOnLoad");
				string text4 = string.Concat(new string[]
				{
					"\r\n                <script type=\"text/javascript\">\r\n                //<![CDATA[\r\n                    function OpenNewPostDialog()\r\n                    {\r\n                       ShowPopupDialogWithCallback('",
					SPHttpUtility.EcmaScriptStringLiteralEncode(text2),
					"', RefreshBlogPageOnDialogClose);\r\n                    }\r\n                    function RefreshBlogPageOnDialogClose(dialogResult, returnValue)\r\n                    {\r\n                       if (dialogResult == 1) // navigate to the url w/o NewPost querystring\r\n                       {\r\n                          STSNavigate('",
					SPHttpUtility.EcmaScriptStringLiteralEncode(text3),
					"');\r\n                       }\r\n                    }\r\n                    _spBodyOnLoadFunctionNames.push('OpenNewPostDialog');\r\n                //]]>\r\n                </script>"
				});
				ScriptManager.RegisterStartupScript(this.Page, base.GetType(), "OpenNewPostDialog_" + this.ClientID, text4, false);
			}
		}

		// Token: 0x0601C279 RID: 115321 RVA: 0x00997E00 File Offset: 0x00996000
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void RenderWebPart(HtmlTextWriter writer)
		{
			if (!this.m_hideWebPart)
			{
				string text = base.Web.ServerRelativeUrl;
				if (!text.EndsWith("/"))
				{
					text += "/";
				}
				if (SPUtility.ContextCompatibilityLevel >= 15)
				{
					writer.AddAttribute("class", "ms-blog-adminLinks ms-core-defaultFont ms-noList");
					writer.RenderBeginTag(HtmlTextWriterTag.Div);
					writer.AddAttribute("class", "ms-comm-adminLinksListNoMargin");
					writer.RenderBeginTag(HtmlTextWriterTag.Ul);
					if (this.ChromeType == PartChromeType.None)
					{
						writer.AddAttribute("class", "ms-comm-adminLinksTitleMargin");
						writer.RenderBeginTag(HtmlTextWriterTag.Li);
						writer.AddAttribute("class", "ms-webpart-titleText");
						writer.RenderBeginTag(HtmlTextWriterTag.Span);
						writer.WriteEncodedText(CoreResource.GetString(Thread.CurrentThread.CurrentUICulture, ResourceGroup.WebPartPage, "BlogToolsWPTitle", new object[0]));
						writer.RenderEndTag();
						writer.RenderEndTag();
					}
					writer.RenderBeginTag(HtmlTextWriterTag.Li);
				}
				else
				{
					writer.AddAttribute("class", "ms-blogAdminLinks", false);
				}
				if (Utility.IsBidiWeb())
				{
					writer.AddAttribute("dir", SPHttpUtility.HtmlEncode(SPHttpUtility.UrlPathEncodeEx("rtl", true, true)), false);
				}
				writer.RenderBeginTag(HtmlTextWriterTag.Ul);
				for (int i = 0; i < this.links.GetLength(0); i++)
				{
					if (!(this.links[i, 1] == "~hide"))
					{
						bool flag = false;
						string text2;
						if (this.links[i, 1] == "javascript:newBlogPostOnClient();")
						{
							flag = true;
							if (this.m_postList == null || !this.m_postList.DoesUserHavePermissionsForUI(SPBasePermissions.UseClientIntegration))
							{
								goto IL_0384;
							}
							Guid id = this.m_postList.ID;
							text2 = string.Concat(new string[]
							{
								"javascript:newBlogPostOnClient('18faf3ff-2cdd-4f17-9b7c-b11d0116f405', '",
								SPHttpUtility.UrlPathEncodeEx(base.Web.Url, true, true),
								"', '",
								base.Web.ID.ToString(),
								"#",
								id.ToString(),
								"')"
							});
						}
						else
						{
							text2 = this.links[i, 1].Replace("~site/", text);
						}
						writer.WriteLine();
						writer.AddAttribute("class", "ms-comm-adminLinksListItem");
						writer.RenderBeginTag(HtmlTextWriterTag.Li);
						writer.WriteLine();
						if (SPUtility.ContextCompatibilityLevel < 15)
						{
							new ClusteredHyperlink
							{
								OffsetX = 0,
								OffsetY = 447,
								Width = 8,
								Height = 8,
								ImageUrl = "/_layouts/images/fgimg.png"
							}.RenderControl(writer);
						}
						writer.AddAttribute("href", SPHttpUtility.HtmlEncode(SPHttpUtility.UrlPathEncode(text2, true, true)), false);
						writer.AddAttribute("id", "admlnk" + i.ToString(CultureInfo.InvariantCulture));
						if (Utility.IsBidiWeb())
						{
							writer.AddAttribute("style", "margin:0px 8px 0px 0px;");
						}
						if (SPUtility.ContextCompatibilityLevel >= 15)
						{
							writer.AddAttribute("class", "ms-link");
						}
						writer.RenderBeginTag(HtmlTextWriterTag.A);
						writer.WriteLine();
						writer.Indent++;
						writer.WriteEncodedText(this.links[i, 0]);
						writer.Indent--;
						writer.WriteLine();
						writer.RenderEndTag();
						writer.RenderEndTag();
						if (flag)
						{
							string text3 = "admlnk" + i.ToString(CultureInfo.InvariantCulture);
							writer.WriteLine("<script type=\"text/javascript\"> if (!(window.ActiveXObject || \"ActiveXObject\" in window) ){document.getElementById(\"" + text3 + "\").style.display=\"none\";}</script>");
						}
					}
					IL_0384:;
				}
				if (SPUtility.ContextCompatibilityLevel >= 15 && this.m_blogSkins != null)
				{
					writer.AddAttribute("class", "ms-comm-adminLinksListItem");
					writer.RenderBeginTag(HtmlTextWriterTag.Li);
					writer.AddAttribute("class", "ms-link ms-blog-skinSelectorLabel");
					writer.RenderBeginTag(HtmlTextWriterTag.Div);
					writer.Write(WebPartPageResource.GetString("ChangeSkin"));
					writer.RenderEndTag();
					writer.AddAttribute("class", "ms-link");
					writer.RenderBeginTag(HtmlTextWriterTag.Div);
					this.m_blogSkins.RenderControl(writer);
					writer.RenderEndTag();
					writer.RenderEndTag();
				}
				if (SPUtility.ContextCompatibilityLevel >= 15)
				{
					writer.RenderEndTag();
					writer.RenderEndTag();
					writer.RenderEndTag();
				}
				writer.RenderEndTag();
			}
		}

		// Token: 0x0601C27A RID: 115322 RVA: 0x0099824F File Offset: 0x0099644F
		private string PreprocessUrl(string urlToProcess)
		{
			if (!urlToProcess.StartsWith("http", StringComparison.OrdinalIgnoreCase))
			{
				urlToProcess = SPUrlUtility.CombineUrl(SPContext.Current.Web.Url, urlToProcess);
			}
			return urlToProcess;
		}

		// Token: 0x0601C27B RID: 115323 RVA: 0x00998278 File Offset: 0x00996478
		internal static SPList TryGetCategoriesList(SPWeb web)
		{
			SPList splist = null;
			try
			{
				splist = web.GetList(SPUrlUtility.CombineUrl(web.Url, CoreResource.GetString(web.UICulture, ResourceGroup.WebPartPage, "lists_Folder", new object[0]) + "/" + CoreResource.GetString(web.UICulture, ResourceGroup.WebPartPage, "blogcatagories_Folder", new object[0])));
			}
			catch (FileNotFoundException)
			{
			}
			return splist;
		}

		// Token: 0x04017791 RID: 96145
		private bool m_hideWebPart;

		// Token: 0x04017792 RID: 96146
		private SPList m_postList;

		// Token: 0x04017793 RID: 96147
		private int viewId;

		// Token: 0x04017794 RID: 96148
		private SPViewFlags viewFlags;

		// Token: 0x04017795 RID: 96149
		private PAGETYPE pageType = PAGETYPE.PAGE_INVALID;

		// Token: 0x04017796 RID: 96150
		private string listName = "";

		// Token: 0x04017797 RID: 96151
		private Guid listId = Guid.Empty;

		// Token: 0x04017798 RID: 96152
		private DropDownList m_blogSkins;

		// Token: 0x04017799 RID: 96153
		private bool m_canManageWeb;

		// Token: 0x0401779A RID: 96154
		private string[,] links;

		// Token: 0x0401779B RID: 96155
		private string postUrl;

		// Token: 0x0401779C RID: 96156
		private string categoryUrl;

		// Token: 0x0401779D RID: 96157
		private static Guid numCommentsFieldId = new Guid("e136aa19-e8d1-1b3c-a32c-aba3e58a971b");
	}
}
