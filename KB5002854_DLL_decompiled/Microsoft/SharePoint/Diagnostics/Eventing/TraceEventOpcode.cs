namespace Microsoft.SharePoint.Diagnostics.Eventing;

internal enum TraceEventOpcode : byte
{
	Info,
	Start,
	Stop,
	DataCollectionStart,
	DataCollectionStop,
	Extension,
	Reply,
	Resume,
	Suspend,
	Transfer
}
