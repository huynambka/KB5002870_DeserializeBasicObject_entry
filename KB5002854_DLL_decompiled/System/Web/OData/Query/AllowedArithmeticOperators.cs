namespace System.Web.OData.Query;

[Flags]
public enum AllowedArithmeticOperators
{
	None = 0,
	Add = 1,
	Subtract = 2,
	Multiply = 4,
	Divide = 8,
	Modulo = 0x10,
	All = 0x1F
}
