namespace Microsoft.SharePoint.SoapServer;

public interface ISoapServerViews
{
	SoapXmlElement GetView(string strListName, string strViewName);

	SoapXmlElement GetViewHtml(string strListName, string strViewName);

	void DeleteView(string strListName, string strViewID);

	SoapXmlElement AddView(string ListName, string ViewName, SoapXmlElement ViewFields, SoapXmlElement Query, SoapXmlElement RowLimit, string Type, bool MakeViewDefault);

	SoapXmlElement UpdateView(string ListName, string ViewName, SoapXmlElement ViewProperties, SoapXmlElement Query, SoapXmlElement ViewFields, SoapXmlElement Aggregations, SoapXmlElement Formats, SoapXmlElement Rowlimit);

	SoapXmlElement UpdateViewHtml(string ListName, string ViewName, SoapXmlElement ViewProperties, SoapXmlElement Toolbar, SoapXmlElement ViewHeader, SoapXmlElement ViewBody, SoapXmlElement ViewFooter, SoapXmlElement ViewEmpty, SoapXmlElement RowLimitExceeded, SoapXmlElement Query, SoapXmlElement ViewFields, SoapXmlElement Aggregations, SoapXmlElement Formats, SoapXmlElement Rowlimit);

	SoapXmlElement UpdateViewHtml2(string ListName, string ViewName, SoapXmlElement ViewProperties, SoapXmlElement Toolbar, SoapXmlElement ViewHeader, SoapXmlElement ViewBody, SoapXmlElement ViewFooter, SoapXmlElement ViewEmpty, SoapXmlElement RowLimitExceeded, SoapXmlElement Query, SoapXmlElement ViewFields, SoapXmlElement Aggregations, SoapXmlElement Formats, SoapXmlElement Rowlimit, string OpenApplicationExtension);

	SoapXmlElement GetViewCollection(string ListName);
}
