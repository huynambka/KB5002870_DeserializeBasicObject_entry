namespace Microsoft.AnalysisServices;

internal enum BufferType
{
	Empty,
	Data,
	Token,
	Parameters,
	Missing,
	Extra,
	Trailer,
	Header
}
