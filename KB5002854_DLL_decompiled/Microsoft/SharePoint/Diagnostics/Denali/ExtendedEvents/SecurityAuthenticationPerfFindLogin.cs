using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class SecurityAuthenticationPerfFindLogin : SqlDenaliExtendedEvent
{
	public ulong FindLoginDuration { get; set; }

	public bool IsSqlAuthentication { get; set; }

	public override string EventName => "sqlserver.security_authentication_perf_find_login";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			FindLoginDuration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			IsSqlAuthentication = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
