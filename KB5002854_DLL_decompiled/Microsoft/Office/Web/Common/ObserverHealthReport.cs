using System;

namespace Microsoft.Office.Web.Common;

public class ObserverHealthReport
{
	public string Observer { get; private set; }

	public ObserverHealthStatus Status { get; private set; }

	public string Message { get; private set; }

	public string Operation { get; private set; }

	public int ReportExpirationTimeInMinutes { get; private set; }

	public DateTime ReportTimeUtc { get; private set; }

	public ObserverHealthReport(string observer, ObserverHealthStatus status, string message, string operation, int reportExpirationTimeInMinutes, DateTime reportTimeUtc)
	{
		Observer = observer;
		Status = status;
		Message = message;
		Operation = operation;
		ReportExpirationTimeInMinutes = reportExpirationTimeInMinutes;
		ReportTimeUtc = reportTimeUtc;
	}
}
