using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.Publishing.Design;

[DebuggerStepThrough]
[EditorBrowsable(EditorBrowsableState.Advanced)]
[GeneratedCode("System.ServiceModel", "4.0.0.0")]
[MessageContract(IsWrapped = false)]
internal class ExecuteProxyUpdatesResponse
{
	[MessageBodyMember(Name = "ExecuteProxyUpdatesResponse", Namespace = "http://microsoft.com/sharepoint/webpartpages", Order = 0)]
	public ExecuteProxyUpdatesResponseBody Body;

	public ExecuteProxyUpdatesResponse()
	{
	}

	public ExecuteProxyUpdatesResponse(ExecuteProxyUpdatesResponseBody body)
	{
		Body = body;
	}
}
