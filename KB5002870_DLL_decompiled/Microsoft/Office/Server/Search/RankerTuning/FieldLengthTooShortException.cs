namespace Microsoft.Office.Server.Search.RankerTuning;

internal class FieldLengthTooShortException : CoffinInconsistentDataException
{
	internal FieldLengthTooShortException(string msg)
		: base(msg)
	{
	}
}
