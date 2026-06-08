using System.Web;

namespace Microsoft.SharePoint.SoapServer;

public class ExcelRestHandler : IHttpHandler
{
	public bool IsReusable => false;

	public void ProcessRequest(HttpContext context)
	{
		ExcelRest.ProcessExcelRestRequest(context);
	}
}
