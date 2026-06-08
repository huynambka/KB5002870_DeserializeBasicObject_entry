namespace Microsoft.SharePoint;

internal enum SPStreamRecordType : byte
{
	End,
	DocStream,
	DocStreamWithABSId,
	DocStreamWithABSIdAndLocatorId
}
