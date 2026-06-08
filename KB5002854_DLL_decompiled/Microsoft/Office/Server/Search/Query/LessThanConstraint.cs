using System;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Query;

[Serializable]
internal class LessThanConstraint : ValueConstraint
{
	public LessThanConstraint(string strProperty, object value)
		: base(strProperty, value, UnsafeNativeMethods.DBCOMMANDOPENUM.DBOP_less)
	{
	}
}
