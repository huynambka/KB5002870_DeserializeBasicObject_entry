using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "MembershipResults", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class MembershipResults : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private UserInformation MemberField;

	private ObjectReference[] MembershipsField;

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
	public UserInformation Member
	{
		get
		{
			return MemberField;
		}
		set
		{
			MemberField = value;
		}
	}

	[DataMember]
	public ObjectReference[] Memberships
	{
		get
		{
			return MembershipsField;
		}
		set
		{
			MembershipsField = value;
		}
	}
}
