using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("xsd", "4.6.81.0")]
[Serializable]
[XmlType(Namespace = "urn:deployment-manifest-schema")]
public class DeploymentGroupX
{
	private SecurityModificationType operationField;

	private string idField;

	private string nameField;

	private string ownerLoginField;

	private bool ownerIsUserField;

	private bool ownerIsUserFieldSpecified;

	private string descriptionField;

	private string userIdField;

	private string userLoginField;

	private bool onlyAllowMembersViewMembershipField;

	private bool onlyAllowMembersViewMembershipFieldSpecified;

	private bool allowMembersEditMembershipField;

	private bool allowMembersEditMembershipFieldSpecified;

	private bool allowRequestToJoinLeaveField;

	private bool allowRequestToJoinLeaveFieldSpecified;

	private bool autoAcceptRequestToJoinLeaveField;

	private bool autoAcceptRequestToJoinLeaveFieldSpecified;

	private string requestToJoinLeaveEmailSettingField;

	[XmlAttribute]
	public SecurityModificationType Operation
	{
		get
		{
			return operationField;
		}
		set
		{
			operationField = value;
		}
	}

	[XmlAttribute]
	public string Id
	{
		get
		{
			return idField;
		}
		set
		{
			idField = value;
		}
	}

	[XmlAttribute]
	public string Name
	{
		get
		{
			return nameField;
		}
		set
		{
			nameField = value;
		}
	}

	[XmlAttribute]
	public string OwnerLogin
	{
		get
		{
			return ownerLoginField;
		}
		set
		{
			ownerLoginField = value;
		}
	}

	[XmlAttribute]
	public bool OwnerIsUser
	{
		get
		{
			return ownerIsUserField;
		}
		set
		{
			ownerIsUserField = value;
		}
	}

	[XmlIgnore]
	public bool OwnerIsUserSpecified
	{
		get
		{
			return ownerIsUserFieldSpecified;
		}
		set
		{
			ownerIsUserFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public string Description
	{
		get
		{
			return descriptionField;
		}
		set
		{
			descriptionField = value;
		}
	}

	[XmlAttribute]
	public string UserId
	{
		get
		{
			return userIdField;
		}
		set
		{
			userIdField = value;
		}
	}

	[XmlAttribute]
	public string UserLogin
	{
		get
		{
			return userLoginField;
		}
		set
		{
			userLoginField = value;
		}
	}

	[XmlAttribute]
	public bool OnlyAllowMembersViewMembership
	{
		get
		{
			return onlyAllowMembersViewMembershipField;
		}
		set
		{
			onlyAllowMembersViewMembershipField = value;
		}
	}

	[XmlIgnore]
	public bool OnlyAllowMembersViewMembershipSpecified
	{
		get
		{
			return onlyAllowMembersViewMembershipFieldSpecified;
		}
		set
		{
			onlyAllowMembersViewMembershipFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool AllowMembersEditMembership
	{
		get
		{
			return allowMembersEditMembershipField;
		}
		set
		{
			allowMembersEditMembershipField = value;
		}
	}

	[XmlIgnore]
	public bool AllowMembersEditMembershipSpecified
	{
		get
		{
			return allowMembersEditMembershipFieldSpecified;
		}
		set
		{
			allowMembersEditMembershipFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool AllowRequestToJoinLeave
	{
		get
		{
			return allowRequestToJoinLeaveField;
		}
		set
		{
			allowRequestToJoinLeaveField = value;
		}
	}

	[XmlIgnore]
	public bool AllowRequestToJoinLeaveSpecified
	{
		get
		{
			return allowRequestToJoinLeaveFieldSpecified;
		}
		set
		{
			allowRequestToJoinLeaveFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool AutoAcceptRequestToJoinLeave
	{
		get
		{
			return autoAcceptRequestToJoinLeaveField;
		}
		set
		{
			autoAcceptRequestToJoinLeaveField = value;
		}
	}

	[XmlIgnore]
	public bool AutoAcceptRequestToJoinLeaveSpecified
	{
		get
		{
			return autoAcceptRequestToJoinLeaveFieldSpecified;
		}
		set
		{
			autoAcceptRequestToJoinLeaveFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public string RequestToJoinLeaveEmailSetting
	{
		get
		{
			return requestToJoinLeaveEmailSettingField;
		}
		set
		{
			requestToJoinLeaveEmailSettingField = value;
		}
	}
}
