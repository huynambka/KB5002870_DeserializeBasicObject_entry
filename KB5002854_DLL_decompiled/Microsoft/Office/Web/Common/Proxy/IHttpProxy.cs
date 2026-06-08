using System.Threading.Tasks;
using System.Web;

namespace Microsoft.Office.Web.Common.Proxy;

public interface IHttpProxy
{
	Task ProcessRequestAsync(HttpContextBase httpContext);
}
