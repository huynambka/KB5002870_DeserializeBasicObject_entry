using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server;

public class WcfProxyBase<TChannel> where TChannel : class
{
	protected WcfProxyBase(string serviceActivationName, ContextInfoHeader contextInfoHeader, ImpersonationHeader impersonationHeader)
	{
	}
}
