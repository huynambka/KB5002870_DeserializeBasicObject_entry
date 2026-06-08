using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

internal interface IWebs
{
	SPChunkedStringBuffer GetWebCollection();

	string GetWeb(string WebName);

	SPChunkedStringBuffer GetListTemplates();

	SPChunkedStringBuffer GetAllSubWebCollection();

	string WebUrlFromPageUrl(string pageUrl);

	CustomizedPageStatus GetCustomizedPageStatus(string fileUrl);

	void RevertFileContentStream(string fileUrl);

	void RevertAllFileContentStreams();

	void CustomizeCss(string cssFile);

	void RevertCss(string cssFile);

	string GetObjectIdFromUrl(string objectUrl);
}
