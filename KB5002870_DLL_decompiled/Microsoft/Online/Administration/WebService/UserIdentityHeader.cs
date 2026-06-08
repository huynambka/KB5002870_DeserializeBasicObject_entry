using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "UserIdentityHeader", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class UserIdentityHeader : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private string BearerTokenField;

	private string LiveTokenField;

	private string UserConsumerPuidField;

	private string UserPrincipalNameField;

	private string UserPuidField;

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
	public string BearerToken
	{
		get
		{
			return BearerTokenField;
		}
		set
		{
			BearerTokenField = value;
		}
	}

	[DataMember]
	public string LiveToken
	{
		get
		{
			return LiveTokenField;
		}
		set
		{
			LiveTokenField = value;
		}
	}

	[DataMember]
	public string UserConsumerPuid
	{
		get
		{
			return UserConsumerPuidField;
		}
		set
		{
			UserConsumerPuidField = value;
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

	[DataMember]
	public string UserPuid
	{
		get
		{
			return UserPuidField;
		}
		set
		{
			UserPuidField = value;
		}
	}
}
