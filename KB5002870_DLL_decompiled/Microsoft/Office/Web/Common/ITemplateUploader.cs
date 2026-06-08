using System.IO;
using System.Web;
using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.Web.Common;

public interface ITemplateUploader
{
	TemplateUploader.UploadResult UploadTemplate(BaseDocument baseDocument, int lcid, HttpContextBase context);

	TemplateUploader.UploadResult UploadTemplate(BaseDocument baseDocument, string templateName, int lcid, bool enableRequestLogging, string sessionId, string omexClient = null, string omexCampaign = null, string omexSession = null);

	string GetTemplateNameFromContext(HttpContextBase context);

	string GetValueFromContext(HttpContextBase context, string omexValue);

	string GetTemplateNameFromQuerySignature(string querySignature);

	string GetValueFromQuerySignature(string querySignature, string omexValue);

	int GetTemplateLcid(BaseUser user, string querySignature);

	MemoryStream GetTemplateStream(string extension, string templateName, int lcid, bool enableRequestLogging, string sessionId, string templateUrl = null, string omexClient = null, string omexCampaign = null, string omexSession = null);
}
