using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "TrackingHeader", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class TrackingHeader : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private Guid CorrelationIdField;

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
	public Guid CorrelationId
	{
		get
		{
			return CorrelationIdField;
		}
		set
		{
			CorrelationIdField = value;
		}
	}
}
