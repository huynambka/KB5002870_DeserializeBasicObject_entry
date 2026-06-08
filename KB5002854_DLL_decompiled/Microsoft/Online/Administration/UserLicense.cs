using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "UserLicense", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class UserLicense : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private AccountSkuIdentifier AccountSkuField;

	private string AccountSkuIdField;

	private Guid[] GroupsAssigningLicenseField;

	private ServiceStatus[] ServiceStatusField;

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
	public string AccountSkuId
	{
		get
		{
			return AccountSkuIdField;
		}
		set
		{
			AccountSkuIdField = value;
		}
	}

	[DataMember]
	public Guid[] GroupsAssigningLicense
	{
		get
		{
			return GroupsAssigningLicenseField;
		}
		set
		{
			GroupsAssigningLicenseField = value;
		}
	}

	[DataMember]
	public ServiceStatus[] ServiceStatus
	{
		get
		{
			return ServiceStatusField;
		}
		set
		{
			ServiceStatusField = value;
		}
	}
}
