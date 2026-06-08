using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.Publishing.Design;

[DebuggerStepThrough]
[EditorBrowsable(EditorBrowsableState.Advanced)]
[GeneratedCode("System.ServiceModel", "4.0.0.0")]
[MessageContract(IsWrapped = false)]
internal class ExecuteProxyUpdatesRequest
{
	[MessageBodyMember(Name = "ExecuteProxyUpdates", Namespace = "http://microsoft.com/sharepoint/webpartpages", Order = 0)]
	public ExecuteProxyUpdatesRequestBody Body;

	public ExecuteProxyUpdatesRequest()
	{
	}

	public ExecuteProxyUpdatesRequest(ExecuteProxyUpdatesRequestBody body)
	{
		Body = body;
	}
}
