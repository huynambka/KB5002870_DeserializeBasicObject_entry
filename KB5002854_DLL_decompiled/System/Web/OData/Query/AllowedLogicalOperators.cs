namespace System.Web.OData.Query;

[Flags]
public enum AllowedLogicalOperators
{
	None = 0,
	Or = 1,
	And = 2,
	Equal = 4,
	NotEqual = 8,
	GreaterThan = 0x10,
	GreaterThanOrEqual = 0x20,
	LessThan = 0x40,
	LessThanOrEqual = 0x80,
	Not = 0x100,
	Has = 0x200,
	All = 0x3FF
}
