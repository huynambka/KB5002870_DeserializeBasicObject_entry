using System.Net.WebSockets;
using System.Threading.Tasks;
using System.Web;
using System.Web.WebSockets;

namespace Microsoft.Office.Web.Common.Proxy;

public interface IWebSocketProxy
{
	Task ProcessRequestAsync(AspNetWebSocketContext wsContext, ClientWebSocket outgoingSocket);

	Task<ClientWebSocket> Connect(HttpContextBase httpContext);
}
