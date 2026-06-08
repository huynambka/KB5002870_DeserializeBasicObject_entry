using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace schemas.microsoft.com.online.nws.change._2010._01;

[DataContract(Name = "NetworkSyntheticFault", Namespace = "http://schemas.microsoft.com/online/nws/change/2010/01")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class NetworkSyntheticFault : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private string ComponentNameField;

	private string ErrorDescriptionField;

	private string ServerNameField;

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
	public string ComponentName
	{
		get
		{
			return ComponentNameField;
		}
		set
		{
			ComponentNameField = value;
		}
	}

	[DataMember]
	public string ErrorDescription
	{
		get
		{
			return ErrorDescriptionField;
		}
		set
		{
			ErrorDescriptionField = value;
		}
	}

	[DataMember]
	public string ServerName
	{
		get
		{
			return ServerNameField;
		}
		set
		{
			ServerNameField = value;
		}
	}
}
