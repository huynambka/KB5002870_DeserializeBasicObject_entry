using System;

namespace Microsoft.Office.Server.Search.Query;

[Serializable]
internal class ContainsConstraint : Constraint
{
	private string m_strProperty;

	private string m_value;

	private ContainsBehavior m_behavior;

	public string Property => m_strProperty;

	public string Value => m_value;

	public ContainsBehavior Behavior => m_behavior;

	public ContainsConstraint(string strProperty, string value, ContainsBehavior behavior)
	{
		m_strProperty = strProperty;
		m_value = value;
		m_behavior = behavior;
	}
}
