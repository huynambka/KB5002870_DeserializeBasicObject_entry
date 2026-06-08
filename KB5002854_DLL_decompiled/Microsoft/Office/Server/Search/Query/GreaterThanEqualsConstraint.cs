using System;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Query;

[Serializable]
internal class GreaterThanEqualsConstraint : ValueConstraint
{
	public GreaterThanEqualsConstraint(string strProperty, object value)
		: base(strProperty, value, UnsafeNativeMethods.DBCOMMANDOPENUM.DBOP_greater_equal)
	{
	}
}
