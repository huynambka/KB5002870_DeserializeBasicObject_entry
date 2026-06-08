namespace Microsoft.SharePoint.Linq;

internal enum SPDataCompOp
{
	None,
	BeginsWith,
	Contains,
	Eq,
	Geq,
	Gt,
	Leq,
	Lt,
	Neq,
	DateRangesOverlap,
	IsNotNull,
	IsNull
}
