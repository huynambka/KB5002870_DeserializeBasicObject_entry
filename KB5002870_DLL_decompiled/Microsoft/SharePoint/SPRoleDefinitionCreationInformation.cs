using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "RoleDefinitionCreationInformation", ServerTypeId = "{59eddf82-1018-4677-8067-69e16efd3495}", ValueObject = true)]
internal class SPRoleDefinitionCreationInformation
{
	private string m_name;

	private string m_description;

	private int m_order;

	private SPBasePermissions_Client m_permissionMask;

	[ClientCallableConstraint(FixedId = "regex", Type = ClientCallableConstraintType.RegularExpression, Value = "^[^\\[\\]/\\\\:\\|<>\\+=;,\\?\\*'@]*$")]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public string Name
	{
		get
		{
			return m_name;
		}
		set
		{
			m_name = value;
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 512)]
	[ClientCallable]
	public string Description
	{
		get
		{
			return m_description;
		}
		set
		{
			m_description = value;
		}
	}

	[ClientCallable]
	public int Order
	{
		get
		{
			return m_order;
		}
		set
		{
			m_order = value;
		}
	}

	[ClientCallable(Name = "BasePermissions")]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	public SPBasePermissions_Client BasePermissions
	{
		get
		{
			return m_permissionMask;
		}
		set
		{
			m_permissionMask = value;
		}
	}
}
