using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server;

public class WcfWorkflowProxyBase<TChannel> : WcfProxyBase<TChannel> where TChannel : class
{
	protected WcfWorkflowProxyBase()
		: base((string)null, (ContextInfoHeader)null, (ImpersonationHeader)null)
	{
	}
}
