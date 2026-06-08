using System;

namespace Microsoft.Office.CompliancePolicy;

internal sealed class CaseInsensitiveStringComparer : IStringComparer
{
	private static readonly CaseInsensitiveStringComparer instance = new CaseInsensitiveStringComparer();

	public static CaseInsensitiveStringComparer Instance => instance;

	public bool Equals(string x, string y)
	{
		return string.Equals(x, y, StringComparison.OrdinalIgnoreCase);
	}
}
