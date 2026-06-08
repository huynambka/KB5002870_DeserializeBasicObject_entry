using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server.Query.Engine;

internal class SemiJoinListContainer
{
	private string m_fieldName;

	private IEnumerable<object> m_valueList;

	internal string Key
	{
		get
		{
			return m_fieldName;
		}
		set
		{
			m_fieldName = value;
		}
	}

	internal SemiJoinListContainer(string fieldName, IEnumerable<object> valueList)
	{
		m_fieldName = fieldName;
		m_valueList = valueList;
	}

	internal string GetCamlString(string fieldInternalName, SPFieldType type, out bool maxValuesExceeded)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return Caml.OrClause(GetInnerClauses(fieldInternalName, type), out maxValuesExceeded);
	}

	internal void Join(SemiJoinListContainer joiningValueList)
	{
		m_valueList = m_valueList.Intersect(joiningValueList.m_valueList);
	}

	private IEnumerable<string> GetInnerClauses(string fieldInternalName, SPFieldType type)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		foreach (object value in m_valueList)
		{
			object camlValue = Caml.ConvertValue(value, type);
			yield return Caml.EqClause(fieldInternalName, camlValue, type);
		}
	}
}
