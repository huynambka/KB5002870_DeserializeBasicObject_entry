namespace Microsoft.Office.Access.Services.Design.Tables;

internal class ForeignKey : AccessConstraint
{
	internal bool CascadeDelete;

	private Key m_principalKey;

	private Key m_dependentKey;

	internal Key PrincipalKey
	{
		get
		{
			if (m_principalKey == null)
			{
				m_principalKey = new Key();
			}
			return m_principalKey;
		}
	}

	internal Key DependentKey
	{
		get
		{
			if (m_dependentKey == null)
			{
				m_dependentKey = new Key();
			}
			return m_dependentKey;
		}
	}

	internal ForeignKey(string Name = null)
		: base(Name)
	{
	}

	internal override bool EqualsDefinition(AccessConstraint constraint)
	{
		if (constraint is ForeignKey foreignKey && CascadeDelete == foreignKey.CascadeDelete && PrincipalKey.EqualsDefinition(foreignKey.PrincipalKey) && DependentKey.EqualsDefinition(foreignKey.DependentKey) && PrincipalKey.EqualsNameID(foreignKey.PrincipalKey))
		{
			return DependentKey.EqualsNameID(foreignKey.DependentKey);
		}
		return false;
	}

	internal override bool IsDependent(string name)
	{
		return DependentKey.KeyColumns.Keys.Contains(name);
	}

	internal override bool ValidateConstraint(Table dependentTable, IValidateCsdl validator = null)
	{
		if (IsValidAxlName() && IsValidPrincipalKey())
		{
			return IsValidDependentKey(dependentTable);
		}
		return false;
	}

	internal bool IsValidPrincipalKey()
	{
		return PrincipalKey.IsValidAxlName();
	}

	internal bool IsValidDependentKey(Table dependentTable)
	{
		if (DependentKey.IsValidAxlName())
		{
			return DependentKey.IsKeyColumnsValid(dependentTable);
		}
		return false;
	}
}
