using System.Collections.Generic;
using System.Web;

namespace Microsoft.SharePoint.Publishing;

internal class CatalogSearchContext
{
	private const string CatalogSearchContextKey = "CatalogSearchContext";

	internal static string CatalogDoNotOverwriteKey = "DoNotOverwriteCatalogPath";

	internal static string LogAnalyticsForCatalogPage = "LogAnalyticsForCatalogPage";

	private Dictionary<string, string> contextData = new Dictionary<string, string>();

	internal static CatalogSearchContext Current
	{
		get
		{
			HttpContext current = HttpContext.Current;
			CatalogSearchContext catalogSearchContext = ((current == null) ? new CatalogSearchContext() : (current.Items["CatalogSearchContext"] as CatalogSearchContext));
			if (catalogSearchContext == null)
			{
				catalogSearchContext = new CatalogSearchContext();
				current.Items["CatalogSearchContext"] = catalogSearchContext;
			}
			return catalogSearchContext;
		}
	}

	private CatalogSearchContext()
	{
	}

	internal string GetContextValue(string propertyName)
	{
		if (!string.IsNullOrEmpty(propertyName) && contextData.ContainsKey(propertyName))
		{
			return contextData[propertyName];
		}
		return string.Empty;
	}

	internal void SetContextValue(string propertyName, string propertyValue)
	{
		if (!string.IsNullOrEmpty(propertyName))
		{
			contextData[propertyName] = propertyValue;
		}
	}
}
