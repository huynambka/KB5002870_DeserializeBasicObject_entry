namespace Microsoft.SharePoint.Client.ServerRuntime;

internal enum JsonTokenType
{
	ObjectStart,
	ObjectEnd,
	ArrayStart,
	ArrayEnd,
	String,
	Long,
	ULong,
	Double,
	Boolean,
	DateTime,
	Guid,
	Null,
	Name,
	ByteArray,
	StreamLink
}
