using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

internal interface IViews
{
	SPChunkedStringBuffer GetView(string strListName, string strViewName);

	SPChunkedStringBuffer GetViewHtml(string strListName, string strViewName);

	void DeleteView(string strListName, string strViewID);

	SPChunkedStringBuffer AddView(string ListName, string ViewName, string ViewFields, string Query, string RowLimit, string type, bool MakeViewDefault);

	SPChunkedStringBuffer UpdateView(string ListName, string ViewName, string ViewProperties, string Query, string ViewFields, string Aggregations, string Formats, string Rowlimit);

	SPChunkedStringBuffer UpdateViewHtml(string ListName, string ViewName, string ViewProperties, string Toolbar, string ViewHeader, string ViewBody, string ViewFooter, string ViewEmpty, string RowLimitExceeded, string Query, string ViewFields, string Aggregations, string Formats, string Rowlimit, string OpenApplicationExtension);

	SPChunkedStringBuffer GetViewCollection(string ListName);
}
