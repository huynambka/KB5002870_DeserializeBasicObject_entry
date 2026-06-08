using System;
using System.Text;
using Microsoft.Security.Application;

namespace Microsoft.SharePoint.Spx.WebSite.Controls;

public sealed class MsnStockService
{
	private MsnStockService()
	{
	}

	public static string GetStockQuotesXml(string symbols)
	{
		if (symbols != null)
		{
			symbols = symbols.Trim();
			if (!symbols.StartsWith("jp:", StringComparison.OrdinalIgnoreCase) && symbols.Length != 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(WebConfigManager.GetConfigData("StockServiceUrl"));
				stringBuilder.Append("StockQuotes.aspx?symbols=");
				stringBuilder.Append(AntiXss.UrlEncode(symbols));
				return HtmlUtility.GetWebData(stringBuilder.ToString());
			}
		}
		return null;
	}

	public static string FindSymbolXml(string searchStr)
	{
		if (searchStr != null)
		{
			searchStr = searchStr.Trim();
			if (searchStr.Length != 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(WebConfigManager.GetConfigData("StockServiceUrl"));
				stringBuilder.Append("StockSearch.aspx?findsymbol=");
				stringBuilder.Append(AntiXss.UrlEncode(searchStr));
				return HtmlUtility.GetWebData(stringBuilder.ToString());
			}
		}
		return null;
	}
}
