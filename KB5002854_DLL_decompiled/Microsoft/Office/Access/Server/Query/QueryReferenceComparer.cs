using System;
using System.Collections.Generic;

namespace Microsoft.Office.Access.Server.Query;

internal class QueryReferenceComparer
{
	internal static IEqualityComparer<string> Default => StringComparer.InvariantCultureIgnoreCase;

	internal static StringComparison StringComparison => StringComparison.InvariantCultureIgnoreCase;
}
