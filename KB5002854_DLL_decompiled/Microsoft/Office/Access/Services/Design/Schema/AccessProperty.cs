using System;

namespace Microsoft.Office.Access.Services.Design.Schema;

internal class AccessProperty<T>
{
	private AccessPropertiesEnum m_propertyType;

	private T m_value;

	private T m_defaultValue;

	private Func<T, T, bool> ValueCompareAction;

	private AccessPropertiesFlag m_flag;

	internal T Value
	{
		get
		{
			return m_value;
		}
		set
		{
			m_value = value;
			if (m_flag != null)
			{
				SetFlagOnPropertySet();
			}
		}
	}

	internal AccessProperty(AccessPropertiesEnum propertyType, T defaultValue, T value, Func<T, T, bool> ValueComparer, ref AccessPropertiesFlag flag)
	{
		m_propertyType = propertyType;
		m_defaultValue = defaultValue;
		m_value = value;
		m_flag = flag;
		ValueCompareAction = ValueComparer;
	}

	internal bool IsDefaultValueSet()
	{
		return ValueCompareAction(m_defaultValue, m_value);
	}

	private void SetFlagOnPropertySet()
	{
		if (IsDefaultValueSet())
		{
			m_flag.ClearPropertyInFlag(m_propertyType);
		}
		else
		{
			m_flag.SetPropertyInFlag(m_propertyType);
		}
	}

	internal static bool EqualsDefinition(AccessProperty<T> accessPropertyLhs, AccessProperty<T> accessPropertyRhs)
	{
		if (accessPropertyLhs == null || accessPropertyRhs == null)
		{
			if (accessPropertyLhs == null)
			{
				return accessPropertyRhs == null;
			}
			return false;
		}
		if (accessPropertyLhs.ValueCompareAction(accessPropertyLhs.m_defaultValue, accessPropertyRhs.m_defaultValue))
		{
			return accessPropertyLhs.ValueCompareAction(accessPropertyLhs.m_value, accessPropertyRhs.m_value);
		}
		return false;
	}
}
