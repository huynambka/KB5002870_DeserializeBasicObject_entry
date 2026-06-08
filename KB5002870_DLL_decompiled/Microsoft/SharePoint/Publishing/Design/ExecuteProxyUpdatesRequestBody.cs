using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Publishing.Design;

[DataContract(Namespace = "http://microsoft.com/sharepoint/webpartpages")]
[DebuggerStepThrough]
[EditorBrowsable(EditorBrowsableState.Advanced)]
[GeneratedCode("System.ServiceModel", "4.0.0.0")]
internal class ExecuteProxyUpdatesRequestBody
{
	[DataMember(EmitDefaultValue = false, Order = 0)]
	public string updateData;

	public ExecuteProxyUpdatesRequestBody()
	{
	}

	public ExecuteProxyUpdatesRequestBody(string updateData)
	{
		this.updateData = updateData;
	}
}
