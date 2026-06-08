using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "ApplicationPasswordInfo", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class ApplicationPasswordInfo : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private DateTime CreationTimeField;

	private string PasswordIdField;

	private string PasswordNameField;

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
	public DateTime CreationTime
	{
		get
		{
			return CreationTimeField;
		}
		set
		{
			CreationTimeField = value;
		}
	}

	[DataMember]
	public string PasswordId
	{
		get
		{
			return PasswordIdField;
		}
		set
		{
			PasswordIdField = value;
		}
	}

	[DataMember]
	public string PasswordName
	{
		get
		{
			return PasswordNameField;
		}
		set
		{
			PasswordNameField = value;
		}
	}
}
