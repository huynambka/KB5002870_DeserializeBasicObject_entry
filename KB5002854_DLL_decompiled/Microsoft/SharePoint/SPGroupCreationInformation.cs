using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "GroupCreationInformation", ServerTypeId = "{9fd1540e-59e6-47fa-9a00-5173c9c35785}", ValueObject = true)]
internal class SPGroupCreationInformation
{
	private string m_name;

	private string m_description;

	[ClientCallableConstraint(FixedId = "reqex1", Type = ClientCallableConstraintType.RegularExpression, Value = "[^\\s\"/\\\\\\[\\]:|<>+=;,?*'@]+[^\"/\\\\\\[\\]:|<>+=;,?*'@]*", Sequence = 1)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255, Sequence = 2)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty, Sequence = 3)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull, Sequence = 0)]
	[ClientCallable]
	public string Title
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
}
