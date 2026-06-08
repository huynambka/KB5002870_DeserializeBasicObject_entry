namespace Microsoft.Office.Server.Search.RankerTuning;

internal class CoffinInconsistentDataException : CoffinException
{
	internal CoffinInconsistentDataException(string msg)
		: base(msg)
	{
	}
}
