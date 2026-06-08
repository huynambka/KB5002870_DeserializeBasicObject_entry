namespace Microsoft.SharePoint.Diagnostics;

internal enum SqlosResourceMonitorNotification
{
	NoInfo = 0,
	PhysicalHigh = 1,
	PhysicalLow = 2,
	Steady = 4,
	VirtualLow = 8
}
