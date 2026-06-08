using System;
using System.IO;
using System.Threading.Tasks;

namespace Microsoft.Office.Web.Common;

public interface ITemplateServiceUtils
{
	Task<MemoryStream> OpenTemplateStreamAsync(BaseTemplateServiceRequestor requestor, string templateName, string fileExtension, int lcid, Guid correlationGuid, string templateUrl = null, string omexClient = null, string omexCampaign = null, string omexSession = null);

	Task<string> GetTemplateListJsonAsync(BaseTemplateServiceRequestor requestor, string appCode, int templateCount, int lcid, Guid correlationGuid);
}
