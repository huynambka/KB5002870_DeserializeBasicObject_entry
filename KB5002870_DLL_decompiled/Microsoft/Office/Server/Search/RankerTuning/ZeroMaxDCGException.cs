namespace Microsoft.Office.Server.Search.RankerTuning;

internal class ZeroMaxDCGException : CrankException
{
	internal ZeroMaxDCGException(string msg)
		: base(msg)
	{
	}
}
