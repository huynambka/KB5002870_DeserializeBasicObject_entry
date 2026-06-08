using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "EmailVerifiedDomainInformation", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class EmailVerifiedDomainInformation : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private bool MoreUsersField;

	private int UserCountField;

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
	public bool MoreUsers
	{
		get
		{
			return MoreUsersField;
		}
		set
		{
			MoreUsersField = value;
		}
	}

	[DataMember]
	public int UserCount
	{
		get
		{
			return UserCountField;
		}
		set
		{
			UserCountField = value;
		}
	}
}
