using System;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Query;

[Serializable]
internal class NotEqualsConstraint : ValueConstraint
{
	public NotEqualsConstraint(string strProperty, object value)
		: base(strProperty, value, UnsafeNativeMethods.DBCOMMANDOPENUM.DBOP_not_equal)
	{
	}
}
