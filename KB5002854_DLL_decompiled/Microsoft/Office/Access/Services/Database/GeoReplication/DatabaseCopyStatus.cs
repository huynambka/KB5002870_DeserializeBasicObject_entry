using System;
using System.Globalization;

namespace Microsoft.Office.Access.Services.Database.GeoReplication;

internal class DatabaseCopyStatus
{
	public readonly string CatchupReplicationState = "CATCH_UP";

	public string PartnerServerName { get; private set; }

	public DateTime StartDate { get; private set; }

	public double PercentComplete { get; private set; }

	public int ErrorCode { get; private set; }

	public string ErrorDescription { get; private set; }

	public int ErrorSeverity { get; private set; }

	public int ErrorState { get; private set; }

	public Guid CopyGuid { get; private set; }

	public string ReplicationStateDescription { get; private set; }

	public bool IsTargetRole { get; private set; }

	public bool IsInterlinkConnected { get; private set; }

	public DatabaseCopyStatus(DateTime startDate, double percentComplete, int errorCode, string errorDescription, int errorSeverity, int errorState, Guid copyGuid, string replicationStateDescription, bool isTargetRole, bool isInterlinkConnected)
	{
		StartDate = startDate;
		PercentComplete = percentComplete;
		ErrorCode = errorCode;
		ErrorDescription = errorDescription;
		ErrorSeverity = errorSeverity;
		ErrorState = errorState;
		CopyGuid = copyGuid;
		ReplicationStateDescription = replicationStateDescription;
		IsTargetRole = isTargetRole;
		IsInterlinkConnected = isInterlinkConnected;
	}

	public DatabaseCopyStatus(string partnerServerName, DateTime startDate, double percentComplete, int errorCode, string errorDescription, int errorSeverity, int errorState, Guid copyGuid, string replicationStateDescription, bool isTargetRole, bool isInterlinkConnected)
	{
		StartDate = startDate;
		PercentComplete = percentComplete;
		ErrorCode = errorCode;
		ErrorDescription = errorDescription;
		ErrorSeverity = errorSeverity;
		ErrorState = errorState;
		CopyGuid = copyGuid;
		ReplicationStateDescription = replicationStateDescription;
		IsTargetRole = isTargetRole;
		IsInterlinkConnected = isInterlinkConnected;
		PartnerServerName = partnerServerName;
	}

	public bool IsCopyValid()
	{
		return ReplicationStateDescription == CatchupReplicationState;
	}

	public bool IsCopyValid(TimeSpan catchupTimeout)
	{
		if (!IsCopyValid())
		{
			return !HasTimedOut(StartDate, catchupTimeout);
		}
		return true;
	}

	public bool IsTargetServer(string fqdnServerName)
	{
		return SqlUtil.GetServerShortName(fqdnServerName).Equals(PartnerServerName);
	}

	public bool IsCopyLinkConnected()
	{
		return IsInterlinkConnected;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "DatabaseCopyStatus: {0}, Start Date: {1}, Percent Complete: {2}, Replication State Description: {3}, Is Interlink Connected: {4}", base.ToString(), StartDate, PercentComplete, ReplicationStateDescription, IsInterlinkConnected);
	}

	private static bool HasTimedOut(DateTime startTime, TimeSpan timeout)
	{
		return DateTime.UtcNow.Subtract(timeout) >= startTime;
	}
}
