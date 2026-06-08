using System.Diagnostics;
using System.Net;
using System.Web;

namespace Microsoft.SharePoint.Administration;

internal class SPRoutingReverseProxyState
{
	public SPRequestManagementSettings Settings { get; set; }

	public SPRoutingMachineInfo Machine { get; set; }

	public HttpContext Context { get; set; }

	public string ConnectionId { get; set; }

	public Stopwatch ProxyResponseDuration { get; set; }

	public Stopwatch ProxyUploadDuration { get; set; }

	public Stopwatch ProxyDownloadDuration { get; set; }

	public HttpWebRequest ProxyRequest { get; set; }

	public HttpWebResponse ProxyResponse { get; set; }

	public HttpWorkerRequest HttpWorkerRequest { get; set; }
}
