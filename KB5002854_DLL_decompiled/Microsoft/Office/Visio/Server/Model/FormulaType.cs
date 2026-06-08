namespace Microsoft.Office.Visio.Server.Model;

internal enum FormulaType : short
{
	Empty = 0,
	Generic = 2,
	SetAtRef = 4,
	SetAtRefMultiArgs = 8,
	Guard = 0x10,
	InnerBound = 0x20,
	OuterBound = 0x40,
	SheetRef = 0x80,
	ForegroundPage = 0x100
}
