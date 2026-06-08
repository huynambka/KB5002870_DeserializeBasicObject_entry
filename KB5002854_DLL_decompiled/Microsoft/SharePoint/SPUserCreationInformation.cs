using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "UserCreationInformation", ServerTypeId = "{6ecd8af6-bed3-4a74-be76-1ec981b350e1}", ValueObject = true)]
internal class SPUserCreationInformation
{
	private string m_loginName;

	private string m_title;

	private string m_email;

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 251)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public string LoginName
	{
		get
		{
			return m_loginName;
		}
		set
		{
			m_loginName = value;
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
	[ClientCallable]
	public string Title
	{
		get
		{
			return m_title;
		}
		set
		{
			m_title = value;
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
	[ClientCallable]
	public string Email
	{
		get
		{
			return m_email;
		}
		set
		{
			m_email = value;
		}
	}
}
