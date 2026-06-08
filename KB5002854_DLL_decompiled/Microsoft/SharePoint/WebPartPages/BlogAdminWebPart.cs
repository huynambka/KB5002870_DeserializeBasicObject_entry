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

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "http://schemas.microsoft.com/WebPart/v2/ContentEditor")]
public sealed class BlogAdminWebPart : WebPart, IListWebPart
{
	private bool m_hideWebPart;

	private SPList m_postList;

	private int viewId;

	private SPViewFlags viewFlags;

	private PAGETYPE pageType = PAGETYPE.PAGE_INVALID;

	private string listName = "";

	private Guid listId = Guid.Empty;

	private DropDownList m_blogSkins;

	private bool m_canManageWeb;

	private string[,] links;

	private string postUrl;

	private string categoryUrl;

	private static Guid numCommentsFieldId = new Guid("e136aa19-e8d1-1b3c-a32c-aba3e58a971b");

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string PostUrl
	{
		get
		{
			if (string.IsNullOrEmpty(postUrl))
			{
				postUrl = ((base.Web == null) ? string.Empty : (CoreResource.GetString(base.Web.UICulture, ResourceGroup.WebPartPage, "lists_Folder") + "/" + CoreResource.GetString(base.Web.UICulture, ResourceGroup.WebPartPage, "blogpost_Folder") + "/Post.aspx?ID={ID}"));
			}
			return postUrl;
		}
		set
		{
			postUrl = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string CategoryUrl
	{
		get
		{
			if (string.IsNullOrEmpty(categoryUrl))
			{
				categoryUrl = ((base.Web == null) ? string.Empty : (CoreResource.GetString(base.Web.UICulture, ResourceGroup.WebPartPage, "lists_Folder") + "/" + CoreResource.GetString(base.Web.UICulture, ResourceGroup.WebPartPage, "blogcatagories_Folder") + "/Category.aspx?CategoryId={CategoryId}"));
			}
			return categoryUrl;
		}
		set
		{
			categoryUrl = value;
		}
	}

	[Browsable(false)]
	[DefaultValue(0)]
	[WebBrowsable(false)]
	[WebPartStorage(Storage.None)]
	int IListWebPart.ViewId
	{
		get
		{
			return viewId;
		}
		set
		{
			viewId = value;
		}
	}

	[Browsable(false)]
	[DefaultValue(0)]
	[WebBrowsable(false)]
	[WebPartStorage(Storage.None)]
	SPViewFlags IListWebPart.ViewFlags
	{
		get
		{
			return viewFlags;
		}
		set
		{
			viewFlags = value;
		}
	}

	[Browsable(false)]
	[DefaultValue(PAGETYPE.PAGE_INVALID)]
	[WebBrowsable(false)]
	[WebPartStorage(Storage.None)]
	PAGETYPE IListWebPart.PageType
	{
		get
		{
			return pageType;
		}
		set
		{
			pageType = value;
		}
	}

	[Browsable(false)]
	[WebPartStorage(Storage.None)]
	Guid IListWebPart.ListId
	{
		get
		{
			return listId;
		}
		set
		{
			if (value == Guid.Empty)
			{
				listId = Guid.Empty;
				listName = string.Empty;
			}
			else
			{
				listId = value;
				listName = value.ToString("B").ToUpper(CultureInfo.InvariantCulture);
			}
		}
	}

	[Browsable(false)]
	[DefaultValue("")]
	[WebPartStorage(Storage.Shared)]
	public string ListName
	{
		get
		{
			return Utility.GetMemberString(listName);
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				listName = string.Empty;
				listId = Guid.Empty;
				return;
			}
			Guid guid = Guid.Empty;
			if (!SPUtility.TryParseGuid(value, out guid))
			{
				ULS.SendTraceTag(3441090u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "BlogAdminWebPart.ListName: Could not parse guid: {0}; {1}", value, SPResource.GetString("ListIdMustBeValidGuidFormat"));
				throw new SPException(SPResource.GetString("ListIdMustBeValidGuidFormat"));
			}
			listId = guid;
			listName = guid.ToString("B").ToUpper(CultureInfo.InvariantCulture);
		}
	}

	internal new BlogAdminWebPart WebPartDefault => (BlogAdminWebPart)base.WebPartDefault;

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public BlogAdminWebPart()
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected internal override bool RequiresWebPartClientScript()
	{
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (SPUtility.ContextCompatibilityLevel >= 15)
		{
			links = new string[5, 2]
			{
				{
					WebPartPageResource.GetString("MakeANewPost"),
					""
				},
				{
					WebPartPageResource.GetString("ManagePosts"),
					""
				},
				{
					WebPartPageResource.GetString("ManageComments"),
					""
				},
				{
					WebPartPageResource.GetString("ManageCategories"),
					""
				},
				{
					WebPartPageResource.GetString("NewPostOnClient"),
					"javascript:newBlogPostOnClient();"
				}
			};
			links[3, 1] = "~site/" + CoreResource.GetString(base.Web.UICulture, ResourceGroup.WebPartPage, "lists_Folder") + "/" + CoreResource.GetString(base.Web.UICulture, ResourceGroup.WebPartPage, "blogcatagories_Folder") + "/AllCategories.aspx";
			links[4, 0] = WebPartPageResource.GetString("NewPostOnClientV15");
		}
		else
		{
			links = new string[4, 2]
			{
				{
					WebPartPageResource.GetString("MakeANewPost"),
					""
				},
				{
					WebPartPageResource.GetString("ManagePosts"),
					""
				},
				{
					WebPartPageResource.GetString("ManageComments"),
					""
				},
				{
					WebPartPageResource.GetString("NewPostOnClient"),
					"javascript:newBlogPostOnClient();"
				}
			};
		}
		links[0, 1] = "~site/" + CoreResource.GetString(base.Web.UICulture, ResourceGroup.WebPartPage, "lists_Folder") + "/" + CoreResource.GetString(base.Web.UICulture, ResourceGroup.WebPartPage, "blogpost_Folder") + "/NewPost.aspx";
		if (Page != null && Page.Request != null)
		{
			string[,] array;
			(array = links)[0, 1] = array[0, 1] + "?Source=" + SPEncode.UrlEncode(Page.Request.RawUrl);
		}
		links[1, 1] = "~site/" + CoreResource.GetString(base.Web.UICulture, ResourceGroup.WebPartPage, "lists_Folder") + "/" + CoreResource.GetString(base.Web.UICulture, ResourceGroup.WebPartPage, "blogpost_Folder") + "/AllPosts.aspx";
		links[2, 1] = "~site/" + CoreResource.GetString(base.Web.UICulture, ResourceGroup.WebPartPage, "lists_Folder") + "/" + CoreResource.GetString(base.Web.UICulture, ResourceGroup.WebPartPage, "blogcomments_Folder") + "/AllComments.aspx";
		try
		{
			try
			{
				if (!string.IsNullOrEmpty(ListName))
				{
					m_postList = base.Web.Lists.ItemByInternalName(ListName, bThrowException: true);
				}
				else
				{
					m_postList = base.Web.Lists[WebPartPageResource.GetString("PostsListTitle")];
				}
			}
			catch
			{
				foreach (SPList list in base.Web.Lists)
				{
					if (list.BaseTemplate == SPListTemplateType.Posts)
					{
						m_postList = list;
						break;
					}
				}
			}
			SPContext current = SPContext.Current;
			if (current != null && current.IsPopUI)
			{
				m_hideWebPart = true;
			}
			else if (m_postList != null)
			{
				m_hideWebPart = !m_postList.DoesUserHavePermissionsForUI(SPBasePermissions.AddListItems);
			}
		}
		catch (ArgumentException ex)
		{
			m_hideWebPart = false;
			ULS.SendTraceTag(3441091u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "BlogAdminWebPart.OnInit: Could not find posts list: {0}", ex);
		}
		m_canManageWeb = base.Web.DoesUserHavePermissions(SPBasePermissions.ManageWeb);
		if (m_postList == null || m_postList.Fields.GetFieldById(numCommentsFieldId, bThrowException: false) == null)
		{
			links[2, 1] = "~hide";
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (m_canManageWeb)
		{
			m_blogSkins = new DropDownList();
			m_blogSkins.ID = "blog_skin_selector";
			m_blogSkins.CssClass = "ms-blog-skinSelector";
			string text = null;
			if (base.Web.Properties.ContainsKey("ms-blogs-SkinId"))
			{
				text = base.Web.Properties["ms-blogs-SkinId"];
			}
			string[] array = new string[3]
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
				m_blogSkins.Items.Add(new ListItem(array[i], text2));
			}
			if (-1 != num)
			{
				m_blogSkins.SelectedIndex = num;
			}
			m_blogSkins.SelectedIndexChanged += BlogSkinChanged;
			m_blogSkins.AutoPostBack = true;
			m_blogSkins.Width = Unit.Percentage(100.0);
			Controls.Add(m_blogSkins);
		}
		base.CreateChildControls();
	}

	private void BlogSkinChanged(object sender, EventArgs e)
	{
		if (m_blogSkins != null)
		{
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddAndCustomizePages))
			{
				base.Web.Properties["ms-blogs-SkinId"] = m_blogSkins.SelectedValue;
				base.Web.Properties.Update();
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnUnload(EventArgs e)
	{
		if (m_blogSkins != null)
		{
			m_blogSkins.SelectedIndexChanged -= BlogSkinChanged;
		}
		base.OnUnload(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (m_hideWebPart)
		{
			if (base.IsStandalone)
			{
				Visible = false;
			}
			else
			{
				Hidden = true;
			}
		}
		else
		{
			Visible = true;
			Hidden = false;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (SPUtility.ContextCompatibilityLevel >= 15)
		{
			ScriptLink.RegisterOnDemand(this, Page, "SP.js", localizable: false);
			ScriptLink.RegisterOnDemand(this, Page, "core.js", localizable: false);
			ScriptLink.RegisterOnDemand(this, Page, "inplview.js", localizable: false);
			string script = "\r\n                        <script type=\"text/javascript\">\r\n                        //<![CDATA[\r\n                            var GlobalState = new Object();" + (base.Web.Properties.ContainsKey("ms-blogs-SkinId") ? ("GlobalState.SPUIBlogs_blogsSkinId = '" + base.Web.Properties["ms-blogs-SkinId"] + "';") : "") + ((!string.IsNullOrEmpty(postUrl)) ? ("GlobalState.SPUIBlogs_blogsPostUrl = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(PreprocessUrl(postUrl)) + "';") : "") + ((!string.IsNullOrEmpty(categoryUrl)) ? ("GlobalState.SPUIBlogs_blogsCategoryUrl = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(PreprocessUrl(categoryUrl)) + "';") : "") + "//]]>\r\n                        </script>";
			ScriptManager.RegisterStartupScript(Page, GetType(), "ms-blogs-SkinId-" + ClientID, script, addScriptTags: false);
		}
		else
		{
			ScriptLink.RegisterScriptAfterUI(this, Page, "SP.js", localizable: false, defer: true);
			ScriptLink.RegisterOnDemand(this, Page, "core.js", localizable: true);
			ScriptLink.RegisterScriptAfterUI(this, Page, "inplview.js", localizable: false, defer: true);
		}
		string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "NewPostOnLoad");
		if (!string.IsNullOrEmpty(value))
		{
			string serverRelativeUrl = base.Web.ServerRelativeUrl;
			string scriptLiteralToEncode = links[0, 1].Replace("~site", serverRelativeUrl);
			string scriptLiteralToEncode2 = SPUtility.RemoveUrlKey(SPAlternateUrl.ContextUri.AbsolutePath, "NewPostOnLoad");
			string script2 = "\r\n                <script type=\"text/javascript\">\r\n                //<![CDATA[\r\n                    function OpenNewPostDialog()\r\n                    {\r\n                       ShowPopupDialogWithCallback('" + SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode) + "', RefreshBlogPageOnDialogClose);\r\n                    }\r\n                    function RefreshBlogPageOnDialogClose(dialogResult, returnValue)\r\n                    {\r\n                       if (dialogResult == 1) // navigate to the url w/o NewPost querystring\r\n                       {\r\n                          STSNavigate('" + SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode2) + "');\r\n                       }\r\n                    }\r\n                    _spBodyOnLoadFunctionNames.push('OpenNewPostDialog');\r\n                //]]>\r\n                </script>";
			ScriptManager.RegisterStartupScript(Page, GetType(), "OpenNewPostDialog_" + ClientID, script2, addScriptTags: false);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter writer)
	{
		if (m_hideWebPart)
		{
			return;
		}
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
			if (ChromeType == PartChromeType.None)
			{
				writer.AddAttribute("class", "ms-comm-adminLinksTitleMargin");
				writer.RenderBeginTag(HtmlTextWriterTag.Li);
				writer.AddAttribute("class", "ms-webpart-titleText");
				writer.RenderBeginTag(HtmlTextWriterTag.Span);
				writer.WriteEncodedText(CoreResource.GetString(Thread.CurrentThread.CurrentUICulture, ResourceGroup.WebPartPage, "BlogToolsWPTitle"));
				writer.RenderEndTag();
				writer.RenderEndTag();
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Li);
		}
		else
		{
			writer.AddAttribute("class", "ms-blogAdminLinks", fEndode: false);
		}
		if (Utility.IsBidiWeb())
		{
			writer.AddAttribute("dir", SPHttpUtility.HtmlEncode(SPHttpUtility.UrlPathEncodeEx("rtl", allowHashParameter: true, encodeUnicodeCharacters: true)), fEndode: false);
		}
		writer.RenderBeginTag(HtmlTextWriterTag.Ul);
		for (int i = 0; i < links.GetLength(0); i++)
		{
			if (links[i, 1] == "~hide")
			{
				continue;
			}
			bool flag = false;
			string urlToEncode;
			if (links[i, 1] == "javascript:newBlogPostOnClient();")
			{
				flag = true;
				if (m_postList == null || !m_postList.DoesUserHavePermissionsForUI(SPBasePermissions.UseClientIntegration))
				{
					continue;
				}
				Guid iD = m_postList.ID;
				urlToEncode = "javascript:newBlogPostOnClient('18faf3ff-2cdd-4f17-9b7c-b11d0116f405', '" + SPHttpUtility.UrlPathEncodeEx(base.Web.Url, allowHashParameter: true, encodeUnicodeCharacters: true) + "', '" + base.Web.ID.ToString() + "#" + iD.ToString() + "')";
			}
			else
			{
				urlToEncode = links[i, 1].Replace("~site/", text);
			}
			writer.WriteLine();
			writer.AddAttribute("class", "ms-comm-adminLinksListItem");
			writer.RenderBeginTag(HtmlTextWriterTag.Li);
			writer.WriteLine();
			if (SPUtility.ContextCompatibilityLevel < 15)
			{
				ClusteredHyperlink clusteredHyperlink = new ClusteredHyperlink();
				clusteredHyperlink.OffsetX = 0;
				clusteredHyperlink.OffsetY = 447;
				clusteredHyperlink.Width = 8;
				clusteredHyperlink.Height = 8;
				clusteredHyperlink.ImageUrl = "/_layouts/images/fgimg.png";
				clusteredHyperlink.RenderControl(writer);
				clusteredHyperlink = null;
			}
			writer.AddAttribute("href", SPHttpUtility.HtmlEncode(SPHttpUtility.UrlPathEncode(urlToEncode, allowHashParameter: true, encodeUnicodeCharacters: true)), fEndode: false);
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
			writer.WriteEncodedText(links[i, 0]);
			writer.Indent--;
			writer.WriteLine();
			writer.RenderEndTag();
			writer.RenderEndTag();
			if (flag)
			{
				string text2 = "admlnk" + i.ToString(CultureInfo.InvariantCulture);
				writer.WriteLine("<script type=\"text/javascript\"> if (!(window.ActiveXObject || \"ActiveXObject\" in window) ){document.getElementById(\"" + text2 + "\").style.display=\"none\";}</script>");
			}
		}
		if (SPUtility.ContextCompatibilityLevel >= 15 && m_blogSkins != null)
		{
			writer.AddAttribute("class", "ms-comm-adminLinksListItem");
			writer.RenderBeginTag(HtmlTextWriterTag.Li);
			writer.AddAttribute("class", "ms-link ms-blog-skinSelectorLabel");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.Write(WebPartPageResource.GetString("ChangeSkin"));
			writer.RenderEndTag();
			writer.AddAttribute("class", "ms-link");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			m_blogSkins.RenderControl(writer);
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

	private string PreprocessUrl(string urlToProcess)
	{
		if (!urlToProcess.StartsWith("http", StringComparison.OrdinalIgnoreCase))
		{
			urlToProcess = SPUrlUtility.CombineUrl(SPContext.Current.Web.Url, urlToProcess);
		}
		return urlToProcess;
	}

	internal static SPList TryGetCategoriesList(SPWeb web)
	{
		SPList result = null;
		try
		{
			result = web.GetList(SPUrlUtility.CombineUrl(web.Url, CoreResource.GetString(web.UICulture, ResourceGroup.WebPartPage, "lists_Folder") + "/" + CoreResource.GetString(web.UICulture, ResourceGroup.WebPartPage, "blogcatagories_Folder")));
		}
		catch (FileNotFoundException)
		{
		}
		return result;
	}
}
