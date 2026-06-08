using System;
using System.Collections.Generic;
using System.Data;
using System.Net;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Xml.Serialization;
using System.Xml.XPath;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ComVisible(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:ServerRenderer")]
public class SearchServerRenderer : DataFormWebPart
{
	private ScriptApplicationManager appManager;

	private ResultScriptWebPart resultsWebPart;

	private string renderError;

	private string controlXslLink;

	private string itemXslLink;

	private static readonly string DefaultItemXslLink = "/_catalogs/masterpage/Display Templates/Server Style Sheets/ServerRenderTemplate.xsl";

	private ResultTablesNavigator navigator;

	private Guid XslFileFieldId = DisplayTemplateFieldId.CrawlerXSLFile;

	internal string ControlXslLink
	{
		get
		{
			return controlXslLink;
		}
		set
		{
			if (!string.IsNullOrEmpty(value))
			{
				controlXslLink = value;
				SetXslLink();
			}
		}
	}

	internal string ItemXslLink
	{
		get
		{
			if (string.IsNullOrEmpty(itemXslLink))
			{
				return DefaultItemXslLink;
			}
			return itemXslLink;
		}
		set
		{
			if (!string.IsNullOrEmpty(value))
			{
				itemXslLink = value;
				SetXslLink();
			}
		}
	}

	public override bool IsGhosted => !isUsingCustomizedXslFiles();

	public override bool CanHaveServerControls => false;

	public SearchServerRenderer(ScriptApplicationManager appManager, ResultScriptWebPart rswp)
	{
		CommonUtility.ConfirmNotNull(appManager, "appManager");
		CommonUtility.ConfirmNotNull(rswp, "resultScriptWebPart");
		this.appManager = appManager;
		resultsWebPart = rswp;
	}

	protected override void ModifyXsltArgumentList(ArgumentClassWrapper argList)
	{
		argList.AddParameter("ItemTemplateId", string.Empty, (object)(string.IsNullOrEmpty(resultsWebPart.ItemTemplateId) ? string.Empty : resultsWebPart.ItemTemplateId));
		argList.AddParameter("RenderTemplateId", string.Empty, (object)resultsWebPart.RenderTemplateId);
		argList.AddParameter("LayoutsVersionURL", string.Empty, (object)SPUtility.ConcatUrls(SPContext.Current.Web.ServerRelativeUrl, SPUtility.ContextLayoutsFolder + "/"));
		int num = 0;
		if (resultsWebPart.SelectedProperties != null)
		{
			num = resultsWebPart.SelectedProperties.Length;
		}
		else if (Configuration.Properties != null)
		{
			num = Configuration.Properties.Count;
		}
		argList.AddParameter("SlotMappingStartIndex", string.Empty, (object)num);
		((DataFormWebPart)this).ModifyXsltArgumentList(argList);
	}

	protected override XPathNavigator GetXPathNavigator(string viewPath)
	{
		navigator = new ResultTablesNavigator();
		return navigator;
	}

	protected override void OnInit(EventArgs e)
	{
		((WebPart)this).OnInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		ICacheManager managerForContextSite = CacheManagerFactory.GetManagerForContextSite();
		SPWeb rootWeb = SPContext.Current.Site.RootWeb;
		if (resultsWebPart != null)
		{
			ControlXslLink = GetXslFileLink(managerForContextSite, rootWeb, resultsWebPart.RenderTemplateId);
			ItemXslLink = GetXslFileLink(managerForContextSite, rootWeb, resultsWebPart.ItemTemplateId);
		}
		SetXslLink();
		((DataFormWebPart)this).OnLoad(e);
	}

	protected override bool HandleXslException(Exception ex)
	{
		ULS.SendTraceTag(1647265u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "XslException occured during Results/ContentBySearch server side rendering: " + ex.GetType());
		if (ex != null && ex.InnerException != null && ex.InnerException is WebException)
		{
			string text = ControlXslLink;
			if (!string.IsNullOrEmpty(ItemXslLink))
			{
				if (!string.IsNullOrEmpty(text))
				{
					text += ";";
				}
				text += ItemXslLink;
			}
			renderError = string.Format(WebPartPlatform.Current.GetLocResourceString(LocStringId.CBSError_XslLoadFailed), text);
			return true;
		}
		return false;
	}

	protected override bool ConnectToDataSourceControl()
	{
		return false;
	}

	protected override void OnPreRender(EventArgs e)
	{
		((DataFormWebPart)this).OnPreRender(e);
	}

	protected override void Render(HtmlTextWriter writer)
	{
		SetUpXPathNavigator();
		((BaseXsltDataWebPart)this).Render(writer);
	}

	protected override void CreateChildControls()
	{
		((DataFormWebPart)this).CreateChildControls();
		DisplayRenderErrorIfAny();
	}

	protected override bool RequiresWebPartClientScript()
	{
		return false;
	}

	private void DisplayRenderErrorIfAny()
	{
		if (!string.IsNullOrEmpty(renderError))
		{
			LiteralControl child = new LiteralControl(renderError);
			((Control)(object)this).Controls.Add(child);
		}
	}

	private void SetUpXPathNavigator()
	{
		if (navigator != null && appManager != null && !string.IsNullOrEmpty(resultsWebPart.QueryGroupName))
		{
			ContentBySearchWebPart contentBySearchWebPart = resultsWebPart as ContentBySearchWebPart;
			Dictionary<string, List<string>> slotMappings = null;
			if (contentBySearchWebPart != null)
			{
				slotMappings = (string.IsNullOrEmpty(contentBySearchWebPart.PropertyMappings) ? ResultScriptWebPart.ParsePropertyMappingsString(GetManagedPropertyMapping(resultsWebPart.ItemTemplateId)) : ResultScriptWebPart.ParsePropertyMappingsString(contentBySearchWebPart.PropertyMappings));
			}
			ResultTableCollection syncResult = appManager.GetSyncResult(resultsWebPart.QueryGroupName, overrideForcedAsync: true);
			navigator.ConnectToResultTableCollection(syncResult, slotMappings);
			if (resultsWebPart.SelectedProperties != null)
			{
				navigator.AllowedProperties.AddRange(resultsWebPart.SelectedProperties);
			}
			else if (Configuration.Properties != null)
			{
				string[] array = new string[Configuration.Properties.Count];
				Configuration.Properties.CopyTo(array, 0);
				navigator.AllowedProperties.AddRange(array);
			}
			if (contentBySearchWebPart != null)
			{
				navigator.TargetResultTables.Add(contentBySearchWebPart.TargetResultTable);
				navigator.StartingItemIndex = contentBySearchWebPart.StartingItemIndex;
			}
		}
	}

	private static void PopulateSlotValue(DataRow row, Dictionary<string, List<string>> mappingLookup)
	{
		foreach (KeyValuePair<string, List<string>> item in mappingLookup)
		{
			foreach (string item2 in item.Value)
			{
				if (row[item2] != null && !string.IsNullOrEmpty(row[item2].ToString()))
				{
					row[item.Key] = row[item2];
					break;
				}
			}
		}
	}

	private void SetXslLink()
	{
		string text = "";
		text += "<xsl:stylesheet xmlns:x=\"http://www.w3.org/2001/XMLSchema\"";
		text += " version=\"1.0\"";
		text += " xmlns:xsl=\"http://www.w3.org/1999/XSL/Transform\"";
		text += " xmlns:cbswrt=\"http://schemas.microsoft.com/WebParts/v3/ContentBySearch/runtime\"";
		text += " >";
		if (!string.IsNullOrEmpty(ControlXslLink))
		{
			text = ((!ControlXslLink.StartsWith("http")) ? (text + " <xsl:import href=\"" + MakeSiteRelativeUrl(MakeServerRelativeUrl(ControlXslLink)) + "\" />") : (text + " <xsl:import href=\"" + ControlXslLink + "\" />"));
		}
		if (!string.IsNullOrEmpty(ItemXslLink))
		{
			text = ((!ItemXslLink.StartsWith("http")) ? (text + " <xsl:import href=\"" + MakeSiteRelativeUrl(MakeServerRelativeUrl(ItemXslLink)) + "\" />") : (text + " <xsl:import href=\"" + ItemXslLink + "\" />"));
		}
		text += " </xsl:stylesheet>";
		((DataFormWebPart)this).Xsl = text;
	}

	internal static string MakeServerRelativeUrl(string url)
	{
		if (url.StartsWith("http"))
		{
			return url;
		}
		string serverRelativeUrl = SPContext.GetContext(HttpContext.Current).Site.ServerRelativeUrl;
		return concatenateUrls(serverRelativeUrl, url);
	}

	private static string concatenateUrls(string urlA, string urlB)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(urlA);
		if (string.Compare("/", urlB, StringComparison.OrdinalIgnoreCase) == 0)
		{
			return stringBuilder.ToString();
		}
		if (urlA.EndsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			if (urlB.StartsWith("/", StringComparison.OrdinalIgnoreCase))
			{
				stringBuilder.Append(urlB.Substring(1));
			}
			else
			{
				stringBuilder.Append(urlB);
			}
		}
		else if (urlB.StartsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			stringBuilder.Append(urlB);
		}
		else
		{
			stringBuilder.Append("/");
			stringBuilder.Append(urlB);
		}
		return stringBuilder.ToString();
	}

	private static string MakeSiteRelativeUrl(string xslServerRelativeUrl)
	{
		SPSite site = SPContext.Current.Site;
		string serverRelativeUrl = site.ServerRelativeUrl;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("http://localhost");
		stringBuilder.Append(serverRelativeUrl);
		if (!serverRelativeUrl.EndsWith("/", StringComparison.Ordinal))
		{
			stringBuilder.Append("/");
		}
		Uri uri = new Uri(stringBuilder.ToString(), UriKind.Absolute);
		Uri uri2 = new Uri("http://localhost" + xslServerRelativeUrl, UriKind.Absolute);
		Uri uri3 = uri.MakeRelativeUri(uri2);
		string text = uri3.ToString();
		if (!text.StartsWith("/", StringComparison.Ordinal))
		{
			text = text.Insert(0, "/");
		}
		return HttpEncodingUtility.UrlPathDecode(text);
	}

	internal static string GetManagedPropertyMapping(string displayTemplateLink)
	{
		return GetCachedItemFieldValue(displayTemplateLink, DisplayTemplateFieldId.ManagedPropertyMapping) as string;
	}

	private string GetXslFileLink(ICacheManager cacheManager, SPWeb web, string displayTemplateLink)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		object cachedItemFieldValue = GetCachedItemFieldValue(cacheManager, web, displayTemplateLink, XslFileFieldId);
		if (cachedItemFieldValue != null)
		{
			SPFieldUrlValue val = new SPFieldUrlValue(cachedItemFieldValue as string);
			return val.Url;
		}
		return "";
	}

	internal static object GetCachedItemFieldValue(string itemUrlLink, Guid itemFieldId)
	{
		if (SPContext.Current == null || SPContext.Current.Site == null || SPContext.Current.Site.RootWeb == null)
		{
			return null;
		}
		ICacheManager managerForContextSite = CacheManagerFactory.GetManagerForContextSite();
		SPWeb rootWeb = SPContext.Current.Site.RootWeb;
		return GetCachedItemFieldValue(managerForContextSite, rootWeb, itemUrlLink, itemFieldId);
	}

	internal static object GetCachedItemFieldValue(ICacheManager cacheManager, SPWeb web, string itemUrlLink, Guid itemFieldId)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		object result = null;
		string text = "~sitecollection";
		if (!string.IsNullOrEmpty(itemUrlLink) && itemUrlLink.StartsWith(text))
		{
			string text2 = MakeServerRelativeUrl(itemUrlLink.Substring(text.Length));
			SPMonitoredScope val = new SPMonitoredScope("Search GetCachedItemFieldValue");
			try
			{
				ICachedListItem val2 = cacheManager.ObjectFactory.CreateListItemFromUrl(text2, web, false);
				if (val2 != null)
				{
					try
					{
						result = val2[itemFieldId];
					}
					catch (ArgumentException)
					{
						ULS.SendTraceTag(1652237u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "GetCachedItemFieldValue: Could not find field ID [{0}] in cached list item [{1}]", itemFieldId.ToString(), "<PII itemUrlLink>");
						result = null;
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		return result;
	}

	private bool isUsingCustomizedXslFiles()
	{
		SPWeb rootWeb = SPContext.Current.Site.RootWeb;
		ICacheManager managerForContextSite = CacheManagerFactory.GetManagerForContextSite();
		if (checkXSLFileIsCustomized(managerForContextSite, rootWeb, itemXslLink, DefaultItemXslLink))
		{
			return true;
		}
		return false;
	}

	private static bool checkXSLFileIsCustomized(ICacheManager cacheManager, SPWeb web, string fileLink, string defaultLink)
	{
		if (!string.IsNullOrEmpty(fileLink))
		{
			return true;
		}
		string text = MakeServerRelativeUrl(defaultLink);
		if (!string.IsNullOrEmpty(text))
		{
			ICachedListItem val = cacheManager.ObjectFactory.CreateListItemFromUrl(text, web, false);
			if (val != null)
			{
				string fileUIVersionLabel = val.FileUIVersionLabel;
				return !fileUIVersionLabel.Equals("1.0", StringComparison.OrdinalIgnoreCase);
			}
			return false;
		}
		return false;
	}
}
