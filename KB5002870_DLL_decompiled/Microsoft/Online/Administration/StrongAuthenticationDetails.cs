using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "StrongAuthenticationDetails", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class StrongAuthenticationDetails : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private int[] AvailableMFAMethodsField;

	private bool BlockApplicationPasswordField;

	private string PhoneFactorIdField;

	private bool PinEnabledField;

	private int PinMinimumLengthField;

	private int RememberDevicesDurationDaysField;

	private bool RememberDevicesEnabledField;

	private DateTime RememberDevicesUpdateTimestampField;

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
	public int[] AvailableMFAMethods
	{
		get
		{
			return AvailableMFAMethodsField;
		}
		set
		{
			AvailableMFAMethodsField = value;
		}
	}

	[DataMember]
	public bool BlockApplicationPassword
	{
		get
		{
			return BlockApplicationPasswordField;
		}
		set
		{
			BlockApplicationPasswordField = value;
		}
	}

	[DataMember]
	public string PhoneFactorId
	{
		get
		{
			return PhoneFactorIdField;
		}
		set
		{
			PhoneFactorIdField = value;
		}
	}

	[DataMember]
	public bool PinEnabled
	{
		get
		{
			return PinEnabledField;
		}
		set
		{
			PinEnabledField = value;
		}
	}

	[DataMember]
	public int PinMinimumLength
	{
		get
		{
			return PinMinimumLengthField;
		}
		set
		{
			PinMinimumLengthField = value;
		}
	}

	[DataMember]
	public int RememberDevicesDurationDays
	{
		get
		{
			return RememberDevicesDurationDaysField;
		}
		set
		{
			RememberDevicesDurationDaysField = value;
		}
	}

	[DataMember]
	public bool RememberDevicesEnabled
	{
		get
		{
			return RememberDevicesEnabledField;
		}
		set
		{
			RememberDevicesEnabledField = value;
		}
	}

	[DataMember]
	public DateTime RememberDevicesUpdateTimestamp
	{
		get
		{
			return RememberDevicesUpdateTimestampField;
		}
		set
		{
			RememberDevicesUpdateTimestampField = value;
		}
	}
}
