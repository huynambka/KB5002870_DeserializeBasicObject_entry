using System;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
internal sealed class UpdateSchedulesException : Exception
{
	internal UpdateSchedulesException()
		: base("Error occurred while updating job accounts in the task scheduler.")
	{
	}

	internal UpdateSchedulesException(Exception innerException)
		: base("Error occurred while updating job accounts in the task scheduler.", innerException)
	{
	}
}
