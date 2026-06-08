using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "IndirectLicenseError", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class IndirectLicenseError : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private AccountSkuIdentifier AccountSkuField;

	private string ErrorField;

	private Guid ReferencedObjectIdField;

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
	public AccountSkuIdentifier AccountSku
	{
		get
		{
			return AccountSkuField;
		}
		set
		{
			AccountSkuField = value;
		}
	}

	[DataMember]
	public string Error
	{
		get
		{
			return ErrorField;
		}
		set
		{
			ErrorField = value;
		}
	}

	[DataMember]
	public Guid ReferencedObjectId
	{
		get
		{
			return ReferencedObjectIdField;
		}
		set
		{
			ReferencedObjectIdField = value;
		}
	}
}
