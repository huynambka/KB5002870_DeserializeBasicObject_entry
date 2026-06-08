namespace Microsoft.Office.Server.Search.RankerTuning;

internal class FieldLengthMissingException : CoffinInconsistentDataException
{
	internal FieldLengthMissingException(string msg)
		: base(msg)
	{
	}
}
