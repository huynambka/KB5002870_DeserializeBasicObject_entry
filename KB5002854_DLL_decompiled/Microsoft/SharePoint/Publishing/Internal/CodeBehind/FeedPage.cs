using System;
using System.Collections.Specialized;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class FeedPage : Page
{
	public const string CacheKeySyndicationEnabled = "SyndicationEnabled";

	public const string CacheKeyFeedResults = "cacheFeedResults";

	public const string CacheKeyFeedTitle = "cacheFeedTitle";

	public const string CacheKeyFeedDescription = "cacheFeedDescription";

	public const string CacheKeyFeedUseCopyUtil = "cacheFeedUseCopyUtil";

	public const string CacheKeyDataColumnRenames = "cacheFeedDataColumnRenames";

	public const string CacheKeyDataMappings = "cacheFeedDataMappings";

	public const string CacheKeyListGuid = "cacheFeedListGuid";

	public const string CacheKeyWebUrl = "cacheFeedWebUrl";

	internal const string XslParameterName = "xsl";

	internal const string WebParameterName = "web";

	internal const string PageParameterName = "page";

	internal const string WebPartParameterName = "wp";

	private ContentByQueryWebPart.ProcessData webPartProcessDataDelegate;

	internal static bool ValidateQueryParameters(NameValueCollection parameters, out Guid pageGuid, out Guid webPartGuid)
	{
		pageGuid = Guid.Empty;
		webPartGuid = Guid.Empty;
		bool flag = true;
		if (string.IsNullOrEmpty(parameters["xsl"]))
		{
			flag = false;
		}
		else if (string.IsNullOrEmpty(parameters["web"]))
		{
			flag = false;
		}
		else if (!Guid.TryParse(parameters["page"], out pageGuid))
		{
			flag = false;
		}
		else if (!Guid.TryParse(parameters["wp"], out webPartGuid))
		{
			flag = false;
		}
		if (!flag)
		{
			ULS.SendTraceTag(7077900u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Invalid parameters passed in query string to feed.aspx page.");
		}
		return flag;
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		Guid pageGuid = Guid.Empty;
		Guid webPartGuid = Guid.Empty;
		if (!ValidateQueryParameters(base.Request.QueryString, out pageGuid, out webPartGuid))
		{
			base.Response.StatusCode = 400;
			base.Response.End();
		}
		object obj = base.Cache.Get("SyndicationEnabled");
		if (obj == null)
		{
			SPWebApplication val = SPWebApplication.Lookup(CommonUtilities.CurrentUri);
			base.Cache.Insert("SyndicationEnabled", val.SyndicationEnabled, null, DateTime.Now.AddSeconds(30.0), TimeSpan.Zero);
			obj = val.SyndicationEnabled;
		}
		if (!(bool)obj)
		{
			base.Response.StatusCode = 404;
			base.Response.End();
		}
		string text = base.Request.QueryString["xsl"];
		string defaultMainXsl = ConfigurationManager.AppSettings["FeedXsl" + text];
		ContentByQueryWebPart contentByQueryWebPart = new ContentByQueryWebPart(defaultMainXsl, string.Empty, string.Empty);
		((Control)(object)contentByQueryWebPart).ID = text;
		DataTable dataTable = (DataTable)HttpContext.Current.Items["cacheFeedResults"];
		if (dataTable != null)
		{
			contentByQueryWebPart.Data = dataTable;
			contentByQueryWebPart.FeedTitle = (string)HttpContext.Current.Items["cacheFeedTitle"];
			contentByQueryWebPart.FeedDescription = (string)HttpContext.Current.Items["cacheFeedDescription"];
			contentByQueryWebPart.UseCopyUtil = (bool)HttpContext.Current.Items["cacheFeedUseCopyUtil"];
			contentByQueryWebPart.DataColumnRenames = (string)HttpContext.Current.Items["cacheFeedDataColumnRenames"];
			contentByQueryWebPart.DataMappings = (string)HttpContext.Current.Items["cacheFeedDataMappings"];
			contentByQueryWebPart.ListGuid = (string)HttpContext.Current.Items["cacheFeedListGuid"];
			contentByQueryWebPart.WebUrl = (string)HttpContext.Current.Items["cacheFeedWebUrl"];
			contentByQueryWebPart.AddViewFieldsForRSS();
		}
		else
		{
			string web = base.Request.QueryString["web"];
			CbqQueryVersionInfo cbqQueryVersionInfo;
			try
			{
				int cacheTime = Convert.ToInt32(ConfigurationManager.AppSettings["FeedCacheTime"], CultureInfo.InvariantCulture);
				CbqQueryCache cbqQueryCache = new CbqQueryCache(Page.Cache, web, pageGuid, webPartGuid, cacheTime, CommonUtilities.CurrentUri.Query);
				cbqQueryVersionInfo = cbqQueryCache.UserQueryVersionInfo;
			}
			catch (InvalidOperationException)
			{
				cbqQueryVersionInfo = null;
			}
			catch (FileNotFoundException)
			{
				cbqQueryVersionInfo = null;
			}
			catch (ArgumentOutOfRangeException)
			{
				cbqQueryVersionInfo = null;
			}
			if (cbqQueryVersionInfo == null)
			{
				base.Response.StatusCode = 404;
				base.Response.End();
			}
			CrossListQueryInfo versionCrossListQueryInfo = cbqQueryVersionInfo.VersionCrossListQueryInfo;
			contentByQueryWebPart.QueryOverride = versionCrossListQueryInfo.Query;
			contentByQueryWebPart.ListsOverride = EncodeForListsOverride(versionCrossListQueryInfo.Lists);
			contentByQueryWebPart.ListGuid = GetListGuidFromListsOverrideXml(contentByQueryWebPart.ListsOverride);
			contentByQueryWebPart.WebUrl = versionCrossListQueryInfo.WebUrl;
			contentByQueryWebPart.WebsOverride = versionCrossListQueryInfo.Webs;
			contentByQueryWebPart.ViewFieldsOverride = versionCrossListQueryInfo.ViewFields;
			contentByQueryWebPart.UseCache = versionCrossListQueryInfo.UseCache;
			contentByQueryWebPart.FilterByAudience = versionCrossListQueryInfo.FilterByAudience;
			contentByQueryWebPart.ShowUntargetedItems = versionCrossListQueryInfo.ShowUntargetedItems;
			if (versionCrossListQueryInfo.GroupByAudience)
			{
				contentByQueryWebPart.GroupBy = CrossListQueryCacheConstants.AudienceFieldColumnId;
			}
			if (versionCrossListQueryInfo.GroupByAscending)
			{
				contentByQueryWebPart.GroupByDirection = ContentByQueryWebPart.SortDirection.Asc;
			}
			if (versionCrossListQueryInfo.RowLimit == uint.MaxValue)
			{
				contentByQueryWebPart.ItemLimit = -1;
			}
			else
			{
				contentByQueryWebPart.ItemLimit = checked((int)versionCrossListQueryInfo.RowLimit);
			}
			contentByQueryWebPart.FeedTitle = cbqQueryVersionInfo.FeedTitle;
			contentByQueryWebPart.FeedDescription = cbqQueryVersionInfo.FeedDescription;
			contentByQueryWebPart.UseCopyUtil = cbqQueryVersionInfo.UseCopyUtil;
			contentByQueryWebPart.DataColumnRenames = cbqQueryVersionInfo.DataColumnRenames;
			contentByQueryWebPart.DataMappings = cbqQueryVersionInfo.DataMappings;
			webPartProcessDataDelegate = cbqQueryVersionInfo.ProcessDataDelegate;
			HttpContext.Current.Items["cacheFeedTitle"] = contentByQueryWebPart.FeedTitle;
			HttpContext.Current.Items["cacheFeedDescription"] = contentByQueryWebPart.FeedDescription;
			HttpContext.Current.Items["cacheFeedUseCopyUtil"] = contentByQueryWebPart.UseCopyUtil;
			HttpContext.Current.Items["cacheFeedDataColumnRenames"] = contentByQueryWebPart.DataColumnRenames;
			HttpContext.Current.Items["cacheFeedDataMappings"] = contentByQueryWebPart.DataMappings;
			HttpContext.Current.Items["cacheFeedListGuid"] = contentByQueryWebPart.ListGuid;
			HttpContext.Current.Items["cacheFeedWebUrl"] = contentByQueryWebPart.WebUrl;
			contentByQueryWebPart.ProcessDataDelegate = ProcessData;
		}
		((WebPart)contentByQueryWebPart).SuppressWebPartChrome = true;
		Page.Controls.Add((Control)(object)contentByQueryWebPart);
		base.Response.ContentType = "text/xml";
		base.Response.ContentEncoding = Encoding.UTF8;
	}

	protected DataTable ProcessData(DataTable data)
	{
		if (webPartProcessDataDelegate != null)
		{
			data = webPartProcessDataDelegate(data);
		}
		if (HttpContext.Current.Items["cacheFeedResults"] == null)
		{
			HttpContext.Current.Items["cacheFeedResults"] = data;
		}
		return data;
	}

	internal static string EncodeForListsOverride(string query)
	{
		query = query.Replace("{", "{{");
		return query.Replace("}", "}}");
	}

	public static string GetListGuidFromListsOverrideXml(string listsOverride)
	{
		if (!string.IsNullOrEmpty(listsOverride))
		{
			using StringReader input = new StringReader(listsOverride);
			using XmlReader xmlReader = XmlReader.Create(input);
			if (xmlReader.ReadToFollowing("List"))
			{
				string attribute = xmlReader.GetAttribute("ID");
				if (!string.IsNullOrEmpty(attribute))
				{
					return attribute;
				}
			}
		}
		return null;
	}
}
