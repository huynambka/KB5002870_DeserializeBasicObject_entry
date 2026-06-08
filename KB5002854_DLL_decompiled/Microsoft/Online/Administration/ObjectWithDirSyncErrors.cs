using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "ObjectWithDirSyncErrors", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class ObjectWithDirSyncErrors : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private string DisplayNameField;

	private string ImmutableIdField;

	private DateTime? LastDirSyncTimeField;

	private Guid? ObjectIdField;

	private string ObjectTypeField;

	private DirSyncProvisioningError[] ProvisioningErrorsField;

	private string[] ProxyAddressesField;

	private string UserPrincipalNameField;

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
	public string DisplayName
	{
		get
		{
			return DisplayNameField;
		}
		set
		{
			DisplayNameField = value;
		}
	}

	[DataMember]
	public string ImmutableId
	{
		get
		{
			return ImmutableIdField;
		}
		set
		{
			ImmutableIdField = value;
		}
	}

	[DataMember]
	public DateTime? LastDirSyncTime
	{
		get
		{
			return LastDirSyncTimeField;
		}
		set
		{
			LastDirSyncTimeField = value;
		}
	}

	[DataMember]
	public Guid? ObjectId
	{
		get
		{
			return ObjectIdField;
		}
		set
		{
			ObjectIdField = value;
		}
	}

	[DataMember]
	public string ObjectType
	{
		get
		{
			return ObjectTypeField;
		}
		set
		{
			ObjectTypeField = value;
		}
	}

	[DataMember]
	public DirSyncProvisioningError[] ProvisioningErrors
	{
		get
		{
			return ProvisioningErrorsField;
		}
		set
		{
			ProvisioningErrorsField = value;
		}
	}

	[DataMember]
	public string[] ProxyAddresses
	{
		get
		{
			return ProxyAddressesField;
		}
		set
		{
			ProxyAddressesField = value;
		}
	}

	[DataMember]
	public string UserPrincipalName
	{
		get
		{
			return UserPrincipalNameField;
		}
		set
		{
			UserPrincipalNameField = value;
		}
	}
}
