using System.Globalization;

namespace Microsoft.AnalysisServices.Tabular;

internal class StringComparerInfo
{
	public CultureInfo CultureInfo { get; private set; }

	public bool IgnoreCase { get; private set; }

	internal StringComparerInfo(CultureInfo cultureInfo, bool ignoreCase)
	{
		CultureInfo = cultureInfo;
		IgnoreCase = ignoreCase;
	}

	public override bool Equals(object obj)
	{
		if (!(obj is StringComparerInfo stringComparerInfo))
		{
			return false;
		}
		if (CultureInfo.Equals(stringComparerInfo.CultureInfo))
		{
			return IgnoreCase == stringComparerInfo.IgnoreCase;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return CultureInfo.GetHashCode() ^ IgnoreCase.GetHashCode();
	}
}
