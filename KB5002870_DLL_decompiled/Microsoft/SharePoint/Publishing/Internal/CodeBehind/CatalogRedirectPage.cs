using System;
using System.Linq;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class CatalogRedirectPage : UnsecuredLayoutsPageBase
{
	protected override void OnLoad(EventArgs e)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected O, but got Unknown
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected O, but got Unknown
		string text = SPHttpUtility.UrlKeyValueDecode(((Page)this).Request.QueryString["Url"]);
		if (string.IsNullOrEmpty(text))
		{
			Send404();
		}
		ICacheManager managerForContextSite = CacheManagerFactory.GetManagerForContextSite();
		ICachedArea cachedArea = null;
		if (managerForContextSite != null && managerForContextSite.ObjectFactory != null)
		{
			cachedArea = managerForContextSite.ObjectFactory.RootArea;
		}
		if (cachedArea == null)
		{
			Send404();
		}
		CachedCatalogInfo cachedCatalogInfo = CatalogUrlRewriter.GetCachedCatalogInfo(cachedArea, text);
		if (cachedCatalogInfo == null)
		{
			Send404();
		}
		string empty = string.Empty;
		KeywordQuery val = new KeywordQuery(SPContext.Current.Web);
		try
		{
			((Query)val).QueryText = "path:\"" + text + "\"";
			((Query)val).SourceId = cachedCatalogInfo.ResultSourceId;
			val.SortList.Add("Created", (SortDirection)1);
			((Query)val).Timeout = 0;
			((Query)val).TrimDuplicates = true;
			val.SelectProperties.Add("Path");
			SearchExecutor val2 = new SearchExecutor();
			ResultTableCollection val3 = val2.ExecuteQuery((Query)(object)val);
			if (val3.Exists(KnownTableTypes.RelevantResults))
			{
				ResultTable val4 = val3.Filter("TableType", KnownTableTypes.RelevantResults).Single((ResultTable relevantTable) => relevantTable.QueryRuleId == Guid.Empty);
				if (val4 != null && val4.ResultRows.Count >= 1 && val4.Table.Columns.Contains("Path"))
				{
					empty = val4.Table.Rows[0]["Path"].ToString();
					((Control)(object)this).Context.Response.RedirectPermanent(empty, endResponse: false);
					((Control)(object)this).Context.ApplicationInstance.CompleteRequest();
					return;
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		Send404();
	}

	private void Send404()
	{
		((Page)this).Response.StatusCode = 404;
		((Page)this).Response.Clear();
		((Page)this).Response.Flush();
		((Control)(object)this).Context.ApplicationInstance.CompleteRequest();
	}
}
