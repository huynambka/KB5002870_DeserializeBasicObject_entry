using System.Web;

namespace Microsoft.Office.Web.Common.WebService;

public class DefaultBrowserLogProcessorFactory : IBrowserLogProcessorFactory
{
	public IBrowserLogProcessor CreateInstance(BrowserUlsLogBatch batch, HttpContext context)
	{
		return new DefaultBrowserLogProcessor();
	}
}
