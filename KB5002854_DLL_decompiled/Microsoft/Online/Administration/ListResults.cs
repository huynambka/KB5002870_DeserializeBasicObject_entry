using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "ListResults", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
[KnownType(typeof(ListAdministrativeUnitMemberResults))]
[KnownType(typeof(ListAdministrativeUnitResults))]
[KnownType(typeof(ListContactResults))]
[KnownType(typeof(ListGroupMemberResults))]
[KnownType(typeof(ListGroupResults))]
[KnownType(typeof(ListObjectReferenceResults))]
[KnownType(typeof(ListObjectsWithDirSyncErrorResults))]
[KnownType(typeof(ListPartnerContractResults))]
[KnownType(typeof(ListRoleMemberResults))]
[KnownType(typeof(ListRoleScopedMemberResults))]
[KnownType(typeof(ListServicePrincipalResults))]
[KnownType(typeof(ListUserResults))]
internal class ListResults : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private bool IsFirstPageField;

	private bool IsLastPageField;

	private byte[] ListContextField;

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
	public bool IsFirstPage
	{
		get
		{
			return IsFirstPageField;
		}
		set
		{
			IsFirstPageField = value;
		}
	}

	[DataMember]
	public bool IsLastPage
	{
		get
		{
			return IsLastPageField;
		}
		set
		{
			IsLastPageField = value;
		}
	}

	[DataMember]
	public byte[] ListContext
	{
		get
		{
			return ListContextField;
		}
		set
		{
			ListContextField = value;
		}
	}
}
