namespace Microsoft.Office.Access.Services.Design.Schema;

internal class AccessPropertiesFlag
{
	private AccessPropertiesEnum m_flag;

	internal bool HasProperties => m_flag != AccessPropertiesEnum.None;

	internal void SetPropertyInFlag(AccessPropertiesEnum property)
	{
		m_flag |= property;
	}

	internal void ClearPropertyInFlag(AccessPropertiesEnum property)
	{
		m_flag &= ~property;
	}

	internal bool IsPropertySet(AccessPropertiesEnum property)
	{
		return (m_flag & property) == property;
	}

	internal static bool EqualsDefinition(AccessPropertiesFlag accessPropertiesFlagLhs, AccessPropertiesFlag accessPropertiesFlagRhs)
	{
		if (accessPropertiesFlagLhs == null || accessPropertiesFlagRhs == null)
		{
			if (accessPropertiesFlagLhs == null)
			{
				return accessPropertiesFlagRhs == null;
			}
			return false;
		}
		return (accessPropertiesFlagLhs.m_flag ^ accessPropertiesFlagRhs.m_flag) == AccessPropertiesEnum.None;
	}
}
