using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "PasswordPolicy", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class PasswordPolicy : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private uint? NotificationDaysField;

	private uint? ValidityPeriodField;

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
	public uint? NotificationDays
	{
		get
		{
			return NotificationDaysField;
		}
		set
		{
			NotificationDaysField = value;
		}
	}

	[DataMember]
	public uint? ValidityPeriod
	{
		get
		{
			return ValidityPeriodField;
		}
		set
		{
			ValidityPeriodField = value;
		}
	}
}
