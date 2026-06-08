using System;

namespace Microsoft.Office.Server.Search.Query;

[Serializable]
internal class NotConstraint : Constraint
{
	private Constraint m_constraint;

	public Constraint Child => m_constraint;

	public NotConstraint(Constraint constraint)
	{
		m_constraint = constraint;
	}
}
