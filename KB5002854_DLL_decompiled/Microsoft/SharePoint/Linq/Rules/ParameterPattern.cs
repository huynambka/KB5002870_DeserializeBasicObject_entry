namespace Microsoft.SharePoint.Linq.Rules;

internal enum ParameterPattern
{
	None,
	Source,
	SourceFunc,
	SourceFuncFunc,
	SourceFuncFuncFunc,
	Join,
	GroupJoin,
	SourceSource,
	SourceNoneFunc,
	SourceNoneFuncFunc
}
