namespace Microsoft.AnalysisServices.Xmla;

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
