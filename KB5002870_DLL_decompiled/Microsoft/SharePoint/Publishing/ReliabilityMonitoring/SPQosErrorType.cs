namespace Microsoft.SharePoint.Publishing.ReliabilityMonitoring;

internal enum SPQosErrorType
{
	Unknown = -1,
	Success,
	Client,
	Server,
	Network,
	Fault
}
