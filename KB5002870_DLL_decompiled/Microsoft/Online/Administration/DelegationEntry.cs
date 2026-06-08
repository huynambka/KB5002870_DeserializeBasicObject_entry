using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "DelegationEntry", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class DelegationEntry : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private Guid ClientAppIdField;

	private byte[] DelegationScopeField;

	private int DelegationTypeField;

	private DateTime? EndTimeField;

	private Guid ResourceAppIdField;

	private byte[] UserIdentifierField;

	private int? UserIdentifierTypeField;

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
	public Guid ClientAppId
	{
		get
		{
			return ClientAppIdField;
		}
		set
		{
			ClientAppIdField = value;
		}
	}

	[DataMember]
	public byte[] DelegationScope
	{
		get
		{
			return DelegationScopeField;
		}
		set
		{
			DelegationScopeField = value;
		}
	}

	[DataMember]
	public int DelegationType
	{
		get
		{
			return DelegationTypeField;
		}
		set
		{
			DelegationTypeField = value;
		}
	}

	[DataMember]
	public DateTime? EndTime
	{
		get
		{
			return EndTimeField;
		}
		set
		{
			EndTimeField = value;
		}
	}

	[DataMember]
	public Guid ResourceAppId
	{
		get
		{
			return ResourceAppIdField;
		}
		set
		{
			ResourceAppIdField = value;
		}
	}

	[DataMember]
	public byte[] UserIdentifier
	{
		get
		{
			return UserIdentifierField;
		}
		set
		{
			UserIdentifierField = value;
		}
	}

	[DataMember]
	public int? UserIdentifierType
	{
		get
		{
			return UserIdentifierTypeField;
		}
		set
		{
			UserIdentifierTypeField = value;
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
