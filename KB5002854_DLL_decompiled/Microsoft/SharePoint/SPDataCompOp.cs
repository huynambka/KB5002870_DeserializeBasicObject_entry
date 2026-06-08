namespace Microsoft.SharePoint;

internal enum SPDataCompOp
{
	None = 0,
	BeginsWith = 1,
	Contains = 2,
	Eq = 4,
	Geq = 8,
	Gt = 15,
	Leq = 16,
	Lt = 32,
	Neq = 64,
	DateRangesOverlap = 128,
	IsNotNull = 240,
	IsNull = 256
}
