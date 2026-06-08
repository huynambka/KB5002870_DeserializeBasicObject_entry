using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "ServiceNotProvisionedException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class ServiceNotProvisionedException : DataOperationException
{
	private string ServiceNameField;

	[DataMember]
	public string ServiceName
	{
		get
		{
			return ServiceNameField;
		}
		set
		{
			ServiceNameField = value;
		}
	}
}
