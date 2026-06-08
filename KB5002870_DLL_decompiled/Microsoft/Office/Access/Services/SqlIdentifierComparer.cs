using System;
using System.Collections.Generic;

namespace Microsoft.Office.Access.Services;

internal static class SqlIdentifierComparer
{
	public static IEqualityComparer<string> Comparer => StringComparer.InvariantCultureIgnoreCase;
}
