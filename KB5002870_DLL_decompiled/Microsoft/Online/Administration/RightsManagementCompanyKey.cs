using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "RightsManagementCompanyKey", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class RightsManagementCompanyKey : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private byte[] DataField;

	private Guid KeyIdentifierField;

	private int VersionField;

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
	public byte[] Data
	{
		get
		{
			return DataField;
		}
		set
		{
			DataField = value;
		}
	}

	[DataMember]
	public Guid KeyIdentifier
	{
		get
		{
			return KeyIdentifierField;
		}
		set
		{
			KeyIdentifierField = value;
		}
	}

	[DataMember]
	public int Version
	{
		get
		{
			return VersionField;
		}
		set
		{
			VersionField = value;
		}
	}
}
