using System;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Query;

[Serializable]
internal class GreaterThanConstraint : ValueConstraint
{
	public GreaterThanConstraint(string strProperty, object value)
		: base(strProperty, value, UnsafeNativeMethods.DBCOMMANDOPENUM.DBOP_greater)
	{
	}
}
