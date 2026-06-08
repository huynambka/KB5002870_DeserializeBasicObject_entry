using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "CompanySettings", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class CompanySettings : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private bool? AllowAdHocSubscriptionsField;

	private bool? AllowEmailVerifiedUsersField;

	private string DefaultUsageLocationField;

	private bool? RmsViralSignUpEnabledField;

	private bool? SelfServePasswordResetEnabledField;

	private bool? UsersPermissionToCreateGroupsEnabledField;

	private bool? UsersPermissionToCreateLOBAppsEnabledField;

	private bool? UsersPermissionToReadOtherUsersEnabledField;

	private bool? UsersPermissionToUserConsentToAppEnabledField;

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
	public bool? AllowAdHocSubscriptions
	{
		get
		{
			return AllowAdHocSubscriptionsField;
		}
		set
		{
			AllowAdHocSubscriptionsField = value;
		}
	}

	[DataMember]
	public bool? AllowEmailVerifiedUsers
	{
		get
		{
			return AllowEmailVerifiedUsersField;
		}
		set
		{
			AllowEmailVerifiedUsersField = value;
		}
	}

	[DataMember]
	public string DefaultUsageLocation
	{
		get
		{
			return DefaultUsageLocationField;
		}
		set
		{
			DefaultUsageLocationField = value;
		}
	}

	[DataMember]
	public bool? RmsViralSignUpEnabled
	{
		get
		{
			return RmsViralSignUpEnabledField;
		}
		set
		{
			RmsViralSignUpEnabledField = value;
		}
	}

	[DataMember]
	public bool? SelfServePasswordResetEnabled
	{
		get
		{
			return SelfServePasswordResetEnabledField;
		}
		set
		{
			SelfServePasswordResetEnabledField = value;
		}
	}

	[DataMember]
	public bool? UsersPermissionToCreateGroupsEnabled
	{
		get
		{
			return UsersPermissionToCreateGroupsEnabledField;
		}
		set
		{
			UsersPermissionToCreateGroupsEnabledField = value;
		}
	}

	[DataMember]
	public bool? UsersPermissionToCreateLOBAppsEnabled
	{
		get
		{
			return UsersPermissionToCreateLOBAppsEnabledField;
		}
		set
		{
			UsersPermissionToCreateLOBAppsEnabledField = value;
		}
	}

	[DataMember]
	public bool? UsersPermissionToReadOtherUsersEnabled
	{
		get
		{
			return UsersPermissionToReadOtherUsersEnabledField;
		}
		set
		{
			UsersPermissionToReadOtherUsersEnabledField = value;
		}
	}

	[DataMember]
	public bool? UsersPermissionToUserConsentToAppEnabled
	{
		get
		{
			return UsersPermissionToUserConsentToAppEnabledField;
		}
		set
		{
			UsersPermissionToUserConsentToAppEnabledField = value;
		}
	}
}
