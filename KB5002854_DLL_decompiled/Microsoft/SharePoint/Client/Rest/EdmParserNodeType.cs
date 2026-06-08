namespace Microsoft.SharePoint.Client.Rest;

internal enum EdmParserNodeType
{
	Literal,
	Id,
	MethodCall,
	UnaryOp,
	BinaryOp,
	OrderByOp,
	MemberAccess
}
