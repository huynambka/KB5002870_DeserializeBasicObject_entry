namespace Microsoft.SharePoint.Diagnostics;

internal enum SqlserverBufferPoolFailureType
{
	OOM,
	Map,
	ReserveAdjust,
	LazywriterNoBuffers
}
