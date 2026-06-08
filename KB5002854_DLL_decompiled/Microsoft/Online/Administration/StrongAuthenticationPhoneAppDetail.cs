using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "StrongAuthenticationPhoneAppDetail", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class StrongAuthenticationPhoneAppDetail : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private StrongAuthenticationPhoneAppAuthType AuthenticationTypeField;

	private string DeviceNameField;

	private string DeviceTagField;

	private string DeviceTokenField;

	private StrongAuthenticationPhoneAppNotificationType NotificationTypeField;

	private string OathSecretKeyField;

	private int OathTokenTimeDriftField;

	private string PhoneAppVersionField;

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
	public StrongAuthenticationPhoneAppAuthType AuthenticationType
	{
		get
		{
			return AuthenticationTypeField;
		}
		set
		{
			AuthenticationTypeField = value;
		}
	}

	[DataMember]
	public string DeviceName
	{
		get
		{
			return DeviceNameField;
		}
		set
		{
			DeviceNameField = value;
		}
	}

	[DataMember]
	public string DeviceTag
	{
		get
		{
			return DeviceTagField;
		}
		set
		{
			DeviceTagField = value;
		}
	}

	[DataMember]
	public string DeviceToken
	{
		get
		{
			return DeviceTokenField;
		}
		set
		{
			DeviceTokenField = value;
		}
	}

	[DataMember]
	public StrongAuthenticationPhoneAppNotificationType NotificationType
	{
		get
		{
			return NotificationTypeField;
		}
		set
		{
			NotificationTypeField = value;
		}
	}

	[DataMember]
	public string OathSecretKey
	{
		get
		{
			return OathSecretKeyField;
		}
		set
		{
			OathSecretKeyField = value;
		}
	}

	[DataMember]
	public int OathTokenTimeDrift
	{
		get
		{
			return OathTokenTimeDriftField;
		}
		set
		{
			OathTokenTimeDriftField = value;
		}
	}

	[DataMember]
	public string PhoneAppVersion
	{
		get
		{
			return PhoneAppVersionField;
		}
		set
		{
			PhoneAppVersionField = value;
		}
	}
}
