using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class SecurityAuthenticationPerfCreateLogintoken : SqlDenaliExtendedEvent
{
	public ulong CreateLogintokenDuration { get; set; }

	public bool IsSqlAuthentication { get; set; }

	public bool IsCacheHit { get; set; }

	public bool IsDbAuth { get; set; }

	public bool IsPublic { get; set; }

	public override string EventName => "sqlserver.security_authentication_perf_create_logintoken";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			CreateLogintokenDuration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			IsSqlAuthentication = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			IsCacheHit = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			IsDbAuth = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			IsPublic = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
