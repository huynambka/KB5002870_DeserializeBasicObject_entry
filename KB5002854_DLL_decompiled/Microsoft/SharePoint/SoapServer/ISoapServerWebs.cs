namespace Microsoft.SharePoint.SoapServer;

public interface ISoapServerWebs
{
	SoapXmlElement GetWebCollection();

	SoapXmlElement GetWeb(string WebName);

	SoapXmlElement GetListTemplates();

	SoapXmlElement GetAllSubWebCollection();

	string WebUrlFromPageUrl(string pageUrl);

	CustomizedPageStatus GetCustomizedPageStatus(string fileUrl);

	void RevertFileContentStream(string fileUrl);

	void RevertAllFileContentStreams();

	void CustomizeCss(string cssFile);

	void RevertCss(string cssFile);
}
