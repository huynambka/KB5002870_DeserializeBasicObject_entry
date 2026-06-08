using System;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.WebControls;

public class ColumnFilterCAMLGeneratorControl : WebControl
{
	protected override void OnLoad(EventArgs e)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		base.OnLoad(e);
		if (!string.IsNullOrEmpty(Context.Request.QueryString["ProcessQStringToCAML"]))
		{
			SPList val = (SPList)Context.Items["SPList"];
			string text = (string)Context.Items["ProcessedViewXml"];
			if (val != null && !string.IsNullOrEmpty(text))
			{
				Context.Items["ProcessedViewXml"] = GetIndexedXmlFromFilteredXml(val, text, Context.Request.QueryString["IndexKey"]);
			}
		}
	}

	private static string GetIndexedXmlFromFilteredXml(SPList list, string strViewXml, string strIndex)
	{
		ParsedCamlQuery parsedQuery = new ParsedCamlQuery(strViewXml);
		IndexedQueryCollection applicableIndexedQueries = IndexedQuery.GetApplicableIndexedQueries(parsedQuery, list);
		if (applicableIndexedQueries == null || applicableIndexedQueries.Count == 0)
		{
			return strViewXml;
		}
		IndexedQuery indexedQuery;
		if (strIndex == null)
		{
			indexedQuery = applicableIndexedQueries[0];
		}
		else
		{
			indexedQuery = applicableIndexedQueries[strIndex];
			if (indexedQuery == null)
			{
				return strViewXml;
			}
		}
		return indexedQuery.GenerateIndexedQueryXml();
	}
}
