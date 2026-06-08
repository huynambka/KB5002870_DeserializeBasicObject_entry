using System;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
internal sealed class StopServicesException : Exception
{
	internal StopServicesException()
		: base("Error occurred while stopping services. See the event log for details.")
	{
	}

	internal StopServicesException(Exception innerException)
		: base("Error occurred while stopping services. See the event log for details.", innerException)
	{
	}
}
