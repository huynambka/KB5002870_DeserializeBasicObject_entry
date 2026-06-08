using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(ChildrenAsProperties = false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class ListBoundTabStrip : TabStrip, IDesignTimeHtmlProvider
{
	private const int TabsListTemplateType = 301;

	private string _ListName = string.Empty;

	private bool _PersistQueryString;

	private string _CSSClassNamePrefix = "ms-ptab";

	private string _CSSFileName;

	private SPList BoundList;

	private SiteMapNodeCollection TabsItemCollection;

	private Hashtable TabNameCache;

	private string NewTabFormUrl = string.Empty;

	private string TabsListDefaultViewUrl = string.Empty;

	private string _LocalizedRenderingError = string.Empty;

	private bool ErrorInRendering;

	private RenderingError _Error;

	private int _UnSelectedTabTrimLength = -1;

	private bool _IsPageInDesignMode;

	private bool _IsPageInDesignModeInited;

	private string _IgnoreQueryStringParameters = string.Empty;

	private string _ResourceIdforListName = string.Empty;

	public string TabNewTabCSSClass = "ms-ptabnt";

	private bool QuitRendering
	{
		get
		{
			return ErrorInRendering;
		}
		set
		{
			ErrorInRendering = value;
		}
	}

	private RenderingError Error
	{
		get
		{
			return _Error;
		}
		set
		{
			_Error = value;
		}
	}

	private SiteMapNodeCollection TabsCollection
	{
		get
		{
			if (TabsItemCollection == null)
			{
				InitTabStripControl();
			}
			return TabsItemCollection;
		}
	}

	private SPList List
	{
		get
		{
			if (BoundList == null)
			{
				InitTabStripControl();
			}
			return BoundList;
		}
	}

	public string CSSClassNamePrefix
	{
		get
		{
			return _CSSClassNamePrefix;
		}
		set
		{
			if (value != null && value.Length > 0)
			{
				_CSSClassNamePrefix = value;
			}
		}
	}

	public string CSSFileName
	{
		get
		{
			return _CSSFileName;
		}
		set
		{
			if (value != null && value.Length > 0)
			{
				_CSSFileName = value;
			}
		}
	}

	public string ListName
	{
		get
		{
			return _ListName;
		}
		set
		{
			if (!string.IsNullOrEmpty(value))
			{
				_ListName = value;
			}
		}
	}

	public string ResourceIdforListName
	{
		get
		{
			return _ResourceIdforListName;
		}
		set
		{
			if (!string.IsNullOrEmpty(value))
			{
				_ResourceIdforListName = value;
			}
		}
	}

	public int UnselectedTabTrimLength
	{
		get
		{
			return _UnSelectedTabTrimLength;
		}
		set
		{
			_UnSelectedTabTrimLength = value;
		}
	}

	public bool PersistQueryString
	{
		get
		{
			return _PersistQueryString;
		}
		set
		{
			_PersistQueryString = value;
		}
	}

	public string IgnoredQueryStringParameters
	{
		get
		{
			return _IgnoreQueryStringParameters;
		}
		set
		{
			_IgnoreQueryStringParameters = value;
		}
	}

	private void EnsureTabStripList()
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected O, but got Unknown
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected I4, but got Unknown
		if (BoundList != null)
		{
			return;
		}
		SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
		if (contextWeb == null || contextWeb.Lists == null)
		{
			ULS.SendTraceTag(926508901u, ULSCat.msoulscat_sitedirectoryutil_cs, ULSTraceLevel.High, "ListBoundTabStrip: Could not find the web or the list collection");
			return;
		}
		if (!string.IsNullOrEmpty(ListName))
		{
			try
			{
				BoundList = contextWeb.Lists[ListName];
				return;
			}
			catch (ArgumentException)
			{
				ULS.SendTraceTag(926508902u, ULSCat.msoulscat_sitedirectoryutil_cs, ULSTraceLevel.High, "Could Not find the list {0} in web url: {1}", ListName, contextWeb.Url);
			}
		}
		foreach (SPList item in (SPBaseCollection)contextWeb.Lists)
		{
			SPList val = item;
			int num = (int)val.BaseTemplate;
			if (num == 301)
			{
				BoundList = val;
				break;
			}
		}
	}

	private void InitTabStripControl()
	{
		//IL_00d8: Expected O, but got Unknown
		SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
		if (contextWeb == null)
		{
			return;
		}
		try
		{
			TabsItemCollection = GetTabStripListItemsInternal();
			if (TabsItemCollection != null)
			{
				TabNameCache = new Hashtable(TabsCollection.Count, StringComparer.CurrentCultureIgnoreCase);
			}
			if (IsPageInDesignMode())
			{
				EnsureTabStripList();
				if (BoundList == null)
				{
					ULS.SendTraceTag(926508903u, ULSCat.msoulscat_sitedirectoryutil_cs, ULSTraceLevel.High, "ListBoundTabStrip: Could not bind to the list with name: {0}}", ListName);
				}
				else
				{
					string text = "?Source=" + SPHttpUtility.UrlKeyValueEncode(SPAlternateUrl.ContextUri.ToString());
					NewTabFormUrl = List.Forms[(PAGETYPE)8].ServerRelativeUrl + text;
					TabsListDefaultViewUrl = List.DefaultViewUrl + text;
				}
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(926508904u, ULSCat.msoulscat_sitedirectoryutil_cs, ULSTraceLevel.Verbose, "ListBoundTabStrip: Could not get the list items from list - {0}", ex2);
		}
	}

	private SiteMapNodeCollection GetTabStripListItemsInternal()
	{
		if (string.IsNullOrEmpty(ListName))
		{
			QuitRendering = true;
			_LocalizedRenderingError = StringResourceManager.GetString((LocStringId)6999);
			Error = RenderingError.ListNotFound;
			return null;
		}
		SPContext current = SPContext.Current;
		if (current == null)
		{
			return null;
		}
		SPWeb web = current.Web;
		if (web == null)
		{
			return null;
		}
		ObjectCacheDataSource objectCacheDataSource = new ObjectCacheDataSource();
		objectCacheDataSource.WebUrl = web.ServerRelativeUrl;
		objectCacheDataSource.ListName = ListName;
		objectCacheDataSource.SelectCommand = "<View><Query><OrderBy><FieldRef Name=\"Order\" Ascending=\"TRUE\" /></OrderBy></Query></View>";
		SiteMapNodeCollection siteMapNodeCollection = objectCacheDataSource.GetView().Select(null) as SiteMapNodeCollection;
		if (siteMapNodeCollection == null || (siteMapNodeCollection != null && siteMapNodeCollection.Count == 0 && !string.IsNullOrEmpty(ResourceIdforListName)))
		{
			string localizedString = SPUtility.GetLocalizedString(ResourceIdforListName, (string)null, web.Language);
			if (!string.IsNullOrEmpty(localizedString))
			{
				objectCacheDataSource.ListName = localizedString;
				siteMapNodeCollection = objectCacheDataSource.GetView().Select(null) as SiteMapNodeCollection;
			}
		}
		return siteMapNodeCollection;
	}

	private string GetPagesDocLibURL()
	{
		SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
		string text = contextWeb.Url;
		if (PublishingWeb.IsPublishingWeb(contextWeb))
		{
			text = text + "/" + PublishingWeb.GetPagesListName(contextWeb);
		}
		text += "/";
		return ServerApplication.GetMappedUrl(ServerApplication.GetCanonicalUrl(text));
	}

	private bool IsPageInDesignMode()
	{
		if (!_IsPageInDesignModeInited)
		{
			_IsPageInDesignModeInited = true;
			_IsPageInDesignMode = false;
			_IsPageInDesignMode = PageUtility.IsPageCurrentlyInSomeEditMode(Page);
		}
		return _IsPageInDesignMode;
	}

	private void RenderDesignModeControls(HtmlTextWriter output)
	{
		RenderDesignModeControls(output, showEditLink: true);
	}

	private void RenderDesignModeControls(HtmlTextWriter output, bool showEditLink)
	{
		output.Write("<tr>");
		output.Write("<td");
		HttpEncodingUtility.HtmlAttributeEncode("class", TabNewTabCSSClass, output);
		output.Write(">");
		output.Write("<img alt=\"\" src=\"" + SPHttpUtility.HtmlUrlAttributeEncode(ResourceFilePath.GlobalAdminImageUrl("rect.gif")) + "\">");
		output.Write("&nbsp;&nbsp;");
		output.Write("<a ");
		HttpEncodingUtility.HtmlAttributeEncode("id", ClientID + "_NewTab", output);
		HttpEncodingUtility.HtmlUrlAttributeEncode("href", NewTabFormUrl, output);
		output.Write(">");
		SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)6997), (TextWriter)output);
		output.Write("</a>");
		output.Write("</td>");
		output.Write("</tr>");
		if (showEditLink)
		{
			output.Write("<tr>");
			output.Write("<td");
			HttpEncodingUtility.HtmlAttributeEncode("class", TabNewTabCSSClass, output);
			output.Write(">");
			output.Write("<img alt=\"\" src=\"" + SPHttpUtility.HtmlUrlAttributeEncode(ResourceFilePath.GlobalAdminImageUrl("rect.gif")) + "\">");
			output.Write("&nbsp;&nbsp;");
			output.Write("<a ");
			HttpEncodingUtility.HtmlAttributeEncode("id", ClientID + "_EditTabs", output);
			HttpEncodingUtility.HtmlUrlAttributeEncode("href", TabsListDefaultViewUrl, output);
			output.Write(">");
			SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)6998), (TextWriter)output);
			output.Write("</a>");
			output.Write("</td>");
			output.Write("</tr>");
		}
	}

	public ListBoundTabStrip()
	{
		base.TabLeftOnImageUrlFileName = "";
		base.TabLeftOnBottomImageUrlFileName = "";
		base.TabLeftOffImageUrlFileName = "";
		base.TabLeftOffBottomImageUrlFileName = "";
		base.TabMiddleOffOffImageUrlFileName = "";
		base.TabMiddleOffOffBottomImageUrlFileName = "";
		base.TabMiddleOffOnImageUrlFileName = "";
		base.TabMiddleOffOnBottomImageUrlFileName = "";
		base.TabMiddleOnOffImageUrlFileName = "";
		base.TabMiddleOnOffBottomImageUrlFileName = "";
		base.TabRightOnImageUrlFileName = "";
		base.TabRightOnBottomImageUrlFileName = "";
		base.TabRightOffImageUrlFileName = "";
		base.TabRightOffBottomImageUrlFileName = "";
	}

	protected override void OnTabClick(TabClickEventArgs tcea)
	{
	}

	private void PreRenderChildren(HtmlTextWriter output)
	{
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Expected O, but got Unknown
		if (QuitRendering)
		{
			return;
		}
		if (IsPageInDesignMode() && List == null)
		{
			QuitRendering = true;
			_LocalizedRenderingError = StringResourceManager.GetString((LocStringId)6999);
			Error = RenderingError.ListNotFound;
			return;
		}
		if (TabsCollection == null || TabsCollection.Count <= 0)
		{
			QuitRendering = true;
			_LocalizedRenderingError = StringResourceManager.GetString((LocStringId)7000);
			Error = RenderingError.NoListItems;
			return;
		}
		if (TabNameCache == null)
		{
			_LocalizedRenderingError = StringResourceManager.GetString((LocStringId)7001);
			QuitRendering = true;
			Error = RenderingError.Error;
			return;
		}
		TabAreaCssClass = CSSClassNamePrefix + "area";
		TabLeftOnCssClass = CSSClassNamePrefix + "ln";
		TabLeftOnBottomCssClass = CSSClassNamePrefix + "lnb";
		TabLeftOffCssClass = CSSClassNamePrefix + "lf";
		TabLeftOffBottomCssClass = CSSClassNamePrefix + "lfb";
		TabMiddleOffOffCssClass = CSSClassNamePrefix + "mff";
		TabMiddleOffOffBottomCssClass = CSSClassNamePrefix + "mffb";
		TabMiddleOffOnCssClass = CSSClassNamePrefix + "mfn";
		TabMiddleOffOnBottomCssClass = CSSClassNamePrefix + "mfnb";
		TabMiddleOnOffCssClass = CSSClassNamePrefix + "mnf";
		TabMiddleOnOffBottomCssClass = CSSClassNamePrefix + "mnfb";
		TabRightOnCssClass = CSSClassNamePrefix + "rn";
		TabRightOnBottomCssClass = CSSClassNamePrefix + "rnb";
		TabRightOffCssClass = CSSClassNamePrefix + "rf";
		TabRightOffBottomCssClass = CSSClassNamePrefix + "rfb";
		TabOnCssClass = CSSClassNamePrefix + "cn";
		TabOnBottomCssClass = CSSClassNamePrefix + "cnb";
		TabOnHoverCssClass = CSSClassNamePrefix + "cnhover";
		TabOffBottomCssClass = CSSClassNamePrefix + "cfb";
		TabOffCssClass = CSSClassNamePrefix + "cf";
		TabOffHoverCssClass = CSSClassNamePrefix + "cfhover";
		TabRightExtensionCssClass = CSSClassNamePrefix + "rx";
		int num = 0;
		checked
		{
			foreach (PortalListItemSiteMapNode item in TabsCollection)
			{
				PortalListItemSiteMapNode val = item;
				string empty = string.Empty;
				try
				{
					if (PersistQueryString && !string.IsNullOrEmpty(IgnoredQueryStringParameters))
					{
						string[] array = IgnoredQueryStringParameters.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
						if (array != null && array.Length > 0)
						{
							Hashtable hashtable = new Hashtable(StringComparer.OrdinalIgnoreCase);
							for (int i = 0; i < array.Length; i++)
							{
								if (array[i] != null && !hashtable.ContainsKey(array[i]))
								{
									hashtable.Add(array[i], string.Empty);
								}
							}
							StringBuilder stringBuilder = new StringBuilder();
							string text = "?";
							foreach (string item2 in HttpContext.Current.Request.QueryString)
							{
								if (item2 != null && !hashtable.ContainsKey(item2))
								{
									string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, item2);
									stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}{1}={2}", new object[3]
									{
										text,
										SPHttpUtility.UrlKeyValueEncode(item2),
										SPHttpUtility.UrlKeyValueEncode(value)
									}));
									text = "&";
								}
							}
							empty = stringBuilder.ToString();
						}
						else
						{
							empty = SPAlternateUrl.ContextUri.Query;
						}
					}
					else
					{
						empty = SPAlternateUrl.ContextUri.Query;
					}
				}
				catch (HttpException)
				{
					empty = "";
					ULS.SendTraceTag(947206256u, ULSCat.msoulscat_sitedirectoryutil_cs, ULSTraceLevel.Medium, "ListBoundTabStrip: Caught HttpException. Possible when opening the page containing this control in SharePoint designer. Setting QueryParams to empty. ");
				}
				ListTab listTab = new ListTab();
				listTab.UnselectedTabTrimLength = UnselectedTabTrimLength;
				listTab.ID = "ListTab_" + num;
				if (val["TabName"] != null)
				{
					listTab.Text = (string)val["TabName"];
				}
				else
				{
					listTab.Text = string.Empty;
				}
				string text3 = GetPagesDocLibURL();
				if (val["Page"] != null)
				{
					text3 += val["Page"];
				}
				string text4 = val["Comments"] as string;
				if (string.IsNullOrEmpty(text4))
				{
					listTab.ToolTip = string.Empty;
				}
				else
				{
					listTab.ToolTip = text4;
				}
				if (PersistQueryString && empty != null)
				{
					text3 += empty;
				}
				listTab.Url = text3;
				Uri uri = new Uri(text3);
				string text5 = null;
				bool flag = true;
				if (TabNameCache.Contains(listTab.Text))
				{
					text5 = (string)TabNameCache[listTab.Text];
					flag = false;
				}
				else
				{
					TabNameCache[listTab.Text] = listTab.ID;
					flag = true;
				}
				Uri uri2 = null;
				try
				{
					uri2 = SPAlternateUrl.ContextUri;
				}
				catch (HttpException)
				{
					uri2 = null;
					ULS.SendTraceTag(947206257u, ULSCat.msoulscat_sitedirectoryutil_cs, ULSTraceLevel.Medium, "ListBoundTabStrip: Caught HttpException. Possible when opening the page containing this control in SharePoint designer. Setting currentUri to empty. ");
				}
				if (uri2 != null)
				{
					string value2 = uri2.AbsolutePath.ToUpperInvariant();
					string text6 = uri.AbsolutePath.ToUpperInvariant();
					if (text6.Contains(value2))
					{
						if (text5 != null && !flag)
						{
							base.Selected = text5;
						}
						else
						{
							base.Selected = listTab.ID;
						}
					}
				}
				if (flag)
				{
					Controls.Add(listTab);
					num++;
				}
			}
		}
	}

	protected override void RenderChildren(HtmlTextWriter output)
	{
		PreRenderChildren(output);
		if (QuitRendering)
		{
			if (Error == RenderingError.NoListItems && !IsPageInDesignMode())
			{
				return;
			}
			output.Write("<td><table width=\"100%\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\"");
			HttpEncodingUtility.HtmlAttributeEncode("class", TabAreaCssClass, output);
			output.Write(">");
			output.Write("<tr><td><span class=\"ms-connerror ms-error\"><a>");
			output.Write(SPHttpUtility.HtmlEncode(_LocalizedRenderingError));
			output.Write("</a></span></td></tr>");
			if (Error != RenderingError.ListNotFound && IsPageInDesignMode())
			{
				if (Error == RenderingError.NoListItems)
				{
					RenderDesignModeControls(output, showEditLink: false);
				}
				else
				{
					RenderDesignModeControls(output, showEditLink: true);
				}
			}
			output.Write("</table></td>");
		}
		else
		{
			base.RenderChildren(output);
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		string text = "\r\n                    function ChangeTabTdClass(td, className)\r\n                    {\r\n                       if(td == null)\r\n                          return;\r\n                       td.className = className;\r\n                    }\r\n             ";
		SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "__TabstripScript__", text);
		if (!string.IsNullOrEmpty(CSSFileName))
		{
			CssRegistration.Register(CSSFileName);
			return;
		}
		SPContext current = SPContext.Current;
		int num = 0;
		if (current != null)
		{
			num = current.Web.UIVersion;
		}
		if (num == 3)
		{
			CssRegistration.Register("Themable/portal.css");
		}
	}

	protected override void Render(HtmlTextWriter output)
	{
		base.Render(output);
		if (!QuitRendering)
		{
			output.Write("<table width=\"100%\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\"");
			HttpEncodingUtility.HtmlAttributeEncode("class", TabAreaCssClass, output);
			output.Write(">");
			if (IsPageInDesignMode())
			{
				RenderDesignModeControls(output);
			}
			output.Write("</table>");
		}
	}

	string IDesignTimeHtmlProvider.GetDesignTimeHtml()
	{
		EventArgs e = new EventArgs();
		OnInit(e);
		OnLoad(e);
		OnPreRender(e);
		StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
		HtmlTextWriter writer = new HtmlTextWriter(stringWriter);
		Render(writer);
		return stringWriter.ToString();
	}
}
