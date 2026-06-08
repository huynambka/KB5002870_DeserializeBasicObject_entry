using System;
using System.Diagnostics.CodeAnalysis;
using Microsoft.OData.UriParser;

namespace Microsoft.OData;

public static class ODataUriExtensions
{
	[SuppressMessage("DataWeb.Usage", "AC0018:SystemUriEscapeDataStringRule", Justification = "Values passed to this method are model elements like property names or keywords.")]
	public static Uri BuildUri(this ODataUri odataUri, ODataUrlKeyDelimiter urlKeyDelimiter)
	{
		NodeToStringBuilder nodeToStringBuilder = new NodeToStringBuilder();
		SelectExpandClauseToStringBuilder selectExpandClauseToStringBuilder = new SelectExpandClauseToStringBuilder();
		string text = string.Empty;
		bool writeQueryPrefix = true;
		if (odataUri.Filter != null)
		{
			text = WriteQueryPrefixOrSeparator(writeQueryPrefix, text);
			writeQueryPrefix = false;
			text = text + "$filter" + "=" + Uri.EscapeDataString(nodeToStringBuilder.TranslateFilterClause(odataUri.Filter));
		}
		if (odataUri.SelectAndExpand != null)
		{
			string text2 = selectExpandClauseToStringBuilder.TranslateSelectExpandClause(odataUri.SelectAndExpand, firstFlag: true);
			if (!string.IsNullOrEmpty(text2))
			{
				text = WriteQueryPrefixOrSeparator(writeQueryPrefix, text);
				writeQueryPrefix = false;
				text += text2;
			}
		}
		if (odataUri.OrderBy != null)
		{
			text = WriteQueryPrefixOrSeparator(writeQueryPrefix, text);
			writeQueryPrefix = false;
			text = text + "$orderby" + "=" + Uri.EscapeDataString(nodeToStringBuilder.TranslateOrderByClause(odataUri.OrderBy));
		}
		if (odataUri.Top.HasValue)
		{
			text = WriteQueryPrefixOrSeparator(writeQueryPrefix, text);
			writeQueryPrefix = false;
			text = text + "$top" + "=" + Uri.EscapeDataString(odataUri.Top.ToString());
		}
		if (odataUri.Skip.HasValue)
		{
			text = WriteQueryPrefixOrSeparator(writeQueryPrefix, text);
			writeQueryPrefix = false;
			text = text + "$skip" + "=" + Uri.EscapeDataString(odataUri.Skip.ToString());
		}
		if (odataUri.QueryCount.HasValue)
		{
			text = WriteQueryPrefixOrSeparator(writeQueryPrefix, text);
			writeQueryPrefix = false;
			text = text + "$count" + "=" + Uri.EscapeDataString((odataUri.QueryCount == true) ? "true" : "false");
		}
		if (odataUri.Search != null)
		{
			text = WriteQueryPrefixOrSeparator(writeQueryPrefix, text);
			writeQueryPrefix = false;
			text = text + "$search" + "=" + Uri.EscapeDataString(nodeToStringBuilder.TranslateSearchClause(odataUri.Search));
		}
		if (odataUri.ParameterAliasNodes != null && odataUri.ParameterAliasNodes.Count > 0)
		{
			string text3 = nodeToStringBuilder.TranslateParameterAliasNodes(odataUri.ParameterAliasNodes);
			text = (string.IsNullOrEmpty(text3) ? text : (WriteQueryPrefixOrSeparator(writeQueryPrefix, text) + text3));
			writeQueryPrefix = false;
		}
		string uriString = odataUri.Path.ToResourcePathString(urlKeyDelimiter) + text;
		if (!(odataUri.ServiceRoot == null))
		{
			return new Uri(odataUri.ServiceRoot, new Uri(uriString, UriKind.Relative));
		}
		return new Uri(uriString, UriKind.Relative);
	}

	private static string WriteQueryPrefixOrSeparator(bool writeQueryPrefix, string queryOptions)
	{
		if (writeQueryPrefix)
		{
			return queryOptions + "?";
		}
		return queryOptions + "&";
	}
}
