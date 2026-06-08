using System;
using System.Collections.Specialized;
using Microsoft.SharePoint.Search.Extended.Query.Result;

namespace Microsoft.Office.Server.Search.Query.Gateway;

internal class ResultItemSummary
{
	public NameValueCollection Values { get; set; }

	internal ResultItemSummary(IDocumentSummary summary)
	{
		if (summary == null)
		{
			throw new ArgumentNullException("summary");
		}
		Values = new NameValueCollection();
		for (int i = 0; i < summary.FieldCount(); i++)
		{
			IDocumentSummaryField summaryField = summary.GetSummaryField(i);
			Values.Add(summaryField.Name, summaryField.StringValue);
		}
	}
}
