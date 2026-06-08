using System;
using System.Text.RegularExpressions;

namespace Microsoft.Office.Project.Server.Library;

internal static class PSSqlError
{
	public static PSSqlErrorCode GetErrorCode(Exception e)
	{
		Regex regex = new Regex("(?<=\\[PSSQLERROR:)\\d+");
		Match match = regex.Match(e.Message);
		if (match.Success && Enum.TryParse<PSSqlErrorCode>(match.Value, out var result) && Enum.IsDefined(typeof(PSSqlErrorCode), result))
		{
			return result;
		}
		return PSSqlErrorCode.Unknown;
	}
}
