using System;
using System.Collections.Generic;

namespace Microsoft.Office.Web.Common.Telemetry;

public class ErrorDataDecreasingTimeComparer : IComparer<ErrorData>
{
	private static Lazy<ErrorDataDecreasingTimeComparer> _instance = new Lazy<ErrorDataDecreasingTimeComparer>(() => new ErrorDataDecreasingTimeComparer());

	public static ErrorDataDecreasingTimeComparer Instance => _instance.Value;

	public int Compare(ErrorData x, ErrorData y)
	{
		if (x == null && y == null)
		{
			return 0;
		}
		if (x == null)
		{
			return 1;
		}
		return y?.FirstHitUtc.CompareTo(x.FirstHitUtc) ?? (-1);
	}
}
