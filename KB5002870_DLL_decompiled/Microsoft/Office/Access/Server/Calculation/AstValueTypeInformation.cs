namespace Microsoft.Office.Access.Server.Calculation;

internal enum AstValueTypeInformation
{
	Undefined = 0,
	Number = 1,
	String = 2,
	Boolean = 4,
	Error = 8,
	Date = 16,
	TypeMask = 31,
	MultipleTypes = 32768,
	MultipleTypesMask = 32799
}
