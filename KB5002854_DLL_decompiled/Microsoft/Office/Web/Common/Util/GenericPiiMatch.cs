using Microsoft.Exchange.Management.DataMining;

namespace Microsoft.Office.Web.Common.Util;

public class GenericPiiMatch
{
	public int Start { get; set; }

	public int End { get; set; }

	public GenericPiiMatch()
	{
		Start = -1;
		End = -1;
	}

	public GenericPiiMatch(int start, int end)
	{
		Start = start;
		End = end;
	}

	public GenericPiiMatch(PiiMatch value)
	{
		Start = value.Start;
		End = value.End;
	}

	public static implicit operator GenericPiiMatch(PiiMatch value)
	{
		return new GenericPiiMatch(value.Start, value.End);
	}
}
