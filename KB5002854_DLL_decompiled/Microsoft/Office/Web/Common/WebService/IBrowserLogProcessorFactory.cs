using System.Web;

namespace Microsoft.Office.Web.Common.WebService;

public interface IBrowserLogProcessorFactory
{
	IBrowserLogProcessor CreateInstance(BrowserUlsLogBatch batch, HttpContext context);
}
