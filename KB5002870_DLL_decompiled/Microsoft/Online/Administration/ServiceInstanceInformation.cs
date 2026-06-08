using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "ServiceInstanceInformation", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class ServiceInstanceInformation : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private string ServiceInstanceField;

	private ServiceEndpoint[] ServiceInstanceEndpointsField;

	public ExtensionDataObject ExtensionData
	{
		get
		{
			return extensionDataField;
		}
		set
		{
			extensionDataField = value;
		}
	}

	[DataMember]
	public string ServiceInstance
	{
		get
		{
			return ServiceInstanceField;
		}
		set
		{
			ServiceInstanceField = value;
		}
	}

	[DataMember]
	public ServiceEndpoint[] ServiceInstanceEndpoints
	{
		get
		{
			return ServiceInstanceEndpointsField;
		}
		set
		{
			ServiceInstanceEndpointsField = value;
		}
	}
}
