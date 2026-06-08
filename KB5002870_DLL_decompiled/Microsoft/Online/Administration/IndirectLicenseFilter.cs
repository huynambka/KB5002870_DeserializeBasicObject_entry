using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "IndirectLicenseFilter", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class IndirectLicenseFilter : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private bool HasErrorsOnlyField;

	private Guid ReferenceObjectIdField;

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
	public bool HasErrorsOnly
	{
		get
		{
			return HasErrorsOnlyField;
		}
		set
		{
			HasErrorsOnlyField = value;
		}
	}

	[DataMember]
	public Guid ReferenceObjectId
	{
		get
		{
			return ReferenceObjectIdField;
		}
		set
		{
			ReferenceObjectIdField = value;
		}
	}
}
