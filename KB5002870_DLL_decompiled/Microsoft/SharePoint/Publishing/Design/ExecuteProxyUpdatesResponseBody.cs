using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Publishing.Design;

[DataContract(Namespace = "http://microsoft.com/sharepoint/webpartpages")]
[DebuggerStepThrough]
[EditorBrowsable(EditorBrowsableState.Advanced)]
[GeneratedCode("System.ServiceModel", "4.0.0.0")]
internal class ExecuteProxyUpdatesResponseBody
{
	[DataMember(EmitDefaultValue = false, Order = 0)]
	public string ExecuteProxyUpdatesResult;

	public ExecuteProxyUpdatesResponseBody()
	{
	}

	public ExecuteProxyUpdatesResponseBody(string executeProxyUpdatesResult)
	{
		ExecuteProxyUpdatesResult = executeProxyUpdatesResult;
	}
}
