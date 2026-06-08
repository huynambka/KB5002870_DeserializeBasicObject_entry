using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class SecurityAuthenticationPerfLogin : SqlDenaliExtendedEvent
{
	public ulong LoginDuration { get; set; }

	public bool IsSqlAuthentication { get; set; }

	public override string EventName => "sqlserver.security_authentication_perf_login";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			LoginDuration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			IsSqlAuthentication = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
