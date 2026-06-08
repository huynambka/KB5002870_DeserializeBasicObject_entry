using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "ListPartitionIdsRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class ListPartitionIdsRequest : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private string[] VerifiedDomainsField;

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
	public string[] VerifiedDomains
	{
		get
		{
			return VerifiedDomainsField;
		}
		set
		{
			VerifiedDomainsField = value;
		}
	}
}
