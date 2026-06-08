using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.BOX.Shell.Hybrid;

[DataContract(Name = "ShellInfoRequestHybrid", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.BOX.Shell.Hybrid")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
internal class ShellInfoRequestHybrid : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private string CultureNameField;

	private string TrackingGuidField;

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
	internal string CultureName
	{
		get
		{
			return CultureNameField;
		}
		set
		{
			CultureNameField = value;
		}
	}

	[DataMember]
	internal string TrackingGuid
	{
		get
		{
			return TrackingGuidField;
		}
		set
		{
			TrackingGuidField = value;
		}
	}

	[DataMember]
	internal string UserPrincipalName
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
	internal string UserPuid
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
