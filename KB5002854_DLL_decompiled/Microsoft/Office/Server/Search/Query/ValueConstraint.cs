using System;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Query;

[Serializable]
internal abstract class ValueConstraint : Constraint
{
	private string m_strProperty;

	private object m_value;

	private UnsafeNativeMethods.DBCOMMANDOPENUM m_op;

	internal UnsafeNativeMethods.DBCOMMANDOPENUM Op => m_op;

	public string Property => m_strProperty;

	public object Value => m_value;

	internal ValueConstraint(string strProperty, object value, UnsafeNativeMethods.DBCOMMANDOPENUM op)
	{
		m_strProperty = strProperty;
		m_value = value;
		m_op = op;
	}
}
