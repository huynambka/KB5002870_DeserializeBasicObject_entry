using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Office.DocumentManagement.DocumentSets;

internal class DocumentSetVersionLabelComparer : IComparer<string>, IComparer
{
	public int Compare(string x, string y)
	{
		return Convert.ToInt32(y, CultureInfo.InvariantCulture) - Convert.ToInt32(x, CultureInfo.InvariantCulture);
	}

	public int Compare(object x, object y)
	{
		return Convert.ToInt32(y, CultureInfo.InvariantCulture) - Convert.ToInt32(x, CultureInfo.InvariantCulture);
	}
}
